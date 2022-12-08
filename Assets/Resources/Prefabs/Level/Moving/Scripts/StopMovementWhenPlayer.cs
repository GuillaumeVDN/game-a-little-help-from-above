using UnityEngine;

public class StopMovementWhenPlayer : MonoBehaviour {

    [SerializeField] private bool IgnoreSelfCollisions;

    private ObjectRotator Rotator;
    private ObjectTranslator Translator;

    void Start() {
        Rotator = gameObject.GetComponent<ObjectRotator>();
        Translator = gameObject.GetComponent<ObjectTranslator>();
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
        Debug.Log("Movement deactivated");
        if (Rotator) {
            Rotator.enabled = false;
        }
        if (Translator) {
            Translator.enabled = false;
        }
    }

    public void ActivateMovement() {
        Debug.Log("Movement reactivated");
        if (Rotator) {
            Rotator.enabled = true;
        }
        if (Translator) {
            Translator.enabled = true;
        }
    }
}
