using UnityEngine;

public class StopMovementWhenPlayer : MonoBehaviour {

    [SerializeField] private bool IgnoreSelfCollisions;
    [SerializeField] private Material LockedMaterial;
    [SerializeField] private int LockedLayer;
    [SerializeField] private Material OriginalMaterial;

    private ObjectRotator _rotator;
    private ObjectTranslator _translator;

    private int _originalLayer;

    void Start() {
        _rotator = gameObject.GetComponent<ObjectRotator>();
        _translator = gameObject.GetComponent<ObjectTranslator>();
        _originalLayer = gameObject.layer;
    }

    void OnTriggerEnter(Collider other) {
        if (!IgnoreSelfCollisions) {
            if (other.gameObject.name == "PlayerPC") {
                DeactivateMovement();
            }
        }
    }

    void OnTriggerExit(Collider other) {
        if(!IgnoreSelfCollisions) {
            if (other.gameObject.name == "PlayerPC") {
                ActivateMovement();
            }
        }
    }

    public void DeactivateMovement() {
        ApplyRec(gameObject, LockedMaterial, LockedLayer);
        if (_rotator) {
            _rotator.enabled = false;
        }
        if (_translator) {
            _translator.enabled = false;
        }
    }

    public void ActivateMovement() {
        ApplyRec(gameObject, OriginalMaterial, _originalLayer);
        if (_rotator) {
            _rotator.enabled = true;
        }
        if (_translator) {
            _translator.enabled = true;
        }
    }

    private void ApplyRec(GameObject obj, Material material, int layer) {
        
        var renderer = obj.GetComponent<Renderer>();
        if (renderer) {
            renderer.material = material;
        }
        obj.layer = layer;
        

        foreach (Transform child in obj.transform) {
            ApplyRec(child.gameObject, material, layer);
        }
    }

}
