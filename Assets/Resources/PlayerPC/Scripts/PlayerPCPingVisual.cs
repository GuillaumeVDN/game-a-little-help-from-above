using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPCPingVisual : MonoBehaviour
{
    [SerializeField] private float RotationSpeed;
    [SerializeField] private float UpDownSpeed;
    [SerializeField] private float TimeToLive = 3;

    private float _currentTime = 0;

    void Update()
    {
        //Deal with time to live
        _currentTime += Time.deltaTime;
        if(_currentTime > TimeToLive) {
            Destroy(this.gameObject);
        }
    }
}
