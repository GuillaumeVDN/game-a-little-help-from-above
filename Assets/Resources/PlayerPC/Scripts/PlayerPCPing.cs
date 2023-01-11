using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class PlayerPCPing : MonoBehaviour
{
    [SerializeField] private GameObject PingPrefab;
    [SerializeField] private LayerMask PingLayerMask;
    [SerializeField] private float ObjectPingHeight = 0f;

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
                    //check if object is interactable
                    Interactable interactable = pingLocation.collider.gameObject.GetComponent<Interactable>();
                    if (interactable) {
                        //highlight object
                        interactable.StartHighlight();

                        //ping position
                        GameObject obj = pingLocation.collider.gameObject;
                        Ray pingPosRay = new Ray(obj.transform.position, Vector3.up);
                        RaycastHit pingPosition;
                        if (Physics.Raycast(pingPosRay, out pingPosition, Mathf.Infinity, PingLayerMask)) {
                            _currentPing = Instantiate(PingPrefab, pingPosition.point + new Vector3(0, ObjectPingHeight, 0), Quaternion.identity);
                            _currentPing.GetComponent<PlayerPCPingVisual>().Interactable = interactable;
                        } else {

                        }
                        
                    } else {
                        //create ping at location
                        _currentPing = Instantiate(PingPrefab, pingLocation.point, Quaternion.FromToRotation(Vector3.up, pingLocation.normal));
                    }
                }
            }
        }
    }
}
