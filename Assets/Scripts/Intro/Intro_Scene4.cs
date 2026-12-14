using PrimeTween;
using UnityEngine;

public class Intro_Scene4 : MonoBehaviour
{
    [SerializeField] private Transform _mug;
    [SerializeField] private Transform _highlight;
    [SerializeField] private Transform _shadow;

    [Header("Traveling 1")]
    [SerializeField] private float _travellingDuration;
    [SerializeField] private float _destinationX;
    [SerializeField] private float _destinationY;
    [SerializeField] private float _finalRotation;

    [Header("Traveling 2")]
    [SerializeField] private float _destination2X;
    [SerializeField] private float _destination2Y;
    [SerializeField] private float _travelling2Duration;
    [SerializeField] private float _finalRotation2;
    [SerializeField] private Ease _positionEase;

    public void StartScene()
    {
        gameObject.SetActive(true);
        Sequence sequence = Sequence.Create();
        sequence.Chain(Tween.Position(_mug, new Vector3(_destinationX, _destinationY, 0), _travellingDuration, _positionEase));
        sequence.Group(Tween.EulerAngles(_mug, Vector3.zero, new Vector3(0, 0, _finalRotation), _travellingDuration, Ease.Linear));
        sequence.ChainDelay(.1f);
        sequence.ChainCallback(() => _highlight.gameObject.SetActive(true));
        sequence.ChainCallback(() => _shadow.gameObject.SetActive(true));
        sequence.ChainDelay(.1f);
        sequence.ChainCallback(() => _highlight.gameObject.SetActive(false));
        sequence.ChainCallback(() => _shadow.gameObject.SetActive(false));
        sequence.Chain(Tween.Position(_mug, new Vector3( _destination2X, _destination2Y, 0), _travelling2Duration, _positionEase));
        sequence.Group(Tween.EulerAngles(_mug, Vector3.zero, new Vector3(0, 0, _finalRotation2), _travelling2Duration, Ease.Linear));
    }
}
