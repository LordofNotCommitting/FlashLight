using UnityEngine;
using UnityEngine.Rendering.Universal;
using MGSC;
namespace FlashLight
{
    public class DynamicPlayerLight : MonoBehaviour
    {
        public Light2D light2d;
        public LightMapComp lightMapComp;
        private CreatureData _targetCreature;

        public void Initialize(CreatureData targetCreature)
        {
            _targetCreature = targetCreature;
        }

        public void Update()
        {
            if (_targetCreature == null) return;
            //Plugin.Logger.Log("work damn you");
            // 1. Convert CellPosition (X, Y) directly to world coordinates
            Vector2 cellVec = _targetCreature.Position.ToVector2();
            transform.position = new Vector3(cellVec.x, cellVec.y, 0f);

            // 2. Map MGSC.Direction to 2D rotation angle
            float targetAngle = DirectionToAngle(_targetCreature.LookDirection);
            transform.rotation = Quaternion.Euler(0f, 0f, targetAngle);
        }

        private static float DirectionToAngle(Direction dir)
        {
            if (dir == Direction.Center) return 0f;

            Vector2 dirVec = CellPosition.DirectionToVec2(dir);
            // Atan2 gives angle relative to +X. Subtracting 90 aligns 0 degrees with +Y (Up)
            return Mathf.Atan2(dirVec.y, dirVec.x) * Mathf.Rad2Deg - 90f;
        }
    }
}