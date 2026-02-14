using System.Collections;
using System.Collections.Generic;
using Atlas.Minigame.ConveyorSorter.Loader;
using Atlas.Minigame.ConveyorSorter.Models;
using Atlas.Minigame.ConveyorSorter.States;
using Atlas.Minigame.ConveyorSorter.UI;
using Atlas.MiniKit;
using Atlas.MiniKit.Loader;
using Atlas.MiniKit.StateMachine.States.Base;
using Atlas.MiniKit.UI.Panels.Active;
using UnityEngine;

namespace Atlas.Minigame.ConveyorSorter
{
    public class MGConveyorSorter : GridMinigame<MGConveyorSorter, ConveyorSorterTile>
    {
        public override BaseActiveState<MGConveyorSorter> GetActive()
        {
            return new ActiveState(this);
        }

        public override BaseMinigameActiveOverlay GetActiveOverlay()
        {
            return new ActiveOverlay();
        }

        protected override GridMinigameLoader<MGConveyorSorter, ConveyorSorterTile> GetLoader()
        {
            return new ConveyorSorterLoader(this);
        }
    }
}