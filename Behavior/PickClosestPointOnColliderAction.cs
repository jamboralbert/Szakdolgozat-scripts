using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

namespace Szakdoga.RTS.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Pick Closest Point on Collider", story: "Set [TargetLocation] to the closest point to [Target] on [Collider] .", category: "Action", id: "0c38b578e7033fcb81b2a96d67356a6e")]
    public partial class PickClosestPointOnColliderAction : Action
    {
        [SerializeReference] public BlackboardVariable<Vector3> TargetLocation;
        [SerializeReference] public BlackboardVariable<GameObject> Target;
        [SerializeReference] public BlackboardVariable<GameObject> Collider;

        protected override Status OnStart()
        {
            if (Target.Value == null || Collider.Value == null || !Collider.Value.TryGetComponent(out Collider collider))
            {
                return Status.Failure;
            }

            TargetLocation.Value = collider.ClosestPoint(Target.Value.transform.position);

            return Status.Success;
        }
    }
}