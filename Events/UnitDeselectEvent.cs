using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Units;

namespace Szakdoga.RTS.Events
{
    public struct UnitDeselectedEvent : IEvent
    {
        public ISelectable Unit { get; private set; }
        public UnitDeselectedEvent(ISelectable unit)
        {
            Unit = unit;
        }
    }
}