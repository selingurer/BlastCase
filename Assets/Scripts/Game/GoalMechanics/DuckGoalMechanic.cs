using System.Collections.Generic;
using Game.Game.Grid;
using ScriptableObject;

namespace Game.GoalMechanics
{
    public class DuckGoalMechanic : IGoalMechanic
    {
        private int targetRow = 0;
        private bool completed = false;

        public GridPlaceableType GoalType => GridPlaceableType.Duck;
        public List<TileCell> OnCubeCleared(List<TileCell> cubeCell, TileCell[,] grid, int goalCount)
        {
            throw new System.NotImplementedException();
        }

        public bool IsCompleted => completed;

        public void OnCubeCleared(TileCell cubeCell)
        {
            if (cubeCell.Row == targetRow)
            {
                completed = true;
            }
        }
    }
}