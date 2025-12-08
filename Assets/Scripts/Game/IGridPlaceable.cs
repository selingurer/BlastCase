using ScriptableObject;

namespace Game
{
    public interface IGridPlaceable 
    {
        GridPlaceableType GetType();
        public void ClickedAction();
    }
}