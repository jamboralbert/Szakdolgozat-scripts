using Szakdoga.RTS.Environment;
using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Events;
using TMPro;
using UnityEngine;

namespace Szakdoga.RTS.Player
{
    public class Supplies : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI woodText;
        [SerializeField] private TextMeshProUGUI stoneText;
        [SerializeField] private TextMeshProUGUI populationText;

        [SerializeField] private SupplySO woodSO;
        [SerializeField] private SupplySO stoneSO;

        public static int Wood { get; private set; }
        public static int Stone { get; private set; }
        public static int Population { get; private set; }
        public static int PopulationLimit { get; private set; }

        private void Awake()
        {
            Bus<SupplyEvent>.OnEvent += HandleSupplyEvent;
            Bus<SupplyEvent>.Raise(new SupplyEvent(200, woodSO));
            Bus<SupplyEvent>.Raise(new SupplyEvent(100, stoneSO));
        }

        private void OnDestroy()
        {
            Bus<SupplyEvent>.OnEvent -= HandleSupplyEvent;
        }

        private void HandleSupplyEvent(SupplyEvent evt)
        {
            if (evt.Supply.Equals(woodSO))
            {
                Wood += evt.Amount;
                woodText.SetText(Wood.ToString());
            }
            else if (evt.Supply.Equals(stoneSO))
            {
                Stone += evt.Amount;
                stoneText.SetText(Stone.ToString());
            }
        }
    }
}