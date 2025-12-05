using UnityEngine;

namespace Szakdoga.RTS.Units
{
    public interface IDamageable
    {
        public int CurrentHealth { get; }
        public int MaxHealth { get; }
        public Transform Transform { get; }

        public void TakeDamage(int damage);
        public void Die();
    }
}