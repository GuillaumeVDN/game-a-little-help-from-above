using UnityEngine;
using Valve.VR.InteractionSystem;

public class PlayerPCPing : MonoBehaviour {

    [SerializeField] private GameObject PingPrefab;
    [SerializeField] private LayerMask PingRayLayerMask;
    [SerializeField] private LayerMask PingLayerMask;
    [SerializeField] private float ObjectPingHeight = 0.03f;
    [SerializeField] private int PingLayer = 31;

    private PlayerPCPingVisual _currentPing;
    private Camera _camera;
    private readonly float _objectPingRayHeight = 10;

    void Start() {
        _camera = GetComponent<Camera>();
    }

    void Update() {
        if (Input.GetButtonDown("Ping")) {
            // ray from middle of screen
            Ray pingRay = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

            // raycast, must create ping
            if (Physics.Raycast(pingRay, out RaycastHit pingLocation, Mathf.Infinity, PingRayLayerMask, QueryTriggerInteraction.Ignore)) {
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
                        _currentPing = Instantiate(PingPrefab, pingPosition.point + new Vector3(0, ObjectPingHeight, 0), Quaternion.identity).GetComponent<PlayerPCPingVisual>();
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
                        _currentPing = Instantiate(PingPrefab, pingPosition.point + new Vector3(0, ObjectPingHeight, 0), Quaternion.identity).GetComponent<PlayerPCPingVisual>();
                        _currentPing.Outline = outline;
                        _currentPing.transform.SetParent(obj.transform);
                    }
                    obj.layer = originalLayer;
                } else {
                    // create ping at location
                    _currentPing = Instantiate(PingPrefab, pingLocation.point, Quaternion.FromToRotation(Vector3.up, pingLocation.normal)).GetComponent<PlayerPCPingVisual>();
                }
            }
        }
    }
}
