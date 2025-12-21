using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Game.Grid;
using Service;
using UnityEngine;
using VContainer;

namespace Game
{
    using ScriptableObject;

    public class Balloon : MonoBehaviour, IGoal, IGridPlaceable
    {
        [Inject] private IPoolService  _poolService;
        public TileCell Cell { get => _cell; }
        
        private TileCell _cell;
        public async UniTask DespawnAsync()
        {
            _poolService.Return(this);
        }

        public GridPlaceableType GetGridPlaceableType()
        {
            return GridPlaceableType.Balloon;
        }

        public void SetPosition(Vector2 position)
        {
            transform.position = position;
        }

        public void ClickedAction()
        {
            throw new System.NotImplementedException();
        }

        public async UniTask AnimateFallTo(Vector2 position)
        {
            Sequence sequence = DOTween.Sequence();
            sequence.Append(transform.DOMove(position, 0.25f).SetEase(Ease.OutQuad));

            await sequence.AsyncWaitForCompletion(); 
        }
        public void SetCell(TileCell cell)
        {
            _cell = cell;
        }
    }
}