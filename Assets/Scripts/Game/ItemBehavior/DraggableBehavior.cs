using PrimeTween;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DraggableBehavior : ItemBehavior
{
    private bool _isDragging = false;
    private Vector3 _dragOffset;

    [SerializeField] private SpriteRenderer _cross;
    [SerializeField] private SpriteRenderer _sellIcon;

    [SerializeField] private AudioClip _pickUpSound;
    [SerializeField] private AudioClip _trashItemSound;
    [SerializeField] private AudioClip _addToTicketSound;

    public List<ItemPoint> ItemPointList = new();
    public List<ItemSlot> ItemSlotList = new();

    public List<ItemSlot> FormerItemSlotList = new();

    public override void Setup(ItemData itemData)
    {
        _spriteRenderer.sprite = itemData.Icon;
        base.Setup(itemData);
    }

    private void Update()
    {
        if (!CanClickItem() || PauseManager.Instance.IsPaused)
        {
            if (_isDragging)
            {
                _isDragging = false;
                _collider.enabled = true;
                DropItem();
                if (GameManager.Instance.SelectedItem == this) GameManager.Instance.SelectedItem = null;
            }
            return;
        }

        if (_isDragging)
        {
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mouseWorldPosition + _dragOffset;

            //if (GridManager.Instance.CheckPlacementPossible(this))
            //{
            //    SetSellIcon(true);
            //    SetDestroyIcon(false);
            //}
            //else if (!GameManager.Instance.CrateOverCheck.IsOver())
            //{
            //    SetSellIcon(false);
            //    SetDestroyIcon(true);
            //}
            //else
            //{
            //    SetSellIcon(false);
            //    SetDestroyIcon(false);
            //}

            if (Input.GetMouseButtonDown(1))
            {
                float rotation = Mathf.RoundToInt(transform.localEulerAngles.z / 90) * 90 - 90;
                Tween.LocalEulerAngles(transform, transform.localEulerAngles, new Vector3(0, 0, rotation), .3f);
            }
        }
    }

    private void LateUpdate()
    {
        if (_isDragging)
        {
            _shadowSpriteRenderer.transform.localPosition = Vector3.Lerp(_shadowSpriteRenderer.transform.localPosition,
                Quaternion.Inverse(_spriteRenderer.transform.rotation) * _flyingOffset, Time.deltaTime * 30);
            //_shadowSpriteRenderer.transform.localPosition = Quaternion.Inverse(_spriteRenderer.transform.rotation) * _flyingOffset;
        }
        else
        {
            _shadowSpriteRenderer.transform.localPosition = Vector3.Lerp(_shadowSpriteRenderer.transform.localPosition,
                Quaternion.Inverse(_spriteRenderer.transform.rotation) * _offset, Time.deltaTime * 30);
        }
    }

    protected override void OnMouseEnter()
    {
        base.OnMouseEnter();
        if (Intro_ScavengeManager.Instance != null) return;
        if (!CanClickItem()) return;
        if (GameManager.Instance.SelectedItem != null) return;
    }

    protected override void OnMouseExit()
    {
        base.OnMouseExit();
        if (Intro_ScavengeManager.Instance != null) return;
        if (!CanClickItem()) return;
        if (GameManager.Instance.SelectedItem != null) return;
    }

    private void OnMouseDown()
    {
        if (PauseManager.Instance.IsPaused) return;
        if (!CanClickItem()) return;

        StartDrag();
    }

    private void OnMouseUp()
    {
        if (PauseManager.Instance.IsPaused) return;
        if (!CanClickItem()) return;

        EndDrag();
    }

    public void StartDrag()
    {
        _isDragging = true;
        _startDragPosition = transform.position;
        _dragOffset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (GameManager.Instance) GameManager.Instance.SelectedItem = this;
        _collider.enabled = false;
        Tween.Scale(_spriteRenderer.transform, 1.3f, .4f, Ease.OutBack, useUnscaledTime:true);
        float rotation = Mathf.RoundToInt(transform.localEulerAngles.z / 90) * 90;
        Tween.LocalEulerAngles(transform, transform.localEulerAngles, new Vector3(0, 0, rotation), .4f);
        gameObject.layer = LayerMask.NameToLayer("FrontItem");
        _spriteRenderer.sortingLayerName = "Front";
        _shadowSpriteRenderer.sortingLayerName = "Front";
        SetSortingOrder(100);
        _spriteRenderer.maskInteraction = SpriteMaskInteraction.None;
        _shadowSpriteRenderer.maskInteraction = SpriteMaskInteraction.None;
        AudioManager.Instance.PlaySFXSound(_pickUpSound);
        if (GameManager.Instance)
        {
            GameManager.Instance.ScavengingState.RemoveItemFromSelectedList(this);
            if (GameManager.Instance.ItemManager.ItemList.Contains(this)) GameManager.Instance.ItemManager.ItemList.Remove(this);
        }

        if (Item.TagData) Item.TagData.StartDrag(this, _spriteRenderer);

        if (GameManager.Instance) GameManager.Instance.UpdateCrateItemCount();
    }

    public void EndDrag()
    {
        _isDragging = false;
        _collider.enabled = true;
        if (Item.TagData) Item.TagData.EndDrag(this, _spriteRenderer);

        if (Intro_ScavengeManager.Instance != null)
        {
            DropItem();
            return;
        }

        if (GameManager.Instance.SelectedItem == this) GameManager.Instance.SelectedItem = null;

        if (GameManager.Instance.DepotOverCheck.IsOver())
        {
            if (GridManager.Instance.TryGridPlacement(this))
            {
                GameManager.Instance.ScavengingState.TryAddItemToSelectedList(this);
                DropItem();
                transform.parent = GameManager.Instance.DepotOverCheck.transform;
                GameManager.Instance.ItemManager.ItemList.Remove(this);
                AudioManager.Instance.PlaySFXSound(_addToTicketSound);
            }
            else
            {
                GoBackToPreviousPosition();
            }
        }
        else if (!GameManager.Instance.CrateOverCheck.IsOver())
        {
            DestroyItem();
            AudioManager.Instance.PlaySFXSound(_trashItemSound);
        }
        else
        {
            DropItem();
            ClearOccupiedSlots();
            if (!GameManager.Instance.ItemManager.ItemList.Contains(this)) GameManager.Instance.ItemManager.ItemList.Add(this);
            transform.parent = GameManager.Instance.CrateOverCheck.transform;
        }

        GameManager.Instance.UpdateCrateItemCount();
    }

    public void DropItem()
    {
        gameObject.layer = LayerMask.NameToLayer("Default");
        _spriteRenderer.sortingLayerName = "Default";
        _shadowSpriteRenderer.sortingLayerName = "Default";
        if (Intro_ScavengeManager.Instance)
        {
            SetSortingOrder(Intro_ScavengeManager.Instance.TopLayer + 2);
            Intro_ScavengeManager.Instance.TopLayer += 2;
        }
        else
        {
            SetSortingOrder(GameManager.Instance.ItemManager.TopLayer + 2);
            GameManager.Instance.ItemManager.TopLayer += 2;
        }
        AudioManager.Instance.PlaySFXSound(_pickUpSound);

        Tween.Scale(_spriteRenderer.transform, 1f, .3f, Ease.InBack, useUnscaledTime: true).OnComplete(() =>
        {
            _spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
            _shadowSpriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleOutsideMask;
        });
    }

    public void GoBackToPreviousPosition()
    {
        if (ItemSlotList.Count > 0)
        {
            Vector3 offset = ItemSlotList[0].transform.position - ItemPointList[0].transform.position;
            Tween.Position(transform, transform.position + offset, .5f).OnComplete(() =>
            {
                DropItem();
            });

            for(int i = 0; i < ItemSlotList.Count; i++)
            {
                ItemSlotList[i].SetOccupyingItem(this);
            }
        }
        else
        {
            Tween.Position(transform, _startDragPosition, .5f).OnComplete(() =>
            {
                DropItem();
            });
            if (!GameManager.Instance.ItemManager.ItemList.Contains(this)) GameManager.Instance.ItemManager.ItemList.Add(this);
        }

        SetSellIcon(false);
        SetDestroyIcon(false);
    }

    public void ClearOccupiedSlots()
    {
        for (int i = 0; i < ItemSlotList.Count; i++)
        {
            ItemSlotList[i].SetOccupyingItem(null);
        }
        ItemSlotList.Clear();
    }

    public override void DestroyItem()
    {
        BD_TrashEffect bonus = BonusDirector.GetBonusInstanceByType<BD_TrashEffect>();
        if (bonus && bonus.CheckBonus())
        {
            SaveManager.Instance.AddPP(1, transform.position);
        }

        base.DestroyItem();

        GameManager.Instance.ScavengingState.TrashItem(Item);
    }

    public void SetDestroyIcon(bool value)
    {
        _cross.enabled = value;

        if (value)
        {
            _spriteRenderer.color = Color.grey;
        }
        else
        {
            _spriteRenderer.color = Color.white;
        }
    }

    public void SetSellIcon(bool value)
    {
        _sellIcon.enabled = value;

        if (value)
        {
            _spriteRenderer.color = Color.green;
        }
        else
        {
            _spriteRenderer.color = Color.white;
        }
    }

    [Button]
    public void UpdateItemPointList()
    {
        ItemPointList = GetComponentsInChildren<ItemPoint>().ToList();
    }
}
