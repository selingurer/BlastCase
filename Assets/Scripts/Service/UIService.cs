using System;
using System.Collections.Generic;
using Event;
using Event.Game;
using UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Service
{
    public class UIService : IStartable, IUIService, IDisposable
    {
        private Canvas _canvas;
        private GamePanel _gamePanel;
        private IEventMap _eventMap;

        [Inject]
        public UIService(GamePanel gamePanel, IEventMap eventMap, Canvas canvas)
        {
            _gamePanel = gamePanel;
            _eventMap = eventMap;
            _canvas = canvas;
            Registration();
        }

        private void Registration()
        {
            _eventMap.Subscribe<GoalDataChanged>(OnGoalUpdated);
            _eventMap.Subscribe<MovesChanged>(OnUpdatedOnMovesCount);
            _eventMap.Subscribe<GameStart>(OnGameStart);
            _eventMap.Subscribe<NextLevel>(OnNextLevel);
        }

        private void Unregistration()
        {
            _eventMap.UnSubscribe<GoalDataChanged>(OnGoalUpdated);
            _eventMap.UnSubscribe<MovesChanged>(OnUpdatedOnMovesCount);
            _eventMap.UnSubscribe<GameStart>(OnGameStart);
            _eventMap.UnSubscribe<NextLevel>(OnNextLevel);
        }

        public void Start()
        {
        }

        public void Dispose()
        {
            Unregistration();
        }

        private void OnNextLevel(NextLevel nextLevel)
        {
            _gamePanel.LevelChanged(nextLevel.LevelConfig);
        }

        private void OnGameStart(GameStart obj)
        {
            _gamePanel.Init(obj.currentLevel);
        }

        private void OnUpdatedOnMovesCount(MovesChanged movesChanged)
        {
            _gamePanel.MovesUpdated(movesChanged.MovesCount);
        }

        private void OnGoalUpdated(GoalDataChanged goalDataChanged)
        {
            List<Vector2> uıPositions = new List<Vector2>();

            foreach (var position in goalDataChanged.UIpositions)
            {
                var uIPos = UIUtils.WorldToUIPosition(position, _canvas);
                uıPositions.Add(uIPos);
            }

            _gamePanel.GoalUpdate(goalDataChanged.Type, goalDataChanged.GoalCount, uıPositions, _canvas.transform);
        }
    }

    public interface IUIService
    {
    }
}