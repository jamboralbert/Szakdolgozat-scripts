using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Szakdoga.RTS.Units;
using System.Collections.Generic;



namespace Szakdoga.RTS.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Find Closest Hangar", story: "[Unit] finds nearest [Hangar] .", category: "Actions/Units", id: "5c8da3a5a81ca26944f99fb9d2f9a84d")]
    public partial class FindClosestHangarAction : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Unit;
        [SerializeReference] public BlackboardVariable<GameObject> Hangar;
        [SerializeReference] public BlackboardVariable<float> SearchRadius = new(20);
        [SerializeReference] public BlackboardVariable<BuildingSO> HangarBuilding;

        protected override Status OnStart()
        {
            if (Unit == null || Unit.Value == null)
            {
                return Status.Failure;
            }
            if (HangarBuilding == null || HangarBuilding.Value == null)
            {
                return Status.Failure;
            }

            Collider[] colliders = Physics.OverlapSphere(Unit.Value.transform.position, SearchRadius.Value, LayerMask.GetMask("Buildings"));

            List<BaseBuilding> nearbyHangars = new();

            foreach (Collider collider in colliders)
            {
                if (collider.TryGetComponent(out BaseBuilding building) && building.UnitSO.Equals(HangarBuilding.Value))
                {
                    nearbyHangars.Add(building);
                }
            }

            if (nearbyHangars.Count == 0)
            {
                return Status.Failure;
            }

            Hangar.Value = nearbyHangars[0].gameObject;
            return Status.Success;
        }
    }
}