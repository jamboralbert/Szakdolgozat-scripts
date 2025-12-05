using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Szakdoga.RTS.Units;
using UnityEngine.AI;
using Szakdoga.RTS.Utilities;
using System.Collections.Generic;

namespace Szakdoga.RTS.Behavior
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Attack Target", story: "[Self] attacks [Target] until it dies.", category: "Action", id: "43c456e1e0fe15337867cc9c24f87942")]
    public partial class AttackTargetAction : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        [SerializeReference] public BlackboardVariable<GameObject> Target;
        [SerializeReference] public BlackboardVariable<AttackConfigSO> AttackConfig;
        [SerializeReference] public BlackboardVariable<List<GameObject>> NearbyEnemies;

        private NavMeshAgent navMeshAgent;
        private AbstractUnit unit;
        private Transform selfTransform;
        private Animator animator;

        private IDamageable targetDamageable;
        private Transform targetTransform;

        private float lastAttackTime;

        protected override Status OnStart()
        {
            if (!HasValidInputs()) return Status.Failure;

            selfTransform = Self.Value.transform;
            navMeshAgent = selfTransform.GetComponent<NavMeshAgent>();
            animator = selfTransform.GetComponent<Animator>();
            unit = selfTransform.GetComponent<AbstractUnit>();

            targetTransform = Target.Value.transform;
            targetDamageable = Target.Value.GetComponent<IDamageable>();

            if (!NearbyEnemies.Value.Contains(Target.Value))
            {
                navMeshAgent.SetDestination(targetTransform.position);
                navMeshAgent.isStopped = false;
                if (animator != null)
                {
                    animator.SetBool(AnimationConstants.ATTACK, false);
                }
            }
            else
            {
                navMeshAgent.isStopped = true;
            }

            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            if (Target.Value == null || targetDamageable.CurrentHealth == 0) return Status.Success;

            if (animator != null)
            {
                animator.SetFloat(AnimationConstants.SPEED, navMeshAgent.velocity.magnitude);
            }

            if (!NearbyEnemies.Value.Contains(Target.Value))
            {
                return Status.Running;
            }

            navMeshAgent.isStopped = true;
            Quaternion lookRotation = Quaternion.LookRotation(
                (targetTransform.position - selfTransform.position).normalized,
                Vector3.up);

            selfTransform.rotation = Quaternion.Euler(
                selfTransform.rotation.eulerAngles.x,
                lookRotation.eulerAngles.y,
                selfTransform.rotation.eulerAngles.z
            );

            if (animator != null)
            {
                animator.SetBool(AnimationConstants.ATTACK, true);
            }

            if (Time.time >= lastAttackTime + AttackConfig.Value.AttackDelay)
            {
                lastAttackTime = Time.time;
                targetDamageable.TakeDamage(AttackConfig.Value.Damage);
            }

            return Status.Running;
        }

        protected override void OnEnd()
        {
            if (animator != null)
            {
                animator.SetBool(AnimationConstants.ATTACK, false);
            }
            if (navMeshAgent != null && navMeshAgent.enabled && navMeshAgent.gameObject.activeInHierarchy)
            {
                bool canResume = true;
#if UNITY_AI_NAVIGATION || UNITYENGINE_AI
                    try
                    {
                        if (!navMeshAgent.isOnNavMesh)
                        {
                            canResume = false;
                        }
                    }
                    catch
                    {
                        canResume = false;
                    }
#endif
                if (canResume)
                {
                    navMeshAgent.isStopped = false;
                }
            }
        }

        private bool HasValidInputs() => Self.Value != null && Self.Value.TryGetComponent(out NavMeshAgent _)
            && Self.Value.TryGetComponent(out AbstractUnit _)
            && Target.Value != null && Target.Value.TryGetComponent(out IDamageable _)
            && AttackConfig.Value != null
            && NearbyEnemies.Value != null;
    }
}