using System.Threading;
using Atlas.Minigame.ConveyorSorter.Models;
using Atlas.MiniKit.Loader;
using Atlas.MiniKit.Models.Grid;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Atlas.Minigame.ConveyorSorter.Loader
{
    public class ConveyorSorterLoader : GridMinigameLoader<MGConveyorSorter, ConveyorSorterTile>
    {
        public ConveyorSorterLoader(MGConveyorSorter minigame) : base(minigame)
        {
        }

        protected override UniTask BeforeBuildGrid(CancellationToken token, MinigameGrid<ConveyorSorterTile> grid)
        {
            return  UniTask.CompletedTask;
        }

        protected override void OnTileBuilt(GameObject obj, MinigameTile<ConveyorSorterTile> tile, Vector2Int coords)
        {
        }

        protected override UniTask AfterBuildGrid(CancellationToken token, MinigameGrid<ConveyorSorterTile> grid)
        {
            return UniTask.CompletedTask;
        }
    }
}