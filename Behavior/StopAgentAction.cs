using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
using Szakdoga.RTS.Utilities;

namespace Szakdoga.RTS.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Stop Agent", story: "[Agent] stops moving.", category: "Action/Navigation", id: "ecd1a8ec8d4ea503f55ead9860461c34")]
    public partial class StopAgentAction : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Agent;

        protected override Status OnStart()
        {
            if (Agent.Value.TryGetComponent(out NavMeshAgent agent))
            {
                if (agent.TryGetComponent(out Animator animator))
                {
                    animator.SetFloat(AnimationConstants.SPEED, 0);
                }
                agent.ResetPath();
                return Status.Success;
            }

            return Status.Failure;
        }
    }
}
