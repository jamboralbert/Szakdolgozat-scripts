using System.Collections.Generic;
using UnityEngine;

namespace Szakdoga.RTS.Utilities
{
    public struct ClosestGameobjectComparer : IComparer<GameObject>
    {
        private Vector3 targetPosition;

        public ClosestGameobjectComparer(Vector3 position)
        {
            targetPosition = position;
        }

        public int Compare(GameObject x, GameObject y)
        {
            return (x.transform.position - targetPosition).sqrMagnitude
                .CompareTo((y.transform.position - targetPosition).sqrMagnitude);
        }
    }
}