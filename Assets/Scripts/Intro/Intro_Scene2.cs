using PrimeTween;
using UnityEngine;

public class Intro_Scene2 : MonoBehaviour
{
    [SerializeField] private Transform _mug;
    [SerializeField] private float _travellingDuration;
    [SerializeField] private float _destinationX;
    [SerializeField] private float _finalRotation;

    public void StartScene()
    {
        gameObject.SetActive(true);
        Sequence sequence = Sequence.Create();
        Tween.PositionX(_mug, _destinationX, _travellingDuration, Ease.Linear);
        Tween.EulerAngles(_mug, Vector3.zero, new Vector3(0, 0, _finalRotation), _travellingDuration, Ease.Linear);
        //Tween.Rotation(_mug, new Vector3(0, 0, _finalRotation), _travellingDuration, Ease.Linear);
        sequence.ChainDelay(_travellingDuration + 1f);
        sequence.ChainCallback(() =>
        {
            IntroManager.Instance.Scene3.StartScene();
            gameObject.SetActive(false);
        });
    }
}
