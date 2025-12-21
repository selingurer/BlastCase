using System.Collections.Generic;
using Game.Game.Grid;
using ScriptableObject;

namespace Game.GoalMechanics
{
    public interface IGoalMechanic
    {
       
        List<TileCell> OnCubeCleared(List<TileCell> cubeCell, TileCell[,] grid, int goalCount);

       
        bool IsCompleted { get; }

       
        GridPlaceableType GoalType { get; }
    }
}