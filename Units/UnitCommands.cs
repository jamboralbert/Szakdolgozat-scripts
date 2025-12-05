using Unity.Behavior;

namespace Szakdoga.RTS.Units
{
    [BlackboardEnum]
    public enum UnitCommands
    {
        Stop,
        Move,
        Gather,
        ReturnSupplies,
        BuildBuilding,
        Attack
    }
}

