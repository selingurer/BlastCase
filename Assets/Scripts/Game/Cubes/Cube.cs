using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Game.Grid;
using Service;
using VContainer;

namespace Game
{
    using ScriptableObject;
    using UnityEngine;

    public class Cube : MonoBehaviour, IGridPlaceable, IGoal, IAnimation
    {
        [SerializeField] private GridPlaceableType gridPlaceableType;

        public TileCell Cell
        {
            get => _cell;
        }

        private TileCell _cell;

        [Inject] private IPoolService _poolService;


        public async UniTask DespawnAsync()
        {
            _poolService.Return(this);
        }

        public GridPlaceableType GetGridPlaceableType()
        {
            return gridPlaceableType;
        }

        public async UniTaskVoid AnimationPlay()
        {
            IGridPlaceable obj = _poolService.Get(typeof(ParticleCube));
            obj.SetPosition(transform.position);
            await UniTask.Delay(1000);
            _poolService.Return(obj);
        }

        public void SetPosition(Vector2 position)
        {
            transform.position = position;
        }

        public void ClickedAction()
        {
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
            GetComponent<SpriteRenderer>().sortingOrder = cell.OrderInLayer;
        }

        public void Explode()
        {
            _poolService.Return(this);
            AnimationPlay();
        }
    }
}