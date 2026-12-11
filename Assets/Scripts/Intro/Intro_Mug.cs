using PrimeTween;
using System.Linq;
using UnityEngine;

public class Intro_Mug : MonoBehaviour
{
    private bool _isDragging = false;
    private Vector3 _dragOffset;
    [SerializeField] protected Vector3 _offset;
    [SerializeField] protected Vector3 _startDragPosition;

    private void Update()
    {
        if (_isDragging)
        {
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mouseWorldPosition + _dragOffset;
        }
    }

    private void OnMouseEnter()
    {
        Debug.Log("ON MOUSE ENTER");
    }


    private void OnMouseDown()
    {
        Debug.Log("ON MOUSE DOWN");
        _isDragging = true;
        _startDragPosition = transform.position;
        _dragOffset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Tween.Scale(transform, 1.3f, .4f, Ease.OutBack, useUnscaledTime: true);
        //AudioManager.Instance.PlaySFXSound(_pickUpSound);
    }

    private void OnMouseUp()
    {
        _isDragging = false;
        DropItem();
    }

    public void DropItem()
    {
        //AudioManager.Instance.PlaySFXSound(_pickUpSound);

        Tween.Scale(transform, 1f, .3f, Ease.InBack, useUnscaledTime: true);
    }
}
