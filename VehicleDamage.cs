using System;
using UnityEngine;

namespace REALDRIVE8D.Vehicles
{
    [Serializable]
    public class VehicleDamageState
    {
        [Range(0f, 1f)] public float front;
        [Range(0f, 1f)] public float rear;
        [Range(0f, 1f)] public float left;
        [Range(0f, 1f)] public float right;
        [Range(0f, 1f)] public float engine;
        [Range(0f, 1f)] public float suspension;
        [Range(0f, 1f)] public float tyres;
        public bool IsDamaged => front + rear + left + right + engine + suspension + tyres > 0.001f;
    }

    public sealed class VehicleDamage : MonoBehaviour
    {
        public const int FlatRepairCostPC = 500;
        [SerializeField] private VehicleDamageState damage = new VehicleDamageState();
        public VehicleDamageState Damage => damage;
        public event Action DamageChanged;

        public void ApplyImpact(Vector3 localImpact, float severity)
        {
            float amount = Mathf.Clamp01(severity);
            if (Mathf.Abs(localImpact.z) >= Mathf.Abs(localImpact.x))
            {
                if (localImpact.z >= 0) damage.front = Mathf.Clamp01(damage.front + amount);
                else damage.rear = Mathf.Clamp01(damage.rear + amount);
            }
            else
            {
                if (localImpact.x >= 0) damage.right = Mathf.Clamp01(damage.right + amount);
                else damage.left = Mathf.Clamp01(damage.left + amount);
            }
            damage.engine = Mathf.Clamp01(damage.engine + amount * 0.15f);
            damage.suspension = Mathf.Clamp01(damage.suspension + amount * 0.2f);
            DamageChanged?.Invoke();
        }

        public void RepairAll()
        {
            damage = new VehicleDamageState();
            DamageChanged?.Invoke();
        }
    }
}
