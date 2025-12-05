using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Units;

namespace Szakdoga.RTS.Events
{
    public struct UnitSelectedEvent : IEvent
    {
        public ISelectable Unit { get; private set; }
        public UnitSelectedEvent(ISelectable unit)
        {
            Unit = unit;
        }
    }
}