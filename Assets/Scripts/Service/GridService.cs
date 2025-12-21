using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Event;
using Event.Game;
using Game;
using Game.Game.Grid;
using ScriptableObject;
using Service;
using UnityEngine;
using UnityEngine.Tilemaps;
using VContainer;
using VContainer.Unity;

namespace Controller
{
    public class GridService : IGridService, IStartable, IDisposable
    {
        const float GRID_SPACING_X = 0.99f;
        const float GRID_SPACING_Y = 0.8f;
        const float LEFT_PADDING = 0;
        const float RIGHT_PADDING = 0;
        const float TOP_PADDING = 1.5f;
        const float BOTTOM_PADDING = 3f;

        private readonly IInputService _ınputService;
        private readonly ILevelService _levelService;
        private readonly IEventMap _eventMap;
        private readonly IGoalService _goalService;
        private GridConfig _gridConfig;
        private GameObject _gridObject;
        private GridPlaceable _gridPlaceable;
        private float _finalWidth;
        private float _finalHeight;
        private float _cellW;
        private float _cellH;

        private GridPlaceableType _clickedType;

        public Transform GridTransform
        {
            get => _gridObject.transform;
            set => _gridObject.transform.parent = value;
        }

        public GridPlaceable GridPlaceable
        {
            get => _gridPlaceable;
        }

        public TileCell[,] Cells { get; set; }

        public Vector3 OriginStartPos { get; set; }
        public int Rows { get; set; }
        public int Cols { get; set; }

        public float FinalScale { get; private set; }

        [Inject]
        public GridService(GridConfig gridConfig, GameObject gridObject, IInputService ınputService,
            ILevelService levelService, IEventMap eventMap, IGoalService goalService, GridPlaceable gridPlaceable)
        {
            _gridConfig = gridConfig;
            _gridObject = gridObject;
            _ınputService = ınputService;
            _levelService = levelService;
            _eventMap = eventMap;
            _goalService = goalService;
            _gridPlaceable = gridPlaceable;
            _ınputService.OnDragEnd += InputServiceOnOnDragEnd;
            _eventMap.Subscribe<BalloonExplode>(OnBalloonExplode);
        }

        private void OnBalloonExplode(BalloonExplode balloonExplode)
        {
            foreach (var cubeCell in balloonExplode.TileCell)
            {
                if (cubeCell.OccupiedObject is IGridPlaceable cube)
                {
                    cube.DespawnAsync();
                    Cells[cubeCell.Row, cubeCell.Col].OccupiedObject = null;
                }
            }
        }

        private void InputServiceOnOnDragEnd(Vector3 worldPos)
        {
            float localX = worldPos.x - OriginStartPos.x;
            float localY = worldPos.y - OriginStartPos.y;

            int col = Mathf.FloorToInt(localX / _cellW);
            int row = Mathf.FloorToInt(localY / _cellH);

            if (row < 0 || row >= Cells.GetLength(0)) return;
            if (col < 0 || col >= Cells.GetLength(1)) return;

            MatchCheck(Cells[row, col]);
        }


        void IStartable.Start()
        {
            Init().Forget();
        }

        async UniTask Init()
        {
            CalculatorGridSize();
            await UniTask.WaitForEndOfFrame();
            await UniTask.WaitForEndOfFrame();
            CreateGrid();
        }

        private void CalculatorGridSize()
        {
            Camera cam = Camera.main;
            RectTransform rect = _gridObject.GetComponent<RectTransform>();
            SpriteRenderer renderer = _gridObject.GetComponent<SpriteRenderer>();
            if (!_gridConfig.GridSizeAuto)
            {
                Vector2 value = new Vector2(_gridConfig.GridWith, _gridConfig.GridHeight);
                rect.sizeDelta = value;
                renderer.size = value;
                return;
            }

            float worldHeight = cam.orthographicSize * 2f;
            float worldWidth = worldHeight * Screen.width / Screen.height;

            _finalWidth = worldWidth - (LEFT_PADDING + RIGHT_PADDING);

            _finalHeight = worldHeight - (TOP_PADDING + BOTTOM_PADDING);
            Vector2 finalSize = new Vector2(_finalWidth, _finalHeight);
            renderer.size = finalSize;
            rect.sizeDelta = finalSize;
        }

