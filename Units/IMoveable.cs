using UnityEngine;

namespace Szakdoga.RTS.Units
{
    public interface IMoveable
    {
        void MoveTo(Vector3 position);
        void Stop();
    }
}