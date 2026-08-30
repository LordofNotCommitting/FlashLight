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

namespace FlashLight
{

    [HarmonyPatch(typeof(CreatureAnimation), nameof(CreatureAnimation.ConfigureBones))]
    public static class CreatureAnimation_ConfigureBones_Patch
    {
        public static Light2D player_light;

        

        public static void Postfix(CreatureAnimation __instance, Transform rootMotionBone)
        {
            // Guard check: Ensure this animation component belongs to the player
            if (__instance.GetComponentInParent<Player>() == null &&
                !__instance.gameObject.name.Contains("Player"))
            {
                return;
            }

            if (rootMotionBone != null)
            {
                player_light = FlashlightBuilder.AttachFlashlight(rootMotionBone);
                if (Plugin.Config.FlashlightOffByDefault)
                {
                    CreatureAnimation_ConfigureBones_Patch.player_light.enabled = false;
                }
            }
        }
    }
}
