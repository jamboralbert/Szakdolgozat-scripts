using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Units;

namespace Szakdoga.RTS.Events
{
    public struct UnitSpawnEvent : IEvent
    {
        public AbstractUnit Unit { get; private set; }
        public UnitSpawnEvent(AbstractUnit unit)
        {
            Unit = unit;
        }
    }
}