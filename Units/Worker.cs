using System;
using Szakdoga.RTS.Behavior;
using Szakdoga.RTS.Commands;
using Szakdoga.RTS.Environment;
using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Events;
using Unity.Behavior;
using UnityEngine;

namespace Szakdoga.RTS.Units
{
    public class Worker : AbstractUnit, IBuildingBuilder
    {
        public bool HasSupplies
        {
            get
            {
                if (graphAgent != null && graphAgent.GetVariable("SupplyAmountHeld", out BlackboardVariable<int> heldVariable))
                {
                    return heldVariable.Value > 0;
                }

                return false;
            }
        }

        [SerializeField] private BaseCommand CancelBuildingCommand;

        protected override void Start()
        {
            base.Start();
            if (graphAgent.GetVariable("GatherSuppliesEvent", out BlackboardVariable<GatherSuppliesEventChannel> eventChannelVariable))
            {
                eventChannelVariable.Value.Event += HandleGatherSupplies;
            }
        }

        public void Gather(GatherableSupply supply)
        {
            graphAgent.SetVariableValue("Supply", supply);
            graphAgent.SetVariableValue("TargetGameObject", supply.gameObject);
            graphAgent.SetVariableValue("Command", UnitCommands.Gather);
        }

        public void ReturnSupplies(GameObject hangar)
        {
            graphAgent.SetVariableValue("Hangar", hangar);
            graphAgent.SetVariableValue("Command", UnitCommands.ReturnSupplies);
        }

        public GameObject Build(BuildingSO building, Vector3 targetLocation)
        {
            GameObject instance = Instantiate(building.Prefab, targetLocation, Quaternion.identity);
            if (instance.TryGetComponent(out BaseBuilding baseBuilding))
            {
                baseBuilding.ShowGhostVisuals();
            }
            else
            {
                Debug.LogError($"Missing BaseBuilding on Prefab for BuildingSO \"{building.name}\"! Cannot build!");
                return null;
            }

            graphAgent.SetVariableValue("BuildingSO", building);
            graphAgent.SetVariableValue("TargetLocation", targetLocation);
            graphAgent.SetVariableValue("Ghost", instance);
            graphAgent.SetVariableValue("Command", UnitCommands.BuildBuilding);

            SetCommandOverrides(new BaseCommand[] { CancelBuildingCommand });
            Bus<UnitSelectedEvent>.Raise(new UnitSelectedEvent(this));
            Bus<SupplyEvent>.Raise(new SupplyEvent(-building.Cost.Wood, building.Cost.WoodSO));
            Bus<SupplyEvent>.Raise(new SupplyEvent(-building.Cost.Stone, building.Cost.StoneSO));

            return instance;
        }

        public void CancelBuilding()
        {
            BuildingSO buildingSO = null;

            if (graphAgent.GetVariable("Ghost", out BlackboardVariable<GameObject> ghostVariable)
                && ghostVariable.Value != null)
            {
                Destroy(ghostVariable.Value);
            }
            if (graphAgent.GetVariable("BuildingUnderConstruction", out BlackboardVariable<BaseBuilding> buildingVariable)
                && buildingVariable.Value != null)
            {
                Destroy(buildingVariable.Value.gameObject);
            }

            if (buildingSO != null)
            {
                Bus<SupplyEvent>.Raise(new SupplyEvent(Mathf.FloorToInt(0.75f * buildingSO.Cost.Wood), buildingSO.Cost.WoodSO));
                Bus<SupplyEvent>.Raise(new SupplyEvent(Mathf.FloorToInt(0.75f * buildingSO.Cost.Stone), buildingSO.Cost.StoneSO));
            }

            else if (graphAgent.GetVariable("BuildingSO", out BlackboardVariable<BuildingSO> buildingSOVariable)
                && buildingSOVariable.Value != null)
            {
                buildingSO = buildingSOVariable.Value;
                Bus<SupplyEvent>.Raise(new SupplyEvent(Mathf.FloorToInt(0.75f * buildingSO.Cost.Wood), buildingSO.Cost.WoodSO));
                Bus<SupplyEvent>.Raise(new SupplyEvent(Mathf.FloorToInt(0.75f * buildingSO.Cost.Stone), buildingSO.Cost.StoneSO));
            }

            SetCommandOverrides(Array.Empty<BaseCommand>());
            Stop();
        }

        private void HandleGatherSupplies(GameObject self, int amount, SupplySO supply)
        {
            Bus<SupplyEvent>.Raise(new SupplyEvent(amount, supply));
        }
    }
}