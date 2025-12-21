using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Game.Grid;
using ScriptableObject;
using UnityEngine;

namespace Game
{
    public class ParticleCube : MonoBehaviour, IGridPlaceable
    {
        

        public async UniTask DespawnAsync()
        {
        }

        public GridPlaceableType GetGridPlaceableType()
        {
            return GridPlaceableType.Particle;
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

        public TileCell Cell { get; }

        public void SetCell(TileCell cell)
        {
            throw new System.NotImplementedException();
        }
    }
}