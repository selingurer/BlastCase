using Cysharp.Threading.Tasks;
using Game.Game.Grid;
using ScriptableObject;
using UnityEngine;

namespace Game
{
    public interface IGridPlaceable
    {
        public UniTask DespawnAsync();
        public GridPlaceableType GetGridPlaceableType();
        public void SetPosition(Vector2 position);
        public void ClickedAction();

        public UniTask AnimateFallTo(Vector2 position);
        TileCell Cell { get; }
        void SetCell(TileCell cell);
    } 
}