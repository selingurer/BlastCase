namespace Game
{
    using ScriptableObject;

    public class Balloon : GoalBase, IGridPlaceable
    {
        public override GoalType GoalType { get => goalType; }
        public GridPlaceableType GetType()
        {
            return GridPlaceableType.Balloon;
        }

        public void ClickedAction()
        {
            throw new System.NotImplementedException();
        }
    }
}