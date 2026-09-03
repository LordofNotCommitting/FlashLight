using HarmonyLib;
using MGSC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.Universal;

using UnityEngine;
using HarmonyLib;
using MGSC;

namespace FlashLight
{
    [HarmonyPatch(typeof(CreatureAnimation), nameof(CreatureAnimation.ConfigureBones))]
    public static class CreatureAnimation_ConfigureBones_Patch
    {
        public static Light2D player_light;

        // Cache RaidMetadata reference directly
        public static RaidMetadata cachedRaidMetadata;

        public static void Postfix(CreatureAnimation __instance, Transform rootMotionBone)
        {
            if (__instance.GetComponentInParent<Player>() == null &&
                !__instance.gameObject.name.Contains("Player"))
            {
                return;
            }

            if (rootMotionBone != null)
            {
                if (player_light == null || player_light.gameObject == null)
                {
                    player_light = FlashlightBuilder.AttachFlashlight(rootMotionBone);
                }

                if (Plugin.Config.FlashlightOffByDefault && player_light != null)
                {
                    player_light.enabled = false;
                }
                CacheRaidMetadata();
                FlashlightQuasiFlickerUpdatePatch.in_hell_check = true;
            }
        }

        public static void CacheRaidMetadata()
        {
            if (StateManager.ActiveState != null)
            {
                cachedRaidMetadata = StateManager.ActiveState.Get<RaidMetadata>();
            }
        }
    }
}