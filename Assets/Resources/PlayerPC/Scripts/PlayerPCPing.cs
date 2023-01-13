using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class PlayerPCPing : MonoBehaviour
{
    [SerializeField] private GameObject PingPrefab;
    [SerializeField] private LayerMask PingRayLayerMask;
    [SerializeField] private LayerMask PingLayerMask;
    [SerializeField] private float ObjectPingHeight = 0f;
    [SerializeField] private int PingLayer = 31;

    private GameObject _currentPing;
    private Camera _camera;
    private float _objectPingRayHeight = 10;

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
            if(Physics.Raycast(pingRay, out pingLocation, Mathf.Infinity, PingRayLayerMask)) {
                if(_currentPing == null) {
                    //check if object is interactable
                    Interactable interactable = pingLocation.collider.gameObject.GetComponent<Interactable>();
                    Outline outline = pingLocation.collider.gameObject.GetComponent<Outline>();
                    if (interactable) {
                        //highlight object
                        interactable.StartHighlight();

                        //ping position
                        GameObject obj = pingLocation.collider.gameObject;
                        int originalLayer = obj.layer;
                        obj.layer = PingLayer;
                        Ray pingPosRay = new Ray(obj.transform.position + new Vector3(0, _objectPingRayHeight, 0), Vector3.down);
                        RaycastHit pingPosition;
                        if (Physics.Raycast(pingPosRay, out pingPosition, Mathf.Infinity, PingLayerMask)) {
                            _currentPing = Instantiate(PingPrefab, pingPosition.point + new Vector3(0, ObjectPingHeight, 0), Quaternion.identity);
                            _currentPing.GetComponent<PlayerPCPingVisual>().Interactable = interactable;
                        } else {

                        }
                        obj.layer = originalLayer;


                    } else if(outline) {
                        //highlight object
                        outline.enabled = true;

                        //ping position
                        GameObject obj = pingLocation.collider.gameObject;
                        int originalLayer = obj.layer;
                        obj.layer = PingLayer;
                        Ray pingPosRay = new Ray(obj.transform.position + new Vector3(0, _objectPingRayHeight, 0), Vector3.down);
                        RaycastHit pingPosition;
                        if (Physics.Raycast(pingPosRay, out pingPosition, Mathf.Infinity, PingLayerMask)) {
                            _currentPing = Instantiate(PingPrefab, pingPosition.point + new Vector3(0, ObjectPingHeight, 0), Quaternion.identity);
                            _currentPing.GetComponent<PlayerPCPingVisual>().Outline = outline;
                        } else {

                        }
                        obj.layer = originalLayer;
                    } else {
                        //create ping at location
                        _currentPing = Instantiate(PingPrefab, pingLocation.point, Quaternion.FromToRotation(Vector3.up, pingLocation.normal));
                    }
                }
            }
        }
    }
}
