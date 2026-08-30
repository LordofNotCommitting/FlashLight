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

using HarmonyLib;
using UnityEngine;
using MGSC;

namespace FlashLight
{
    [HarmonyPatch(typeof(Creature3dView), nameof(Creature3dView.UpdateDirection))]
    public static class FlashLightChangeAngle
    {
        // --- 3-POINT POSITIONAL OFFSETS (X, Y, Z in local bone space) ---
        // Tune these Vector3 values to align the beam origin with the hands/chest in each stance
        public static Vector3 OffsetDown = new Vector3(0.0f, 0.2f, 0.0f); // Down, LeftDown, RightDown
        public static Vector3 OffsetSide = new Vector3(0.0f, 0.2f, 0.0f); // Left, Right
        public static Vector3 OffsetUp = new Vector3(0.0f, 0.2f, 0.0f); // Up, LeftUp, RightUp

        public static void Postfix(Direction direction, bool silent, Creature3dView __instance)
        {
            if (!IsPlayerView(__instance)) return;

            Light2D playerLight = CreatureAnimation_ConfigureBones_Patch.player_light;
            if (playerLight == null) return;

            GameObject lightObj = playerLight.gameObject;

            // 1. Update Direction Rotation
            float targetAngle = DirectionToDegrees(direction);
            float lightOffset = -90f;
            lightObj.transform.localRotation = Quaternion.Euler(0f, 0f, targetAngle + lightOffset);

            // 2. Update 3-Point Local Position Offset
            Vector3 targetOffset = GetOffsetForDirection(direction);

            // Mirror X offset for Left facing directions if your side offset is asymmetrical
            if (direction == Direction.Left)
            {
                targetOffset.x = -targetOffset.x;
            }

            lightObj.transform.localPosition = targetOffset;
        }

        private static Vector3 GetOffsetForDirection(Direction dir)
        {
            switch (dir)
            {
                // Adjustment #1: Any Down direction
                case Direction.Down:
                case Direction.LeftDown:
                case Direction.RightDown:
                    return OffsetDown;

                // Adjustment #2: Left and Right
                case Direction.Left:
                case Direction.Right:
                    return OffsetSide;

                // Adjustment #3: Up and Up-Diagonals
                case Direction.Up:
                case Direction.LeftUp:
                case Direction.RightUp:
                    return OffsetUp;

                default:
                    return Vector3.zero;
            }
        }

        private static bool IsPlayerView(Creature3dView view)
        {
            if (view == null) return false;
            return view.GetComponentInParent<Player>() != null || view.gameObject.name.Contains("Player");
        }

        public static float DirectionToDegrees(Direction dir)
        {
            switch (dir)
            {
                case Direction.Right: return 0f;
                case Direction.RightUp: return 45f;
                case Direction.Up: return 90f;
                case Direction.LeftUp: return 135f;
                case Direction.Left: return 180f;
                case Direction.LeftDown: return 225f;
                case Direction.Down: return 270f;
                case Direction.RightDown: return 315f;
                case Direction.Center:
                default: return 90f;
            }
        }
    }
}