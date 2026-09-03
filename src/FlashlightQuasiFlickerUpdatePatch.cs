using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using HarmonyLib;
using MGSC;

using UnityEngine;
using UnityEngine.Rendering.Universal;
using HarmonyLib;
using MGSC;

namespace FlashLight
{
    public struct StageFlickerSettings
    {
        public float TargetMultiplier;          // Dimension/angle scale
        public float TargetMultiplier_Outer;          // Dimension/angle scale
        public float WindowInterval;            // Guaranteed window interval in seconds
        public int MinPulsesPerBurst;           // Minimum stutters per event
        public int MaxPulsesPerBurst;           // Maximum stutters per event
        public float ShortPulseDuration;        // Duration for quick micro-flickers
        public float MinLongPulseDuration;      // Minimum length for prolonged brownouts
        public float MaxLongPulseDuration;      // Maximum length for prolonged brownouts
        public float LongPulseProbability;     // Chance (0.0 to 1.0) for a pulse to be long
        public float MinIntensityDropPercent;   // Lowest brightness during drop
        public float MaxIntensityDropPercent;   // Highest brightness during drop
    }

    [HarmonyPatch(typeof(Creature3dView), nameof(Creature3dView.Update))]
    public static class FlashlightQuasiFlickerUpdatePatch
    {
        // --- HORROR-TUNED STAGE CONFIGURATION ---
        public static readonly StageFlickerSettings Stage1 = new StageFlickerSettings
        {
            TargetMultiplier = 1.0f,
            TargetMultiplier_Outer = 1f,
            WindowInterval = 999f,
            MinPulsesPerBurst = 0,
            MaxPulsesPerBurst = 0,
            ShortPulseDuration = 0f,
            MinLongPulseDuration = 0f,
            MaxLongPulseDuration = 0f,
            LongPulseProbability = 0.0f,
            MinIntensityDropPercent = 1.0f,
            MaxIntensityDropPercent = 1.0f
        };

        // Stage 2: Quick, subtle stutters only
        public static readonly StageFlickerSettings Stage2 = new StageFlickerSettings
        {
            TargetMultiplier = 1.0f,
            TargetMultiplier_Outer = 1f,
            WindowInterval = 7.0f,
            MinPulsesPerBurst = 1,
            MaxPulsesPerBurst = 2,
            ShortPulseDuration = 0.06f,
            MinLongPulseDuration = 0.15f,
            MaxLongPulseDuration = 0.25f,
            LongPulseProbability = 0.1f, // 10% chance for a slightly longer drop
            MinIntensityDropPercent = 0.2f,
            MaxIntensityDropPercent = 0.5f
        };

        // Stage 3: Mixed quick stutters and noticeable brownout drops
        public static readonly StageFlickerSettings Stage3 = new StageFlickerSettings
        {
            TargetMultiplier = 0.9f,
            TargetMultiplier_Outer = 0.8f,
            WindowInterval = 4.0f,
            MinPulsesPerBurst = 2,
            MaxPulsesPerBurst = 4,
            ShortPulseDuration = 0.05f,
            MinLongPulseDuration = 0.25f,
            MaxLongPulseDuration = 0.50f,
            LongPulseProbability = 0.30f, // 35% chance for a lingering brownout
            MinIntensityDropPercent = 0.05f,
            MaxIntensityDropPercent = 0.35f
        };

        // Stage 4: Highly chaotic mix of rapid micro-stutters and heavy prolonged blackouts
        public static readonly StageFlickerSettings Stage4 = new StageFlickerSettings
        {
            TargetMultiplier = 0.8f,
            TargetMultiplier_Outer = 0.7f,
            WindowInterval = 1.8f,
            MinPulsesPerBurst = 3,
            MaxPulsesPerBurst = 6,
            ShortPulseDuration = 0.04f,
            MinLongPulseDuration = 0.30f,
            MaxLongPulseDuration = 0.75f,
            LongPulseProbability = 0.40f, // 50% chance for heavy prolonged blackout/brownout
            MinIntensityDropPercent = 0.0f, // Drops to complete darkness
            MaxIntensityDropPercent = 0.2f
        };

        // --- INTERNAL STATE ---
        private static float _currentMultiplier = 1.0f;
        private static float _currentMultiplier_outer = 1.0f;
        private static float _windowTimer = 0.0f;
        private static float _pulseTimer = 0.0f;
        private static float _gapTimer = 0.0f;

        private static bool _isBurstActive = false;
        private static int _remainingPulsesInBurst = 0;
        private static bool _isInActivePulse = false;
        private static float _currentPulseDropMult = 1.0f;

        public static bool in_hell_check = false;
        public static BramfaturaInvasion_anyStage invasion_instance;

