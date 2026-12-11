using PrimeTween;
using Sirenix.OdinInspector;
using UnityEngine;

public class Item_ScoreCalculation : MonoBehaviour
{
    [SerializeField] private UI_BagSlot _currentBagSlot;
    [SerializeField] private PolygonCollider2D _polygonCollider;
    [SerializeField] private SpriteRenderer _sprite;
    [SerializeField] private ItemInstance _itemInstance;
    [SerializeField] private ParticleSystem _countItemParticle;
    [SerializeField] private SimpleAnimation _highlightAnimation;
    public Transform InfoSpawnPoint;

    public ItemInstance ItemInstance => _itemInstance;

    [Button]
    public void UpdatePolygonCollider()
    {
        _polygonCollider.CreateFromSprite(_sprite.sprite);
    }

    public void SetSlot(UI_BagSlot bagSlot)
    {
        _currentBagSlot = bagSlot;
        transform.SetParent(_currentBagSlot.BagItemParent);
    }

    public void Setup(ItemInstance itemInstance)
    {
        gameObject.SetActive(true);
        _itemInstance = itemInstance;
        //if (_itemInstance.TagData) _itemInstance.TagData.SetupTag(_sprite.material);
        //_sprite.sprite = _itemInstance.Data.Icon;
        //_polygonCollider.CreateFromSprite(_sprite.sprite);
    }

    public void CountItem()
    {
        _countItemParticle.Play();
        Sequence sequence = Sequence.Create();
        sequence.Chain(Tween.Scale(_sprite.transform, 1.4f, .1f));
        sequence.Chain(Tween.Scale(_sprite.transform, 1, .05f));
        _highlightAnimation.StartAnim();
    }

    public void Highlight()
    {
        Sequence sequence = Sequence.Create();
        sequence.Chain(Tween.Scale(_sprite.transform, 1.4f, .1f));
        sequence.Chain(Tween.Scale(_sprite.transform, 1, .05f));
    }

    //private void OnMouseEnter()
    //{
    //    TooltipManager.Instance.ShowTooltip(ItemInstance, transform.position, Vector3.up * 50);
    //}

    //private void OnMouseExit()
    //{
    //    TooltipManager.Instance.HideTooltip();
    //}
}
