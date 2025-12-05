using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Units;

namespace Szakdoga.RTS.Events
{
    public struct UnitDeathEvent : IEvent
    {
        public AbstractUnit Unit { get; private set; }
        public UnitDeathEvent(AbstractUnit unit)
        {
            Unit = unit;
        }
    }
}