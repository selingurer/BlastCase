using ScriptableObject;
using TMPro;

namespace UI.View
{
    using UnityEngine;
    using UnityEngine.UI;

    public class GoalView : MonoBehaviour
    {
        [SerializeField] private Image _goalImage;
        [SerializeField] private TextMeshProUGUI _goalConterText;

        private GridPlaceableType _goalType;
        private Sprite _goalSprite;

        public void SetData(LevelGoalsConfig config)
        {
            _goalSprite = config.GoalSprite;
            _goalImage.sprite = _goalSprite;
            _goalConterText.text = config.GoalCount.ToString();
            _goalType = config.Type;
        }

        public Sprite GetGoalSprite()
        {
            return _goalSprite;
        }

        public GridPlaceableType GetGoalType()
        {
            return _goalType;
        }

        public void UpdateData(int remainingCount)
        {
            _goalConterText.text = remainingCount.ToString();
        }
    }
}