        public static void Postfix(Creature3dView __instance)
        {
            if (!Plugin.Config.QuasimorphosisEffect || !IsPlayerView(__instance) || CreatureAnimation_ConfigureBones_Patch.cachedRaidMetadata == null) return;

            if (in_hell_check)
            {
                invasion_instance = UnityEngine.Object.FindObjectOfType<BramfaturaInvasion_anyStage>();
                in_hell_check = false;
            }
            if (invasion_instance != null) return;

            Light2D light = CreatureAnimation_ConfigureBones_Patch.player_light;
            if (light == null || !light.enabled) return;

            // 1. Fetch current Quasimorphosis value
            int qValue = GetCurrentQuasimorphosis(__instance);
            StageFlickerSettings currentStage = GetStageSettings(qValue);

            float dt = Time.unscaledDeltaTime;

            // 2. Lerp Dimensions/Angles
            _currentMultiplier = Mathf.MoveTowards(_currentMultiplier, currentStage.TargetMultiplier, dt);
            _currentMultiplier_outer = Mathf.MoveTowards(_currentMultiplier_outer, currentStage.TargetMultiplier_Outer, dt);

            float baseInnerAngle = Plugin.Config.Light_Inner_Angle * _currentMultiplier;
            float baseOuterAngle = Plugin.Config.Light_Outer_Angle * _currentMultiplier;
            float baseInnerRadius = Plugin.Config.Light_Inner_Radius * _currentMultiplier;
            float baseOuterRadius = Plugin.Config.Light_Outer_Radius * _currentMultiplier_outer;
            float baseIntensity = Plugin.Config.Light_Intensity;

            light.pointLightInnerAngle = baseInnerAngle;
            light.pointLightOuterAngle = baseOuterAngle;
            light.pointLightInnerRadius = baseInnerRadius;
            light.pointLightOuterRadius = baseOuterRadius;

            // 3. Process Burst Stutter Logic
            if (_isBurstActive)
            {
                if (_isInActivePulse)
                {
                    _pulseTimer -= dt;
                    if (_pulseTimer <= 0f)
                    {
                        // End pulse, enter small random recovery gap
                        _isInActivePulse = false;
                        _gapTimer = Random.Range(0.02f, 0.08f);
                    }
                    else
                    {
                        light.intensity = baseIntensity * _currentPulseDropMult;
                        return;
                    }
                }
                else
                {
                    _gapTimer -= dt;
                    if (_gapTimer <= 0f)
                    {
                        _remainingPulsesInBurst--;
                        if (_remainingPulsesInBurst <= 0)
                        {
                            _isBurstActive = false;
                        }
                        else
                        {
                            // Configure Next Pulse (Short vs Long Decision)
                            _isInActivePulse = true;
                            _pulseTimer = DeterminePulseDuration(currentStage);
                            _currentPulseDropMult = Random.Range(currentStage.MinIntensityDropPercent, currentStage.MaxIntensityDropPercent);

                            light.intensity = baseIntensity * _currentPulseDropMult;
                            return;
                        }
                    }
                }
            }

            // 4. Window Interval Trigger
            _windowTimer += dt;
            if (_windowTimer >= currentStage.WindowInterval && currentStage.MaxPulsesPerBurst > 0)
            {
                _windowTimer = 0.0f;
                _isBurstActive = true;
                _remainingPulsesInBurst = Random.Range(currentStage.MinPulsesPerBurst, currentStage.MaxPulsesPerBurst + 1);

                _isInActivePulse = true;
                _pulseTimer = DeterminePulseDuration(currentStage);
                _currentPulseDropMult = Random.Range(currentStage.MinIntensityDropPercent, currentStage.MaxIntensityDropPercent);

                light.intensity = baseIntensity * _currentPulseDropMult;
                return;
            }

            // Default steady state
            light.intensity = baseIntensity;
        }

        private static float DeterminePulseDuration(StageFlickerSettings stage)
        {
            // Roll to check if this pulse should be a long brownout or short micro-flicker
            if (Random.value < stage.LongPulseProbability)
            {
                return Random.Range(stage.MinLongPulseDuration, stage.MaxLongPulseDuration);
            }
            return stage.ShortPulseDuration;
        }

        private static StageFlickerSettings GetStageSettings(int quasimorphosis)
        {
            if (quasimorphosis >= 800) return Stage4;
            if (quasimorphosis >= 600) return Stage3;
            if (quasimorphosis >= 300) return Stage2;
            return Stage1;
        }

        private static int GetCurrentQuasimorphosis(Creature3dView view)
        {
            if (CreatureAnimation_ConfigureBones_Patch.cachedRaidMetadata != null)
            {
                return CreatureAnimation_ConfigureBones_Patch.cachedRaidMetadata.QMorphosLevel;
            }
            return 0;
        }

        private static bool IsPlayerView(Creature3dView view)
        {
            if (view == null) return false;
            return view.GetComponentInParent<Player>() != null || view.gameObject.name.Contains("Player");
        }
    }
}