using PrimeTween;
using UnityEngine;

public class Intro_Scene3 : MonoBehaviour
{
    [SerializeField] private Transform _mug;
    [SerializeField] private float _travellingDuration;
    [SerializeField] private float _destinationX;
    [SerializeField] private float _destinationY;
    [SerializeField] private float _finalRotation;
    [SerializeField] private float _finalSize;
    [SerializeField] private Ease _positionEase;

    public void StartScene()
    {
        gameObject.SetActive(true);
        Sequence sequence = Sequence.Create();
        Tween.PositionX(_mug, _destinationX, _travellingDuration, _positionEase);
        Tween.PositionY(_mug, _destinationY, _travellingDuration, _positionEase);
        Tween.EulerAngles(_mug, Vector3.zero, new Vector3(0, 0, _finalRotation), _travellingDuration, Ease.Linear);
        Tween.Scale(_mug, _finalSize, _travellingDuration, _positionEase);
        sequence.ChainDelay(_travellingDuration - 1f);
        sequence.ChainCallback(() =>
        {
            IntroManager.Instance.Scene4.StartScene();
            gameObject.SetActive(false);
        });
    }
}
