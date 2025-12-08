using ScriptableObject;
using UnityEngine;

namespace Game
{
    public class Rocket : MonoBehaviour, IGridPlaceable
    {
        public GridPlaceableType GetType()
        {
            return GridPlaceableType.Rocket;
        }

        public void ClickedAction()
        {
            throw new System.NotImplementedException();
        }
    }
}