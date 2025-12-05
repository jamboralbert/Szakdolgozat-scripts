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
    [NodeDescription(name: "Move to Target Location", story: "[Agent] moves to [TargetLocation] .", category: "Action/Navigation", id: "09dd483a65506e0455bb01a32d348c1d")]
    public partial class MoveToTargetLocationAction : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Agent;
        [SerializeReference] public BlackboardVariable<Vector3> TargetLocation;

        private NavMeshAgent agent;
        private Animator animator;

        protected override Status OnStart()
        {
            if (Agent == null || Agent.Value == null)
            {
                return Status.Failure;
            }

            Agent.Value.TryGetComponent(out animator);

            if (!Agent.Value.TryGetComponent(out agent))
            {
                return Status.Failure;
            }
            float dist = Vector3.Distance(agent.transform.position, TargetLocation.Value);
            if (dist < agent.stoppingDistance)
            {
                return Status.Success;
            }

            agent.SetDestination(TargetLocation.Value);

            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            if (animator != null)
            {
                animator.SetFloat(AnimationConstants.SPEED, agent.velocity.magnitude);
            }

            if (agent == null)
            {
                return Status.Failure;
            }

            bool pathPending = agent.pathPending;
            float remain = agent.remainingDistance;

            if (!pathPending && remain <= agent.stoppingDistance)
            {
                return Status.Success;
            }
            return Status.Running;
        }

        protected override void OnEnd()
        {
            if (animator != null)
            {
                animator.SetFloat(AnimationConstants.SPEED, 0);
            }
        }
    }
}