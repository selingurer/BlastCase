using System.Collections.Generic;
using DG.Tweening;
using ScriptableObject;
using TMPro;
using UI.View;
using UnityEngine;

namespace UI
{
    public class GamePanel : BasePanel
    {
        //TODO : Pooling yapılacak goalviewlere DESTROY kaldırılacak

        [SerializeField] private TextMeshProUGUI _moves;
        [SerializeField] private Transform _goalCenter;
        [SerializeField] private GoalView _goalView;
        [SerializeField] private UIGoalAnimationObject _animationGoalObject;
        private List<GoalView> _goals = new();

        public void Init(LevelConfig config)
        {
            UpdateLevel(config);
        }

        public void LevelChanged(LevelConfig config)
        {
            ClearGoals();
            UpdateLevel(config);
        }


        public void MovesUpdated(int remainingMovesCount)
        {
            _moves.text = remainingMovesCount.ToString();
        }

        public void GoalUpdate(GridPlaceableType type, int remainingCount, List<Vector2> uIpositions, Transform parent)
        {
            GoalView goalView = _goals.Find(x => x.GetGoalType() == type);

            foreach (var position in uIpositions)
            {
                UIGoalAnimationObject animObject = Instantiate(_animationGoalObject, parent);
                RectTransform rect = animObject.GetComponent<RectTransform>();

                animObject.SetGoalSprite(goalView.GetGoalSprite());

                rect.anchoredPosition = position;

                rect.SetParent(goalView.transform, worldPositionStays: true);

                Sequence seq = DOTween.Sequence();
                seq.Append(rect.DOAnchorPos(Vector2.zero, 1f))
                    .Join(rect.DOScale(0.7f, 1f))
                    .OnComplete(() => Destroy(animObject.gameObject));
            }

            goalView.UpdateData(remainingCount);
        }


        private void UpdateLevel(LevelConfig config)
        {
            _moves.text = config.MovesCount.ToString();
            foreach (var goalData in config.LevelGoals)
            {
                GoalView goalView = Instantiate(_goalView, _goalCenter);
                goalView.SetData(goalData);
                _goals.Add(goalView);
            }
        }

        private void ClearGoals()
        {
            foreach (var goalView in _goals)
            {
                Destroy(goalView.gameObject);
            }

            _goals.Clear();
        }
    }
}