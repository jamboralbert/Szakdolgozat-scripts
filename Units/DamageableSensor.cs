using System.Collections.Generic;
using System.Linq;
using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Events;
using UnityEngine;

namespace Szakdoga.RTS.Units
{
    [RequireComponent(typeof(SphereCollider))]
    public class DamageableSensor : MonoBehaviour
    {
        public List<IDamageable> Damageables => damageables.ToList();
        public delegate void UnitDetectionEvent(IDamageable damageable);
        public event UnitDetectionEvent OnUnitEnter;
        public event UnitDetectionEvent OnUnitExit;

        private new SphereCollider collider;
        private HashSet<IDamageable> damageables = new();

        private void Awake()
        {
            collider = GetComponent<SphereCollider>();
        }

        private void OnTriggerEnter(Collider collider)
        {
            if (collider.TryGetComponent(out AbstractUnit unit))
            {
                IDamageable damageable = unit;
                damageables.Add(damageable);
                OnUnitEnter?.Invoke(damageable);
            }

            if (damageables.Count == 1)
            {
                Bus<UnitDeathEvent>.OnEvent += HandleUnitDeath;
            }
        }

        private void OnTriggerExit(Collider collider)
        {
            if (collider.TryGetComponent(out AbstractUnit unit))
            {
                IDamageable damageable = unit;
                damageables.Remove(damageable);
                OnUnitExit?.Invoke(damageable);
            }

            if (damageables.Count == 0)
            {
                Bus<UnitDeathEvent>.OnEvent -= HandleUnitDeath;
            }
        }

        private void OnDestroy()
        {
            Bus<UnitDeathEvent>.OnEvent -= HandleUnitDeath;
        }

        private void HandleUnitDeath(UnitDeathEvent evt)
        {
            if (damageables.Remove(evt.Unit))
            {
                OnTriggerExit(evt.Unit.GetComponent<Collider>());
            }
        }

        public void SetupFrom(AttackConfigSO attackConfig)
        {
            collider.radius = attackConfig.AttackRange;
        }
    }
}