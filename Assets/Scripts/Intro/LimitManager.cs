using System.Collections.Generic;
using UnityEngine;

public class LimitManager : MonoBehaviour
{

    [SerializeField] private Vector2 _limits;
    [SerializeField] private Vector2 _spawnLimits;
    [SerializeField] private List<Transform> _transformList = new();

    public void Update()
    {
        for (int i = 0; i < _transformList.Count; i++)
        {
            if (_transformList[i].position.x > _limits.x / 2)
            {
                _transformList[i].position = new Vector3(-_spawnLimits.x / 2, _transformList[i].position.y, _transformList[i].position.z);
            }

            if (_transformList[i].position.x < -_limits.x / 2)
            {
                _transformList[i].position = new Vector3(_spawnLimits.x / 2, _transformList[i].position.y, _transformList[i].position.z);
            }

            if (_transformList[i].position.y > _limits.y / 2)
            {
                _transformList[i].position = new Vector3(_transformList[i].position.x, - _spawnLimits.y / 2, _transformList[i].position.z);
            }

            if (_transformList[i].position.y < -_limits.y / 2)
            {
                _transformList[i].position = new Vector3(_transformList[i].position.x, _spawnLimits.y / 2, _transformList[i].position.z);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, new Vector3(_limits.x, _limits.y, 1));
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, new Vector3(_spawnLimits.x, _spawnLimits.y, 1));
    }
}
