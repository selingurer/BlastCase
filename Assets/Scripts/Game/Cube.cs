namespace Game
{
    using ScriptableObject;
    using UnityEngine;

    public class Cube : GoalBase, IGridPlaceable, IAnimation
    {
        [SerializeField] private GameObject particlePrefab;
        [SerializeField] private GridPlaceableType gridPlaceableType;
        
        public override GoalType GoalType
        {
            get => goalType;
        }

        public GridPlaceableType GetType()
        {
            return gridPlaceableType;
        }

        public void AnimationPlay()
        {
            particlePrefab.SetActive(true);
        }

        public void ClickedAction()
        {
            AnimationPlay();
        }
    }
}