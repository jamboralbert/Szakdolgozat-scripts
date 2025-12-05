using UnityEngine;
using Szakdoga.RTS.Environment;

namespace Szakdoga.RTS.Units
{
    [CreateAssetMenu(fileName = "Supply Cost", menuName = "Supply Cost", order = 5)]
    public class SupplyCostSO : ScriptableObject
    {
        [field: SerializeField] public int Wood { get; private set; } = 50;
        [field: SerializeField] public SupplySO WoodSO { get; private set; }
        [field: SerializeField] public int Stone { get; private set; } = 0;
        [field: SerializeField] public SupplySO StoneSO { get; private set; }
    }
}
