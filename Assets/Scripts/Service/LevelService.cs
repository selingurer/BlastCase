using System;
using System.Collections.Generic;
using System.Linq;
using Event;
using Event.Game;
using Game;
using ScriptableObject;
using UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Service
{
    public class LevelService : ILevelService, IStartable, IDisposable
    {
        private UserService _userService;
        private LevelDatabase _levelDatabase;
        private LevelConfig _currentLevel;
        private readonly IPoolService _poolService;
        private int currentLevelIndex;
        private IEventMap _eventMap;

        [Inject]
        public LevelService(LevelDatabase levelDatabase, UserService userService, IPoolService poolService,
            IEventMap eventMap)
        {
            _userService = userService;
            currentLevelIndex = userService.GetUserLevel();
            _levelDatabase = levelDatabase.Copy();
            _poolService = poolService;
            _eventMap = eventMap;
            SetCurrentLevel(UpdateCurrentLevel());
            _eventMap.Publish(new GameStart()
            {
                currentLevel = _currentLevel
            });
        }

        private void OnLevelCompleted(LevelCompletedClicked obj)
        {
            NextLevel();
        }

        public LevelConfig GetCurrentLevel()
        {
            return _currentLevel;
        }

        public void MovesUpdate()
        {
            _currentLevel.MovesCount--;

            _eventMap.Publish(new MovesChanged()
            {
                MovesCount = _currentLevel.MovesCount
            });
        }

        // public void CheckGoal(GridPlaceableType type, int cubeCount, List<Cube> cubes)
        // {
        //     var levelGoalsConfig = _currentLevel.LevelGoals.Find(x => x.Type == type);
        //
        //     if (levelGoalsConfig == null)
        //         return;
        //
        //     levelGoalsConfig.GoalCount = Mathf.Max(0, levelGoalsConfig.GoalCount - cubeCount);
        //     
        //     List<Vector3> uIpositions = new List<Vector3>();
        //     
        //     foreach (var cube in cubes)
        //     {
        //         uIpositions.Add(cube.transform.position);
        //     }
        //
        //     _eventMap.Publish(new GoalDataChanged()
        //     {
        //         GoalCount = levelGoalsConfig.GoalCount,
        //         Type = type,
        //         UIpositions = uIpositions
        //     });
        //
        //     int completedGoalsCount = 0;
        //
        //     if (levelGoalsConfig.GoalCount == 0)
        //     {
        //         foreach (var goal in _currentLevel.LevelGoals)
        //         {
        //             completedGoalsCount = _currentLevel.LevelGoals.Count(g => g.GoalCount == 0);
        //         }
        //
        //         if (_currentLevel.LevelGoals.Count == completedGoalsCount)
        //         {
        //             // _eventMap.Publish(new SuccessLevelCompleted()); TODO
        //             _poolService.GetPanel<LevelCompletedPanel>();
        //         }
        //     }
        // }

        public LevelConfig UpdateCurrentLevel()
        {
            LevelConfig config = _levelDatabase.Levels
                .FirstOrDefault(x => x.LevelID == currentLevelIndex);
            return config;
        }

        public void SetCurrentLevel(LevelConfig config)
        {
            _currentLevel = config;
        }

        public void NextLevel()
        {
            currentLevelIndex++;
            _userService.SetUserLevel(currentLevelIndex);
            SetCurrentLevel(UpdateCurrentLevel());
            _eventMap.Publish(new NextLevel()
            {
                LevelConfig = _levelDatabase.Levels[currentLevelIndex - 1],
            });
        }

        public void Start()
        {
            _eventMap.Subscribe<LevelCompletedClicked>(OnLevelCompleted);
        }

        public void Dispose()
        {
            _eventMap.UnSubscribe<LevelCompletedClicked>(OnLevelCompleted);
        }
    }
}