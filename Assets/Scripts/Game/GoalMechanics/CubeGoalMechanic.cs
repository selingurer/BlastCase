using System.Collections.Generic;
using Game.Game.Grid;
using ScriptableObject;

namespace Game.GoalMechanics
{
    public class CubeGoalMechanic : IGoalMechanic
    {
 

        public List<TileCell> OnCubeCleared(List<TileCell> cubeCell, TileCell[,] grid, int goalCount)
        {
           return cubeCell;
        }

        public bool IsCompleted { get; }
        public GridPlaceableType GoalType { get; }
    }
}