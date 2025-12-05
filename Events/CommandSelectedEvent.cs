using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Commands;

namespace Szakdoga.RTS.Events
{
    public struct CommandSelectedEvent : IEvent
    {
        public BaseCommand Command { get; }

        public CommandSelectedEvent(BaseCommand command)
        {
            Command = command;
        }
    }
}