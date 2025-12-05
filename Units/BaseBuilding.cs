using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Events;

namespace Szakdoga.RTS.Units
{
    public class BaseBuilding : AbstractCommandable
    {
        public int QueueSize => buildingQueue.Count;
        public AbstractUnitSO[] Queue => buildingQueue.ToArray();
        [field: SerializeField] public float CurrentQueueStartTime { get; private set; }
        [field: SerializeField] public AbstractUnitSO BuildingUnit { get; private set; }
        [field: SerializeField] public MeshRenderer MainRenderer { get; private set; }
        [field: SerializeField] public BuildingSO BuildingSO { get; private set; }
        [SerializeField] private Material primaryMaterial;
        [SerializeField] private NavMeshObstacle navMeshObstacle;
        [SerializeField] private bool isUnderConstruction = false;

        public delegate void QueueUpdatedEvent(AbstractUnitSO[] unitsInQueue);
        public event QueueUpdatedEvent OnQueueUpdated;

        private List<AbstractUnitSO> buildingQueue = new(MAX_QUEUE_SIZE);
        private const int MAX_QUEUE_SIZE = 5;
        [SerializeField] private float spawnBackwardOffset = 2f;

        private void Awake()
        {
            BuildingSO = UnitSO as BuildingSO;
        }

        protected override void Start()
        {
            base.Start();
            if (MainRenderer != null)
            {
                if (!isUnderConstruction)
                {
                    MainRenderer.material = primaryMaterial;
                }
            }
            Bus<UnitDeathEvent>.OnEvent -= HandleUnitDeath;
        }

        public void BuildUnit(AbstractUnitSO unit)
        {
            if (buildingQueue.Count == MAX_QUEUE_SIZE)
            {
                Debug.Log("BuildUnit calles when the queue was already full! This is not supported!");
                return;
            }

            Bus<SupplyEvent>.Raise(new SupplyEvent(-unit.Cost.Wood, unit.Cost.WoodSO));
            Bus<SupplyEvent>.Raise(new SupplyEvent(-unit.Cost.Stone, unit.Cost.StoneSO));

            buildingQueue.Add(unit);
            if (buildingQueue.Count == 1)
            {
                StartCoroutine(DoBuildUnit());
            }
            else
            {
                OnQueueUpdated?.Invoke(buildingQueue.ToArray());
            }
        }

        public void CancelBuildingUnit(int index)
        {
            if (index < 0 || index >= buildingQueue.Count)
            {
                Debug.Log("Attempting to cancel building a unit outside the bounds of the queue!");
                return;
            }

            AbstractUnitSO unitSO = buildingQueue[index];
            Bus<SupplyEvent>.Raise(new SupplyEvent(unitSO.Cost.Wood, unitSO.Cost.WoodSO));
            Bus<SupplyEvent>.Raise(new SupplyEvent(unitSO.Cost.Stone, unitSO.Cost.StoneSO));

            buildingQueue.RemoveAt(index);
            if (index == 0)
            {
                StopAllCoroutines();

                if (buildingQueue.Count > 0)
                {
                    StartCoroutine(DoBuildUnit());
                }
                else
                {
                    OnQueueUpdated?.Invoke(buildingQueue.ToArray());
                }
            }
            else
            {
                OnQueueUpdated?.Invoke(buildingQueue.ToArray());
            }
        }

        public void ShowGhostVisuals()
        {
            isUnderConstruction = true;
            if (MainRenderer != null)
            {
                MainRenderer.material = BuildingSO.PlacementMaterial;
            }
            else
            {
                var fallbackRenderer = GetComponentInChildren<MeshRenderer>();
                if (fallbackRenderer != null)
                {
                    fallbackRenderer.material = BuildingSO.PlacementMaterial;
                    MainRenderer = fallbackRenderer;
                }
            }
            Bus<UnitDeathEvent>.OnEvent -= HandleUnitDeath;
            Bus<UnitDeathEvent>.OnEvent += HandleUnitDeath;
        }

        public void CompleteConstruction()
        {
            isUnderConstruction = false;
            if (MainRenderer != null && primaryMaterial != null)
            {
                MainRenderer.material = primaryMaterial;
            }
        }

        private void HandleUnitDeath(UnitDeathEvent evt)
        {
            if (evt.Unit.TryGetComponent(out IBuildingBuilder buildingBuilder))
            {
                Bus<UnitDeathEvent>.OnEvent -= HandleUnitDeath;
            }
        }

        private void OnDestroy()
        {
            Bus<UnitDeathEvent>.OnEvent -= HandleUnitDeath;
        }


        private IEnumerator DoBuildUnit()
        {
            while (buildingQueue.Count > 0)
            {
                BuildingUnit = buildingQueue[0];
                CurrentQueueStartTime = Time.time;
                OnQueueUpdated?.Invoke(buildingQueue.ToArray());

                yield return new WaitForSeconds(BuildingUnit.BuildTime);

                Vector3 desired = transform.position - transform.forward * spawnBackwardOffset;
                Vector3 spawnPos = desired;
#if UNITY_AI_NAVIGATION || UNITYENGINE_AI
                NavMeshHit hit;
                if (NavMesh.SamplePosition(desired, out hit, 3f, NavMesh.AllAreas))
                {
                    spawnPos = hit.position;
                }
#endif
                Instantiate(BuildingUnit.Prefab, spawnPos, Quaternion.identity);
                buildingQueue.RemoveAt(0);
            }
            OnQueueUpdated?.Invoke(buildingQueue.ToArray());
        }
    }
}