using Szakdoga.RTS.Player;
using Szakdoga.RTS.Units;
using UnityEngine;

namespace Szakdoga.RTS.Commands
{

    [CreateAssetMenu(fileName = "Build Unit", menuName = "Buildings/Commands/Build Unit", order = 120)]

    public class BuildUnitCommand : BaseCommand
    {
        [field: SerializeField] public AbstractUnitSO Unit { get; private set; }

        public override bool CanHandle(CommandContext context)
        {
            return context.Commandable is BaseBuilding && HasEnoughSupplies();
        }

        public override void Handle(CommandContext context)
        {
            if (!HasEnoughSupplies()) return;
            BaseBuilding building = (BaseBuilding)context.Commandable;
            building.BuildUnit(Unit);
        }

        public override bool IsLocked(CommandContext context)
        {
            return false;
        }

        private bool HasEnoughSupplies() => Unit.Cost.Wood <= Supplies.Wood && Unit.Cost.Stone <= Supplies.Stone;
    }
}