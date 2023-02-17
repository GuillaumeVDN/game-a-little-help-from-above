using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;
using Valve.VR.InteractionSystem;

// deals with all PC interactions:
//  - pinging locations or objects
//  - pressing buttons
//  - picking up objects

public class PlayerPCInteraction : MonoBehaviour {
    
    [SerializeField] private GameObject PlayerPC;
    [SerializeField] private float InteractDistance = 0.2f;
    [SerializeField] private LayerMask InteractionMask;

    private GameObject _currentOutline;
    
    [Header("Ping")]
    [SerializeField] private GameObject PingPrefab;
    [SerializeField] private LayerMask PingRayLayerMask;
    [SerializeField] private LayerMask PingLayerMask;
    [SerializeField] private float ObjectPingHeight = 0.03f;
    [SerializeField] private int PingLayer = 31;

    private PlayerPCPing _currentPing;
    private Camera _camera;
    private readonly float _objectPingRayHeight = 10;
    
    [Header("Pick Up settings")]
    [SerializeField] private LayerMask PickUpMasks;
    [SerializeField] private Transform PickUpPoint;
    [SerializeField] private LayerMask CantDropBlueMask;
    [SerializeField] private LayerMask CantDropWhiteMask;

    private GameObject _pickedUpObject;
    private Transform _originalParent;
    private Transform _originalPickUpPoint;
    private int _originalLayer;
    private bool _originalIsIgnoreHovering;
    private int _layerIntangible;

    [Header("Button press")] 
    [SerializeField] private LayerMask ButtonMask;
    
    void Start() {
        // pick up stuff
        _originalPickUpPoint = PickUpPoint;
        _layerIntangible = LayerMask.NameToLayer("Intangible");
        
        // ping stuff
        _camera = GetComponent<Camera>();
    }

    
    void Update() {
        OutlineInteractables();
        if (Input.GetButtonDown("PickUp")) {
            RaycastHit hit = RaycastFromCamera(PickUpMasks);
            PickUp(hit);
        }
        if (Input.GetButtonDown("Ping")) {
            RaycastHit hit = RaycastFromCamera(PingRayLayerMask);
            Ping(hit);
        }
        if (Input.GetButtonDown("Interact")) {
            RaycastHit hit = RaycastFromCamera(ButtonMask);
            PressButton(hit);
        }
    }

