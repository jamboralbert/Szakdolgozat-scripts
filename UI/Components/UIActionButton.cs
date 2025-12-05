using UnityEngine.UI;
using UnityEngine;
using Szakdoga.RTS.Commands;
using UnityEngine.Events;
using System.Collections.Generic;
using Szakdoga.RTS.Units;
using System.Linq;

namespace Szakdoga.RTS.UI.Components
{
    [RequireComponent(typeof(Button))]
    public class UIActionButton : MonoBehaviour, IUIElement<BaseCommand, IEnumerable<AbstractCommandable>, UnityAction>
    {
        [SerializeField] private Image Icon;
        [SerializeField] private Image Background;
        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
            Disable();
        }

        public void EnableFor(BaseCommand action, IEnumerable<AbstractCommandable> selectedUnits, UnityAction onClick)
        {
            button.onClick.RemoveAllListeners();
            SetIcon(action.Icon);
            button.interactable = selectedUnits.Any(commandable => !action.IsLocked(new CommandContext(commandable, new RaycastHit())));
            button.onClick.AddListener(onClick);
        }

        public void Disable()
        {
            SetIcon(null);
            button.interactable = false;
            button.onClick.RemoveAllListeners();
        }

        private void SetIcon(Sprite icon)
        {
            if (icon == null)
            {
                Icon.enabled = false;
            }
            else
            {
                Icon.sprite = icon;
                Icon.enabled = true;
            }
        }
    }
}