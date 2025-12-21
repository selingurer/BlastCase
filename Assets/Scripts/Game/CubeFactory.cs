using System;
using System.Collections.Generic;
using System.Linq;
using Controller;
using Cysharp.Threading.Tasks;
using Event;
using Event.Game;
using Game.Game.Grid;
using Service;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace Game
{
    public class CubeFactory : IStartable, IDisposable
    {
        private readonly IPoolService _poolService;
        private readonly IGridService _gridService;
        private readonly IEventMap _eventMap;
        private readonly IGoalService _goalService;

        [Inject]
        public CubeFactory(IPoolService poolService, IGridService gridService, IEventMap eventMap,
            IGoalService goalService)
        {
            _poolService = poolService;
            _gridService = gridService;
            _eventMap = eventMap;
            _goalService = goalService;
        }

        public async UniTask CubesClear()
        {
            TileCell[,] cells = _gridService.Cells;

            List<UniTask> tasks = new List<UniTask>();

            for (int r = 0; r < _gridService.Rows; r++)
            {
                for (int c = 0; c < _gridService.Cols; c++)
                {
                    IGridPlaceable cube = cells[r, c].OccupiedObject;
                    if (cube != null)
                    {
                        tasks.Add(cube.DespawnAsync());
                        cells[r, c].OccupiedObject = null;
                    }
                }
            }

            await UniTask.WhenAll(tasks);
        }

        public async UniTask SpawnRandomCube()
        {
            await UniTask.WaitUntil(() => _gridService.Cells != null);

            TileCell[,] cells = _gridService.Cells;

            Type[] randomTypes =
            {
                typeof(BlueCube),
                typeof(RedCube),
                typeof(GreenCube),
                typeof(PurpleCube),
                typeof(YellowCube),
            };
            
            for (int r = 0; r < _gridService.Rows; r++)
            {
                for (int c = 0; c < _gridService.Cols; c++)
                {
                    TileCell cell = cells[r, c];
                    if (cell.OccupiedObject != null)
                        continue;

                    IGridPlaceable objToPlace = null;

                    if (_goalService.GetActiveGoalTypes().Any() && Random.value < 0.2f)
                    {
                        var goalType = _goalService.GetActiveGoalTypes().OrderBy(x => Random.value).First();

                        var cubeData = _gridService.GridPlaceable.GridObjects
                            .FirstOrDefault(x => x.type == goalType);

                        if (cubeData.prefab != null)
                        {
                            Type cubeType = cubeData.prefab.GetComponent<IGridPlaceable>().GetType();
                            objToPlace = _poolService.Get(cubeType);
                        }
                    }

                    if (objToPlace == null)
                    {
                        Type randomCubeType = randomTypes[Random.Range(0, randomTypes.Length)];
                        objToPlace = _poolService.Get(randomCubeType);
                    }

                    PlaceCubeOnCell(objToPlace, cell, r + 2);
                }
            }

        }
        

        // public async UniTask SpawnRandomCube()
        // {
        //     await UniTask.WaitUntil(() => _gridService.Cells != null);
        //
        //     TileCell[,] cells = _gridService.Cells;
        //
        //     Type[] randomTypes =
        //     {
        //         typeof(BlueCube),
        //         typeof(RedCube),
        //         typeof(GreenCube),
        //         typeof(PurpleCube),
        //         typeof(YellowCube),
        //     };
        //
        //     for (int r = 0; r < _gridService.Rows; r++)
        //     {
        //         for (int c = 0; c < _gridService.Cols; c++)
        //         {
        //             TileCell cell = cells[r, c];
        //
        //             if (cell.OccupiedObject != null)
        //                 continue;
        //
        //             Type randomType = randomTypes[Random.Range(0, randomTypes.Length)];
        //
        //             IGridPlaceable cube = _poolService.Get(randomType);
        //
        //             PlaceCubeOnCell(cube, cell, r + 2);
        //         }
        //     }
        // }

        private void PlaceCubeOnCell(IGridPlaceable cube, TileCell cell, int orderInLayer)
        {
            GameObject go = (cube as MonoBehaviour).gameObject;

            go.transform.position = cell.WorldPos;
            cube.SetCell(cell);
            cell.OccupiedObject = cube;
        }

        private void OnSpawnCube(SpawnCube obj)
        {
            SpawnRandomCube().Forget();
        }

        public void Start()
        {
            _eventMap.Subscribe<SpawnCube>(OnSpawnCube);
        }


        public void Dispose()
        {
            _eventMap.UnSubscribe<SpawnCube>(OnSpawnCube);
        }
    }
}