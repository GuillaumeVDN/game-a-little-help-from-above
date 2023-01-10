using System.Linq;
using UnityEngine;

public class PlayerPCPickUp : MonoBehaviour {

    [Header("Pick Up settings")]
    [SerializeField] private float PickUpRadius = 1f;
    [SerializeField] private LayerMask PickUpMasks;
    [SerializeField] private Transform PickUpPoint;
    //[SerializeField] private float HoldHeight = 0.5f;
    //[SerializeField] private float HoldDistance = 0.5f;

    private Transform _pickedUpObject;
    private Transform _originalParent;
    private Transform _originalPickUpPoint;
    private int _originalLayer;
    private int _layerIntangible;

    void Start() {
        _originalPickUpPoint = PickUpPoint;
        _layerIntangible = LayerMask.NameToLayer("Intangible");
    }

    void Update() {
        if (Input.GetButtonDown("PickUp")) {
            if (_pickedUpObject == null) {
                var colliders = Physics.OverlapSphere(gameObject.transform.position, PickUpRadius, PickUpMasks);
                var obj = colliders.FirstOrDefault(c => c.GetComponent<PCGrabbable>() != null);
                if (obj != null) {
                    PickupObject(obj.gameObject);
                }
            } else {
                ReleaseObject();
            }
        }
    }

    public void PickupObject(GameObject obj) {
        _pickedUpObject = obj.transform;
        _originalParent = _pickedUpObject.parent;
        _originalLayer = _pickedUpObject.gameObject.layer;

        _pickedUpObject.gameObject.layer = _layerIntangible;
        _pickedUpObject.SetParent(PickUpPoint);
        _pickedUpObject.position = PickUpPoint.position;
        _pickedUpObject.GetComponent<Rigidbody>().isKinematic = true;
    }

    public Transform ReleaseObject() {
        if (_pickedUpObject == null) {
            return null;
        }

        var obj = _pickedUpObject;
        _pickedUpObject = null;

        var rb = obj.GetComponent<Rigidbody>();
        obj.gameObject.layer = _originalLayer;
        obj.SetParent(_originalParent);
        rb.isKinematic = false;
        rb.velocity = new();

        PickUpPoint.position = _originalPickUpPoint.position;
        return obj;
    }

}
