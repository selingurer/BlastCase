using System;
using System.Collections.Generic;
using System.Threading;
using Controller;
using Cysharp.Threading.Tasks;
using Game.Game.Grid;
using ScriptableObject;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace Game
{
    public class CubeFactory : IStartable, IDisposable
    {
        private TilePool tilePool;
        private IGridService gridService;

        [Inject]
        public CubeFactory(TilePool tilePool, IGridService gridService)
        {
            this.tilePool = tilePool;
            this.gridService = gridService;
        }

        public async UniTask SpawnRandomCube()
        {
            await UniTask.WaitUntil(() => gridService.Cells != null, cancellationToken: CancellationToken.None);

            TileCell[,] cells = gridService.Cells;

            List<GridPlaceableType> randomTypes = new List<GridPlaceableType>
            {
                GridPlaceableType.BlueCube,
                GridPlaceableType.RedCube,
                GridPlaceableType.GreenCube,
                GridPlaceableType.PupleCube,
                GridPlaceableType.YellowCube,
            };
            int orderInLayer = 1;

            for (int r = 0; r < gridService.Rows; r++)
            {
                orderInLayer++;

                for (int c = 0; c < gridService.Cols; c++)
                {
                    TileCell cell = cells[r, c];

                    // 1) Random cube tipi seç
                    GridPlaceableType type = randomTypes[Random.Range(0, randomTypes.Count)];

                    // 2) Pool’dan cube çek
                    IGridPlaceable cube = tilePool.Get(type);

                    // 3) Pozisyona yerleştir
                    PlaceCubeOnCell(cube, cell, orderInLayer);
                }
            }
        }

        private void PlaceCubeOnCell(IGridPlaceable cube, TileCell cell, int orderInLayer)
        {
            GameObject go = (cube as MonoBehaviour).gameObject;

            go.GetComponent<SpriteRenderer>().sortingOrder = orderInLayer;
            go.transform.position = cell.WorldPos;
            cell.OccupiedObject = cube;
        }

        public void Start()
        {
        }

        public void Dispose()
        {
        }
    }
}