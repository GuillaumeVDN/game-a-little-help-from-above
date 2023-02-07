using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;

public class PlayerPCBeacon : MonoBehaviour
{
    [SerializeField] private float DistanceThreshold = 10f;
    
    private Transform _playerVR;
    private Renderer _renderer;
    
    void Start() {
        _playerVR = GameObject.Find("PlayerVR")?.transform.Find("SteamVRObjects").Find("VRCamera");
        _renderer = GetComponent<Renderer>();
    }
    
    void Update() {
        if (_playerVR) {
            if (Vector3.Distance(_playerVR.position, transform.position) > DistanceThreshold) {
                _renderer.enabled = true;
            } else {
                _renderer.enabled = false;
            }
        } else {
            _playerVR = GameObject.Find("PlayerVR")?.transform.Find("VRCamera");
        }
    }
}
