using System.Collections.Generic;
using Controller;
using Game;
using Game.Game.Grid;
using Game.GoalMechanics;
using ScriptableObject;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BalloonGoalMechanic : IGoalMechanic
{
    private TileCell balloonCell;
    private bool completed = false;
    public GridPlaceableType GoalType => GridPlaceableType.Balloon;
    private TileCell[,] _cell;

    public List<TileCell> OnCubeCleared(List<TileCell> clearedCells, TileCell[,] grid, int goalCount)
    {
        _cell = grid;
        List<TileCell> goalCells = new List<TileCell>();
        int rows = _cell.GetLength(0);
        int cols = _cell.GetLength(1);
        int matched = 0;

        foreach (var cleared in clearedCells)
        {
          
            int r = cleared.Row;
            int c = cleared.Col;

          
            var neighbors = new List<TileCell>();

            if (r > 0) neighbors.Add(_cell[r - 1, c]);     // üst
            if (r < rows - 1) neighbors.Add(_cell[r + 1, c]); // alt
            if (c > 0) neighbors.Add(_cell[r, c - 1]);     // sol
            if (c < cols - 1) neighbors.Add(_cell[r, c + 1]); // sağ
            
            foreach (var n in neighbors)
            {
                if (n.OccupiedObject != null && n.OccupiedObject.GetGridPlaceableType() == GoalType)
                {
                    goalCells.Add(n); 
                }
            }
        }

       return goalCells;
    }

    

    public bool IsCompleted => completed;
    
}