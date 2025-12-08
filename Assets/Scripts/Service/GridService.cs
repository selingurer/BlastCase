using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Game.Game.Grid;
using ScriptableObject;
using Service;
using UnityEngine;
using UnityEngine.Tilemaps;
using VContainer;
using VContainer.Unity;

namespace Controller
{
    public class GridService : IGridService, IStartable , IDisposable
    {
        const float BORDER_CUBE = 0.05f;
        const float GRID_SPACING_X = 0.99f;
        const float GRID_SPACING_Y = 0.8f;
        const float LEFTPADDING = 0;
        const float RIGHTPADDING = 0;
        const float TOPPADDING = 1.5f;
        const float BOTTOMPADDING = 3f;

        private GridConfig gridConfig;
        private ILeanTouchService leanTouchService;
        private GameObject gridObject;
        private float finalWidth;
        private float finalHeight;
        private float cellW;
        private float cellH;
        public Transform GridTransform
        {
            get => gridObject.transform;
            set => gridObject.transform.parent = value;
        }

        public TileCell[,] Cells { get; set; }
        
        public Vector3 OriginStartPos { get; set; }
        public int Rows { get; set; }
        public int Cols { get; set; }

        public float FinalScale { get; private set; }

        [Inject]
        public GridService(GridConfig gridConfig, GameObject gridObject, ILeanTouchService leanTouchService)
        {
            this.gridConfig = gridConfig;
            this.gridObject = gridObject;
            this.leanTouchService = leanTouchService;
            this.leanTouchService.OnDragEnd += LeanTouchServiceOnOnDragEnd;
        }

        private void LeanTouchServiceOnOnDragEnd(Vector3 worldPos)
        {
            float localX = worldPos.x - OriginStartPos.x;
            float localY = worldPos.y - OriginStartPos.y;
            
            int col = Mathf.FloorToInt(localX / cellW);
            int row = Mathf.FloorToInt(localY / cellH);
            
            if (row < 0 || row >= Cells.GetLength(0)) return;
            if (col < 0 || col >= Cells.GetLength(1)) return;

             Cells[row, col].OccupiedObject.ClickedAction();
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
            RectTransform rect = gridObject.GetComponent<RectTransform>();
            SpriteRenderer renderer = gridObject.GetComponent<SpriteRenderer>();
            if (!gridConfig.GridSizeAuto)
            {
                Vector2 value = new Vector2(gridConfig.GridWith, gridConfig.GridHeight);
                rect.sizeDelta = value;
                renderer.size = value;
                return;
            }

            float worldHeight = cam.orthographicSize * 2f;
            float worldWidth = worldHeight * Screen.width / Screen.height;

            finalWidth = worldWidth - (LEFTPADDING + RIGHTPADDING);

            finalHeight = worldHeight - (TOPPADDING + BOTTOMPADDING);
            Vector2 finalSize = new Vector2(finalWidth, finalHeight);
            renderer.size = finalSize;
            rect.sizeDelta = finalSize;
        }
        
        private void CreateGrid()
        {
             cellW = gridConfig.CubeRenderer.bounds.size.x * GRID_SPACING_X;
             cellH = gridConfig.CubeRenderer.bounds.size.y * GRID_SPACING_Y;

            var bgBounds = gridObject.GetComponent<SpriteRenderer>().bounds;

            float areaW = bgBounds.size.x;
            float areaH = bgBounds.size.y;

            Cols = Mathf.FloorToInt(areaW / cellW);
            Rows = Mathf.FloorToInt(areaH / cellH);

            float scaleW = areaW / (Cols * cellW);
            float scaleH = areaH / (Rows * cellH);
            FinalScale = Mathf.Min(scaleW, scaleH);

            Cells = new TileCell[Rows, Cols];

            float totalW = Cols * cellW * FinalScale;
            float totalH = Rows * cellH * FinalScale;

            float startX = bgBounds.min.x + cellW * FinalScale / 2f;
            float startY = bgBounds.min.y + cellH * FinalScale / 2f;

            OriginStartPos = new Vector3(startX, startY);
            
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    float x = startX + c * cellW * FinalScale;
                    float y = startY + r * cellH * FinalScale;

                    Cells[r, c] = new TileCell(r, c, new Vector3(x, y));
                }
            }
        }


        public void Dispose()
        {
            leanTouchService.OnDragEnd -= LeanTouchServiceOnOnDragEnd;
        }
    }

    public interface IGridService
    {
        public TileCell[,] Cells { get; set; }
        public Vector3 OriginStartPos { get; set; }
        public int Rows { get; set; }
        public int Cols { get; set; }
        public Transform GridTransform { get; set; }
    }
}