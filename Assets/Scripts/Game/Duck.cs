using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game;
using Game.Game.Grid;
using ScriptableObject;
using UnityEngine;

public class Duck : MonoBehaviour, IGridPlaceable, IGoal
{
    public TileCell Cell
    {
        get => _cell;
    }

    private TileCell _cell;

    public UniTask DespawnAsync()
    {
        throw new System.NotImplementedException();
    }

    public GridPlaceableType GetGridPlaceableType()
    {
        return GridPlaceableType.Duck;
    }

    public void SetPosition(Vector2 position)
    {
        throw new System.NotImplementedException();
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