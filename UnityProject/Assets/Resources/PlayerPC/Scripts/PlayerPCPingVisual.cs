using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class PlayerPCPingVisual : MonoBehaviour
{
    [SerializeField] private float RotationSpeed;
    [SerializeField] private float UpDownSpeed;
    [SerializeField] private float TimeToLive = 3;
    public Interactable Interactable;
    public Outline Outline;

    private float _currentTime = 0;

    void Update()
    {
        //Deal with time to live
        _currentTime += Time.deltaTime;
        if(_currentTime > TimeToLive) {
            if (Interactable) {
                Interactable.StopHighlight();
            }
            if (Outline) {
                Outline.enabled = false;
            }
            Destroy(this.gameObject);
        }
    }
}
