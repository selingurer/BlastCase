using UnityEngine;
using UnityEngine.UI;

namespace UI.View
{
    public class UIGoalAnimationObject : MonoBehaviour
    {
        [SerializeField] private Image _goalImage;

        public Sprite SetGoalSprite(Sprite sprite) => _goalImage.sprite = sprite;
    }
}