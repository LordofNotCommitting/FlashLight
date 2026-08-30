using HarmonyLib;
using HarmonyLib;
using MGSC;
using MGSC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Assemblies;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FlashLight
{
    [HarmonyPatch(typeof(PlayerInteractionSystem), nameof(PlayerInteractionSystem.ProcessInput))]


    ///uuuuh shit which method do I need to attach for this.
    public static class FlashlightTogglecontrol
    {

        public static void Postfix(MapGrid mapGrid, MapMetadata mapMetadata, MapRenderer mapRenderer, MapController mapController, HazardController hazardController, MapObstacles mapObstacles, MapEntities mapEntities, Creatures creatures, ItemsOnFloor itemsOnFloor, GameCamera gameCam, PlayerCommandQueue playerCommandQueue, TurnMetadata turnMetadata, RaidMetadata raidMetadata, LocationMetadata locationMetadata, Scenarios scenarios, CombatLog combatLog, FireController fireController, Visibilities visibilities, Pathfinder pathfinder)
        {
            if (CreatureAnimation_ConfigureBones_Patch.player_light != null && InputHelper.GetKeyDown(Plugin.Config.FlashLightKey))
            {
                CreatureAnimation_ConfigureBones_Patch.player_light.enabled = !CreatureAnimation_ConfigureBones_Patch.player_light.enabled;
                if (Plugin.Config.EnableClickSound) 
                {
                    SingletonMonoBehaviour<SoundController>.Instance.PlayUiSound(AudioHandler.loadClickSound(), false, 0f);
                }
                
            }
        }

    }
}