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


    [HarmonyPatch(typeof(QmorphosController), nameof(QmorphosController.ProcessPhaseChangedLogic))]
    public static class FlashlightQuasiFlickerBaronTurnOff
    {
        public static void Prefix(QmorphosRecord phaseNow, QmorphosController __instance)
        {
            if (Plugin.Config.QuasimorphosisEffect)
            {
                if (phaseNow != null && phaseNow.BaronPhase && !__instance._raidMetadata.QMorphosBaronSpawned && CreatureAnimation_ConfigureBones_Patch.player_light != null)
                {
                    CreatureAnimation_ConfigureBones_Patch.player_light.enabled = false;
                }
            }
        }
    }
}