using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

namespace Szakdoga.RTS.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Sample Position", story: "Set [TargetLocation] to the closest point on the NavMesh to [Target] .", category: "Action", id: "0d0756b9526dbd0c76cc3dea77a4bc6f")]
    public partial class SamplePositionAction : Action
    {
        [SerializeReference] public BlackboardVariable<Vector3> TargetLocation;
        [SerializeReference] public BlackboardVariable<GameObject> Target;
        [SerializeReference] public BlackboardVariable<float> Radius = new(15);

        protected override Status OnStart()
        {
            if (Target.Value == null || !Target.Value.TryGetComponent(out NavMeshAgent agent)) return Status.Failure;

            NavMeshQueryFilter queryFilter = new();
            queryFilter.agentTypeID = agent.agentTypeID;
            queryFilter.areaMask = agent.areaMask;

            if (NavMesh.SamplePosition(Target.Value.transform.position, out NavMeshHit hit, Radius, queryFilter))
            {
                TargetLocation.Value = hit.position;
                return Status.Success;
            }
            return Status.Failure;
        }
    }
}