    private RaycastHit RaycastFromCamera(LayerMask layerMask) {
        Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        // raycast
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask, QueryTriggerInteraction.Ignore)) {
            return hit;
        } else {
            return new();
        }
    }

    private void OutlineInteractables() {
        RaycastHit outlineHit = RaycastFromCamera(InteractionMask);
        if (outlineHit.collider) {
            bool lookingAtGrabbable = outlineHit.collider.GetComponent<PCGrabbable>();
            bool lookingAtPressable = outlineHit.collider.GetComponent<ButtonPC>();
            if (!_currentOutline && (lookingAtGrabbable || lookingAtPressable) && Vector3.Distance(outlineHit.transform.position, PlayerPC.transform.position) < InteractDistance) {
                outlineHit.collider.GetComponentInChildren<Outline>().enabled = true;
                _currentOutline = outlineHit.collider.gameObject;
            } else if (_currentOutline && (lookingAtGrabbable || lookingAtPressable) && Vector3.Distance(outlineHit.transform.position, PlayerPC.transform.position) > InteractDistance) {
                _currentOutline.GetComponentInChildren<Outline>().enabled = false;
                _currentOutline = null;
            } else if(_currentOutline && !lookingAtGrabbable && !lookingAtPressable) {
                _currentOutline.GetComponentInChildren<Outline>().enabled = false;
                _currentOutline = null;
            }
        } else if(_currentOutline) {
            _currentOutline.GetComponentInChildren<Outline>().enabled = false;
            _currentOutline = null;
        }
    }
    
    // ping methods
    private void Ping(RaycastHit pingLocation) {
        if (pingLocation.collider) {
            // remove existing ping and highlight if interactable
            Interactable interactable = pingLocation.collider.gameObject.GetComponent<Interactable>();
            if (_currentPing != null) {
                _currentPing.Delete();
            }

            // check if object is interactable
            
            Outline outline = pingLocation.collider.gameObject.GetComponent<Outline>();
            if (interactable) {
                // highlight object
                interactable.StartHighlight();

                // ping position
                GameObject obj = pingLocation.collider.gameObject;
                int originalLayer = obj.layer;
                obj.layer = PingLayer;
                Ray pingPosRay = new Ray(obj.transform.GetComponent<Renderer>().bounds.center + new Vector3(0, _objectPingRayHeight, 0), Vector3.down);
                if (Physics.Raycast(pingPosRay, out RaycastHit pingPosition, Mathf.Infinity, PingLayerMask)) {
                    _currentPing = Instantiate(PingPrefab, pingPosition.point + new Vector3(0, ObjectPingHeight, 0), Quaternion.identity).GetComponent<PlayerPCPing>();
                    _currentPing.Interactable = interactable;
                    _currentPing.transform.SetParent(obj.transform);
                }
                else
                {
                    Debug.Log("bon c'était pas que de la faute de Guillaume, voir dans script PlayerPCPing.cs");
                }
                obj.layer = originalLayer;

            } else if (outline) {
                // highlight object
                outline.enabled = true;

                // ping position
                GameObject obj = pingLocation.collider.gameObject;
                int originalLayer = obj.layer;
                obj.layer = PingLayer;
                Ray pingPosRay = new Ray(obj.transform.GetComponent<Renderer>().bounds.center + new Vector3(0, _objectPingRayHeight, 0), Vector3.down);
                if (Physics.Raycast(pingPosRay, out RaycastHit pingPosition, Mathf.Infinity, PingLayerMask)) {
                    _currentPing = Instantiate(PingPrefab, pingPosition.point + new Vector3(0, ObjectPingHeight, 0), Quaternion.identity).GetComponent<PlayerPCPing>();
                    _currentPing.Outline = outline;
                    _currentPing.transform.SetParent(obj.transform);
                }
                obj.layer = originalLayer;
            } else {
                // create ping at location
                _currentPing = Instantiate(PingPrefab, pingLocation.point, Quaternion.FromToRotation(Vector3.up, pingLocation.normal)).GetComponent<PlayerPCPing>();
            }
        }
    }

    // pick up methods
    private void PickUp(RaycastHit pickUpLocation) {
        if (_pickedUpObject == null && pickUpLocation.collider && pickUpLocation.collider.gameObject.GetComponent<PCGrabbable>() && Vector3.Distance(pickUpLocation.transform.position, PlayerPC.transform.position) < InteractDistance) {
            PickupObject(pickUpLocation.collider.gameObject);
        } else if(_pickedUpObject) {
            //check surroundings of object to see if in forbidden white zone if object color is white or blue
            if (_originalLayer == LayerMask.NameToLayer("White")) {
                if (checkIfCanDrop(CantDropWhiteMask, _originalLayer)) {
                    ReleaseObject();
                } else {
                    return;
                }
            } else if (_originalLayer == LayerMask.NameToLayer("Blue")) {
                if(checkIfCanDrop(CantDropBlueMask, _originalLayer)) {
                    ReleaseObject();
                } else {
                    return;
                }
            } else {
                ReleaseObject();
            }
        }
    }
    
    private void PickupObject(GameObject obj) {
        var transform = obj.transform;
        _pickedUpObject = obj;
        
        // position and velocity
        transform.position = PickUpPoint.position;
        if (obj.GetComponent<Rigidbody>() is { } rb) {
            rb.isKinematic = true;
            rb.velocity = new();
        }
        
        // parent
        _originalParent = transform.parent;
        transform.SetParent(PickUpPoint);
        
        // layer
        _originalLayer = obj.layer;
        obj.layer = _layerIntangible;
        
        // ignore hovering to prevent VR from grabbing it
        _originalIsIgnoreHovering = obj.GetComponent<IgnoreHovering>();
        if (!_originalIsIgnoreHovering) {
            obj.AddComponent<IgnoreHovering>();
        }
    }

    public Transform ReleaseObject() {
        if (_pickedUpObject == null) {
            return null;
        }

        var obj = _pickedUpObject;
        var transform = obj.transform;
        _pickedUpObject = null;

        // layer
        obj.gameObject.layer = _originalLayer;
        
        // parent
        transform.SetParent(_originalParent);
        
        // position and velocity
        PickUpPoint.position = _originalPickUpPoint.position;
        if (obj.GetComponent<Rigidbody>() is { } rb) {
            rb.isKinematic = false;
            rb.velocity = new();
        }
        
        // remove ignore hovering
        if (!_originalIsIgnoreHovering) {
            Destroy(obj.GetComponent<IgnoreHovering>());
        }
        
        return transform;
    }

    private bool checkIfCanDrop(LayerMask cantDropMask, int layer) {
        // Check if object in zone or other object
        if (_originalLayer == layer) {
            Collider[] surroundingColliders =
                Physics.OverlapBox(_pickedUpObject.GetComponent<Renderer>().bounds.center,
                    _pickedUpObject.GetComponent<Renderer>().bounds.extents / 2, _pickedUpObject.transform.rotation,
                    cantDropMask);
            foreach(Collider c in surroundingColliders) {
                if (cantDropMask == (cantDropMask | 1 << c.gameObject.layer)) {
                    return false;
                }
            }
        }
        
        // Check if wall/object between player and object (stop player from dropping object behind wall)
        Ray ray = new Ray(PlayerPC.GetComponentInChildren<Renderer>().bounds.center,  _pickedUpObject.GetComponent<Renderer>().bounds.center - PlayerPC.GetComponentInChildren<Renderer>().bounds.center);
        
        // raycast
        if (Physics.Raycast(ray, out RaycastHit hit, Vector3.Distance(_pickedUpObject.GetComponent<Renderer>().bounds.center, PlayerPC.GetComponentInChildren<Renderer>().bounds.center), cantDropMask, QueryTriggerInteraction.Ignore)) {
            return false;
        }
        
        return true;
    }
    
    // press button methods
    private void PressButton(RaycastHit buttonLocation) {
        if (buttonLocation.collider && buttonLocation.collider.gameObject.GetComponent<ButtonPC>() && Vector3.Distance(buttonLocation.transform.position, PlayerPC.transform.position) < InteractDistance) {
            buttonLocation.collider.gameObject.GetComponent<ButtonPC>().PressButton();
        }
    }
}
