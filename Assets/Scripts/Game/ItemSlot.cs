using UnityEngine;

public class ItemSlot : MonoBehaviour
{
    public ItemBehavior OccupyingItem;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private Color _occupiedColor;
    [SerializeField] private Color _canBeOccupiedColor;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, Vector3.one * 0.84f);
    }

    public void SetOccupyingItem(ItemBehavior item)
    {
        OccupyingItem = item;
        if (item) SetOccupiedColor();
        else SetBlankColor();
    }

    public void SetCanBeOccupied()
    {
        _spriteRenderer.color = _canBeOccupiedColor;
    }

    private void SetOccupiedColor()
    {
        _spriteRenderer.color = _occupiedColor;
    }

    public void SetBlankColor()
    {
        _spriteRenderer.color = Color.white;
    }
}
