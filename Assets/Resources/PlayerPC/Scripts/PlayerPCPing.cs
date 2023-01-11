using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPCPing : MonoBehaviour
{
    [SerializeField] private GameObject PingPrefab;
    [SerializeField] private LayerMask PingLayerMask;

    private GameObject _currentPing;
    private Camera _camera;

    void Start()
    {
        _camera = GetComponent<Camera>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Ping")) {
            //ray from middle of screen
            Ray pingRay = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit pingLocation;

            //raycast
            if(Physics.Raycast(pingRay, out pingLocation, Mathf.Infinity, PingLayerMask)) {

                if(_currentPing == null) {
                    //create ping at location
                    _currentPing = Instantiate(PingPrefab, pingLocation.point, Quaternion.FromToRotation(Vector3.up, pingLocation.normal));
                }
            }
        }
    }
}
