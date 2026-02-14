using Atlas.Minigame.ConveyorSorter.Models;
using Atlas.MiniKit.StateMachine.States.Base;

namespace Atlas.Minigame.ConveyorSorter.States
{
    internal class ActiveState : BaseActiveState<MGConveyorSorter>
    {
        public ActiveState(MGConveyorSorter minigame) : base(minigame)
        {
        }

        protected override void Enter()
        {
        }

        protected override void Exit()
        {
        }

        protected override void Tick(float deltaTime)
        {
        }

        protected override bool ShouldEnd()
        {
            return false;
        }
    }
}