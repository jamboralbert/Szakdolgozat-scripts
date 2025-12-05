using System.Collections.Generic;
using System.Linq;
using Szakdoga.RTS.Commands;
using Szakdoga.RTS.Eventbus;
using Szakdoga.RTS.Events;
using Szakdoga.RTS.Units;
using UnityEngine;
using UnityEngine.Events;
using Szakdoga.RTS.UI.Components;

namespace Szakdoga.RTS.UI.Containers
{
    public class ActionsUI : MonoBehaviour, IUIElement<HashSet<AbstractCommandable>>
    {
        [SerializeField] private UIActionButton[] ActionButtons;
        private HashSet<AbstractCommandable> selectedUnits = new(12);

        public void EnableFor(HashSet<AbstractCommandable> selectedUnits)
        {
            RefreshButtons(selectedUnits);
        }

        public void Disable()
        {
            foreach (UIActionButton actionButton in ActionButtons)
            {
                actionButton.Disable();
            }
        }

        private void RefreshButtons(HashSet<AbstractCommandable> selectedUnits)
        {
            if (selectedUnits.Count == 0)
            {
                Disable();
                return;
            }

            IEnumerable<BaseCommand> availableCommands = selectedUnits.ElementAt(0).AvailableCommands;

            if (availableCommands == null)
            {
                Disable();
                return;
            }

            foreach (AbstractCommandable commandable in selectedUnits)
            {
                if (commandable.AvailableCommands == null) continue;
                availableCommands = availableCommands.Intersect(commandable.AvailableCommands);
            }

            for (int i = 0; i < ActionButtons.Length; i++)
            {
                BaseCommand actionForSlot = availableCommands.Where(action => action.Slot == i).FirstOrDefault();

                if (actionForSlot != null)
                {
                    ActionButtons[i].EnableFor(actionForSlot, selectedUnits, HandleClick(actionForSlot));
                }
                else
                {
                    ActionButtons[i].Disable();
                }
            }
        }

        private UnityAction HandleClick(BaseCommand action)
        {
            return () => Bus<CommandSelectedEvent>.Raise(new CommandSelectedEvent(action));
        }
    }
}