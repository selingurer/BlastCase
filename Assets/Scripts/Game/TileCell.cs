namespace Game
{
    using UnityEngine;

    namespace Game.Grid
    {
        [System.Serializable]
        public class TileCell
        {
            public int Row;         
            public int Col;         
            public Vector2 WorldPos; 
            public IGridPlaceable OccupiedObject;
            public int OrderInLayer;

            public TileCell(int row, int col, Vector2 worldPos)
            {
                Row = row;
                Col = col;
                WorldPos = worldPos;
                OccupiedObject = null;
                OrderInLayer = row + 2;
            }

            public bool Clear()
            {
                return OccupiedObject == null;
            }
        }
    }

}