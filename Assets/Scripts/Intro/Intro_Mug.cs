using PrimeTween;
using System.Linq;
using UnityEngine;

public class Intro_Mug : MonoBehaviour
{
    private bool _isDragging = false;
    private Vector3 _dragOffset;
    [SerializeField] protected Vector3 _offset;
    [SerializeField] protected Vector3 _startDragPosition;
    [SerializeField] protected Rigidbody2D _rigidbody;
    [SerializeField] protected TargetJoint2D _targetjoint;
    [SerializeField] protected Transform _anchorPoint;

    private void Update()
    {
        if (_isDragging)
        {
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = mouseWorldPosition + _dragOffset;
            _targetjoint.target = mouseWorldPosition;
        }
        else
        {
            transform.position = _targetjoint.transform.position;
            transform.rotation = _targetjoint.transform.rotation;
        }
    }

    private void OnMouseDown()
    {
        _rigidbody.freezeRotation = false;
        _rigidbody.constraints = RigidbodyConstraints2D.None;
        _isDragging = true;
        _startDragPosition = transform.position;
        _dragOffset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Tween.Scale(transform, 1.3f, .4f, Ease.OutBack, useUnscaledTime: true);
        _targetjoint.anchor = _anchorPoint.localPosition;
        //AudioManager.Instance.PlaySFXSound(_pickUpSound);
    }

    private void OnMouseUp()
    {
        _isDragging = false;
        DropItem();
        _targetjoint.target = Vector2.zero;
    }

    public void DropItem()
    {
        //AudioManager.Instance.PlaySFXSound(_pickUpSound);
        Tween.Scale(transform, 1f, .3f, Ease.InBack, useUnscaledTime: true);
    }
}
