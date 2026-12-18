using PrimeTween;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    #region Singleton
    public static GridManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }
    #endregion

    public List<ItemSlot> ItemSlotList = new();
    [SerializeField] private ItemSlot _itemSlotPrefab;
    [SerializeField] private Vector2 _size;
    const float CHECK_DISTANCE = .71f;
    const float SQUARE_SIZE = 0.90f;

    public bool TryGridPlacement(DraggableBehavior item)
    {
        Vector2 offset = Vector2.zero;
        List<ItemSlot> itemSlotList = new();
        for (int i = 0; i < item.ItemPointList.Count; i++)
        {
            ItemSlot itemSlot = ItemSlotList.Find(x => Vector2.Distance(x.transform.position, item.ItemPointList[i].transform.position) < CHECK_DISTANCE);
            
            bool slotFree = itemSlot != null;
            if (itemSlot != null)
            {
                slotFree = itemSlot.OccupyingItem == item || itemSlot.OccupyingItem == null;
            }

            if (itemSlot == null || !slotFree)
            {
                return false;
            }
            else
            {
                itemSlotList.Add(itemSlot);
                offset = itemSlot.transform.position - item.ItemPointList[i].transform.position;
            }
        }

        Tween.Position(item.transform, item.transform.position + new Vector3(offset.x, offset.y, 0), .3f);
        for (int i = 0; i < item.ItemSlotList.Count; i++)
        {
            item.ItemSlotList[i].SetOccupyingItem(null);
        }
        item.ItemSlotList = new(itemSlotList);
        for (int i = 0; i < item.ItemSlotList.Count; i++)
        {
            itemSlotList[i].SetOccupyingItem(item);
        }

        return true;
    }

    public bool CheckPlacementPossible(DraggableBehavior item)
    {
        for (int i = 0; i < ItemSlotList.Count; i++)
        {
            if (ItemSlotList[i].OccupyingItem == null || ItemSlotList[i].OccupyingItem == item) ItemSlotList[i].SetBlankColor();
        }

        List<ItemSlot> itemSlotList = new();
        for (int i = 0; i < item.ItemPointList.Count; i++)
        {
            ItemSlot itemSlot = ItemSlotList.Find(x => Vector2.Distance(x.transform.position, item.ItemPointList[i].transform.position) < CHECK_DISTANCE);

            bool slotFree = itemSlot != null;
            if (itemSlot != null)
            {
                slotFree = itemSlot.OccupyingItem == item || itemSlot.OccupyingItem == null;
            }

            if (itemSlot == null || !slotFree)
            {
                return false;
            }
            else
            {
                itemSlotList.Add(itemSlot);
            }
        }

        for (int i = 0; i < itemSlotList.Count; i++)
        {
            itemSlotList[i].SetCanBeOccupied();
        }

        return true;
    }

    public void ResetGrid()
    {
        for (int i = 0; i < ItemSlotList.Count; i++)
        {
            ItemSlotList[i].SetOccupyingItem(null);
        }
    }

    public bool IsGridFull()
    {
        if (ItemSlotList.Find(x => x.OccupyingItem == null) != null) return false;
        else return true;
    }

    [Button]
    public void UpdateGrid()
    {
        for (int i = 0; i < ItemSlotList.Count; i++)
        {
            DestroyImmediate(ItemSlotList[i].gameObject);
        }
        ItemSlotList.Clear();

        for (int i = 0; i < _size.x; i++)
        {
            for (int j = 0; j < _size.y; j++)
            {
                ItemSlot itemSlot = PrefabUtility.InstantiatePrefab(_itemSlotPrefab, transform) as ItemSlot;
                itemSlot.transform.localPosition = new Vector2(i * SQUARE_SIZE, j  * SQUARE_SIZE) - 
                    new Vector2(_size.x * SQUARE_SIZE / 2 - (SQUARE_SIZE / 2), _size.y * SQUARE_SIZE / 2 - (SQUARE_SIZE / 2));
                ItemSlotList.Add(itemSlot);
            }
        }
    }
}
