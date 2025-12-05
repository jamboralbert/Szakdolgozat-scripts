using Szakdoga.RTS.Environment;
using Szakdoga.RTS.Units;
using UnityEngine;

namespace Szakdoga.RTS.Commands
{
    [CreateAssetMenu(fileName = "Gather Action", menuName = "Units/Commands/Gather", order = 105)]
    public class GatherCommand : BaseCommand
    {
        [SerializeField] private AbstractUnitSO hangarSO;
        public override bool CanHandle(CommandContext context)
        {
            return context.Commandable is Worker
            && context.Hit.collider != null
            && IsGatherableSupplyOrHangar(context.Hit.collider);
        }

        public override void Handle(CommandContext context)
        {
            Worker worker = context.Commandable as Worker;
            if (context.Hit.collider.TryGetComponent(out GatherableSupply supply))
            {
                worker.Gather(supply);
            }
            else if (IsHangar(context.Hit.collider) && worker.HasSupplies)
            {
                worker.ReturnSupplies(context.Hit.collider.gameObject);
            }
            else
            {
                worker.MoveTo(context.Hit.collider.gameObject.transform.position);
            }
        }

        public override bool IsLocked(CommandContext context)
        {
            return false;
        }

        private bool IsGatherableSupplyOrHangar(Collider collider) => collider.TryGetComponent(out GatherableSupply _) || IsHangar(collider);

        private bool IsHangar(Collider collider) => collider.TryGetComponent(out BaseBuilding building) && building.UnitSO.Equals(hangarSO);
    }
}