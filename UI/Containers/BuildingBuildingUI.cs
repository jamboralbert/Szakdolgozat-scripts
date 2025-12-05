using System.Collections;
using Szakdoga.RTS.UI.Components;
using Szakdoga.RTS.Units;
using UnityEngine;

namespace Szakdoga.RTS.UI.Containers
{
    public class BuildingBuildingUI : MonoBehaviour, IUIElement<BaseBuilding>
    {
        [SerializeField] private UIBuildQueueButton[] unitButtons;
        [SerializeField] private ProgressBar progressBar;

        private Coroutine buildCoroutine;
        private BaseBuilding building;

        public void EnableFor(BaseBuilding item)
        {
            progressBar.SetProgress(0);
            gameObject.SetActive(true);
            building = item;
            building.OnQueueUpdated += HandleQueueUpdated;
            SetupUnitButtons();

            buildCoroutine = StartCoroutine(UpdateUnitProgress());
        }

        private void SetupUnitButtons()
        {
            if (building == null || unitButtons == null)
            {
                return;
            }

            int i = 0;
            for (; i < building.QueueSize && i < unitButtons.Length; i++)
            {
                if (unitButtons[i] == null)
                {
                    Debug.LogWarning($"unitButtons[{i}] is null in BuildingBuildingUI!");
                    continue;
                }
                int index = i;
                unitButtons[i].EnableFor(building.Queue[i], () => building.CancelBuildingUnit(index));
            }
            for (; i < unitButtons.Length; i++)
            {
                if (unitButtons[i] != null)
                {
                    unitButtons[i].Disable();
                }
            }
        }

        public void Disable()
        {
            if (building != null)
            {
                building.OnQueueUpdated -= HandleQueueUpdated;
            }
            gameObject.SetActive(false);
            building = null;
            buildCoroutine = null;
        }

        private void HandleQueueUpdated(AbstractUnitSO[] unitsInQueue)
        {
            if (building == null)
            {
                return;
            }

            if (unitsInQueue.Length == 1 && buildCoroutine == null)
            {
                buildCoroutine = StartCoroutine(UpdateUnitProgress());
            }
            SetupUnitButtons();
        }

        private IEnumerator UpdateUnitProgress()
        {
            while (building != null && building.QueueSize > 0)
            {
                float startTime = building.CurrentQueueStartTime;
                float endtime = startTime + building.BuildingUnit.BuildTime;
                float progress = Mathf.Clamp01((Time.time - startTime) / (endtime - startTime));
                progressBar.SetProgress(progress);
                yield return null;
            }
            if (building.QueueSize == 0)
            {
                progressBar.SetProgress(0);
            }
        }
    }
}