using Event;
using Event.Game;
using Game;
using Game.Game.Grid;
using UI;

namespace Service
{
    using System.Collections.Generic;
    using System.Linq;
    using Game.GoalMechanics;
    using ScriptableObject;
    using UnityEngine;

    public class GoalService : IGoalService
    {
        private Dictionary<GridPlaceableType, IGoalMechanic> goals = new();
        private IEventMap _eventMap;
        private PoolService _poolService;
        private ILevelService _levelService;

        public GoalService(IEventMap eventMap, PoolService poolService, ILevelService levelService)
        {
            _eventMap = eventMap;
            _poolService = poolService;
            _levelService = levelService;
            GoalMap();
        }

        public void CheckGoal(GridPlaceableType type, List<Cube> cubes, TileCell[,] grid)
        {
            LevelGoalsConfig levelGoalsConfig = _levelService.GetCurrentLevel().LevelGoals
                .Find(x => x.Type == type);

            if (levelGoalsConfig == null && _levelService.GetCurrentLevel().LevelGoals
                .Any(x => x.Type == GridPlaceableType.Balloon))
            {
                levelGoalsConfig = _levelService.GetCurrentLevel().LevelGoals
                    .Find(x => x.Type == GridPlaceableType.Balloon);
                type = GridPlaceableType.Balloon;
            }

            if (levelGoalsConfig == null) return;

            List<TileCell> cells = new List<TileCell>();

            int successedGoalCount = 0;
            foreach (var cube in cubes)
            {
                cells.Add(cube.Cell);
            }

            if (goals.TryGetValue(type, out var goal))
            {
                cells = goal.OnCubeCleared(cells, grid, levelGoalsConfig.GoalCount);
                if (cells.Count > 0 && type == GridPlaceableType.Balloon)
                    _eventMap.Publish<BalloonExplode>(new BalloonExplode()
                    {
                        TileCell = cells,
                    });
            }

            levelGoalsConfig.GoalCount = Mathf.Max(0, levelGoalsConfig.GoalCount - cells.Count);

            List<Vector2> uiPositions = cells.Select(c => c.WorldPos).ToList();

            _eventMap.Publish(new GoalDataChanged
            {
                GoalCount = levelGoalsConfig.GoalCount,
                Type = type,
                UIpositions = uiPositions
            });

            if (_levelService.GetCurrentLevel().LevelGoals.All(g => g.GoalCount == 0))
            {
                _eventMap.Publish(new SuccessLevelCompleted());
                _poolService.GetPanel<LevelCompletedPanel>();
            }
        }

        public bool HasGoalType(GridPlaceableType type)
        {
            return goals.Any(g => g.Key == type);
        }

        public List<GridPlaceableType> GetActiveGoalTypes()
        {
            return _levelService
                .GetCurrentLevel()
                .LevelGoals
                .Select(x => x.Type)
                .ToList();
        }

        private void GoalMap()
        {
            goals.Add(GridPlaceableType.Balloon, new BalloonGoalMechanic());
            goals.Add(GridPlaceableType.BlueCube, new CubeGoalMechanic());
            goals.Add(GridPlaceableType.RedCube, new CubeGoalMechanic());
            goals.Add(GridPlaceableType.GreenCube, new CubeGoalMechanic());
            goals.Add(GridPlaceableType.YellowCube, new CubeGoalMechanic());
            goals.Add(GridPlaceableType.PurpleCube, new CubeGoalMechanic());
            goals.Add(GridPlaceableType.Duck, new DuckGoalMechanic());
        }
    }

    public interface IGoalService
    {
        public bool HasGoalType(GridPlaceableType type);
        public List<GridPlaceableType> GetActiveGoalTypes();
        public void CheckGoal(GridPlaceableType type, List<Cube> cubes, TileCell[,] grid);
    }
}