        private void CreateGrid()
        {
            _cellW = _gridConfig.CubeRenderer.bounds.size.x * GRID_SPACING_X;
            _cellH = _gridConfig.CubeRenderer.bounds.size.y * GRID_SPACING_Y;

            var bgBounds = _gridObject.GetComponent<SpriteRenderer>().bounds;

            float areaW = bgBounds.size.x;
            float areaH = bgBounds.size.y;

            Cols = Mathf.FloorToInt(areaW / _cellW);
            Rows = Mathf.FloorToInt(areaH / _cellH);

            float scaleW = areaW / (Cols * _cellW);
            float scaleH = areaH / (Rows * _cellH);
            FinalScale = Mathf.Min(scaleW, scaleH);

            Cells = new TileCell[Rows, Cols];

            float startX = bgBounds.min.x + _cellW * FinalScale / 2f;
            float startY = bgBounds.min.y + _cellH * FinalScale / 2f;

            OriginStartPos = new Vector3(startX, startY);

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    float x = startX + c * _cellW * FinalScale;
                    float y = startY + r * _cellH * FinalScale;

                    Cells[r, c] = new TileCell(r, c, new Vector3(x, y));
                }
            }
        }

        private void MatchCheck(TileCell clickedCell)
        {
            List<Cube> connected = FindConnectedSameType(clickedCell);

            if (connected.Count >= 2)
            {
                foreach (var cube in connected)
                {
                    cube.Explode();
                    Cells[cube.Cell.Row, cube.Cell.Col].OccupiedObject = null;
                }

                _levelService.MovesUpdate();
                _goalService.CheckGoal(_clickedType, connected, Cells);
                CollapseColumns().Forget();
            }
        }

        private async UniTask CollapseColumns()
        {
            List<UniTask> tasks = new List<UniTask>();

            for (int c = 0; c < Cols; c++)
            {
                for (int r = 0; r < Rows; r++)
                {
                    if (Cells[r, c].OccupiedObject == null)
                    {
                        for (int k = r + 1; k < Rows; k++)
                        {
                            var obj = Cells[k, c].OccupiedObject;

                            if (obj != null)
                            {
                                Cells[r, c].OccupiedObject = obj;
                                Cells[k, c].OccupiedObject = null;

                                obj.SetCell(Cells[r, c]);

                                tasks.Add(obj.AnimateFallTo(Cells[r, c].WorldPos));

                                break;
                            }
                        }
                    }
                }
            }

            if (tasks.Count > 0)
                await UniTask.WhenAll(tasks);

            _eventMap.Publish(new SpawnCube());
        }


        private static readonly (int r, int c)[] dirs =
        {
            (-1, 0), // up
            (1, 0), // down
            (0, -1), // left
            (0, 1), // right
        };

        public List<Cube> FindConnectedSameType(TileCell start)
        {
            var result = new List<Cube>();
            var visited = new HashSet<TileCell>();

            _clickedType = start.OccupiedObject.GetGridPlaceableType();

            DFS(start);
            return result;

            void DFS(TileCell cell)
            {
                if (cell == null || visited.Contains(cell))
                    return;

                if (cell.OccupiedObject == null)
                    return;

                if (cell.OccupiedObject.GetGridPlaceableType() != _clickedType)
                    return;


                visited.Add(cell);

                if (cell.OccupiedObject is Cube cube)
                {
                    result.Add(cube);
                }


                foreach (var d in dirs)
                {
                    int nr = cell.Row + d.r;
                    int nc = cell.Col + d.c;

                    if (IsValid(nr, nc, cell.OccupiedObject.GetGridPlaceableType()))
                        DFS(Cells[nr, nc]);
                }
            }
        }

        private bool IsValid(int r, int c, GridPlaceableType type)
        {
            if (r < 0 || r >= Rows || c < 0 || c >= Cols)
                return false;

            var cell = Cells[r, c];

            if (cell.OccupiedObject == null)
                return false;

            return cell.OccupiedObject.GetGridPlaceableType() == type;
        }

        public void Dispose()
        {
            _ınputService.OnDragEnd -= InputServiceOnOnDragEnd;
            _eventMap.UnSubscribe<BalloonExplode>(OnBalloonExplode);
        }
    }

    public interface IGridService
    {
        public GridPlaceable GridPlaceable { get; }
        public TileCell[,] Cells { get; set; }
        public Vector3 OriginStartPos { get; set; }
        public int Rows { get; set; }
        public int Cols { get; set; }
        public Transform GridTransform { get; set; }
    }
}