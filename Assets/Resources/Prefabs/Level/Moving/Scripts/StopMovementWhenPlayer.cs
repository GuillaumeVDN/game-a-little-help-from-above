using UnityEngine;

public class StopMovementWhenPlayer : MonoBehaviour {

    private ObjectRotator Rotator;
    private ObjectTranslator Translator;

    void Start() {
        Rotator = gameObject.GetComponent<ObjectRotator>();
        Translator = gameObject.GetComponent<ObjectTranslator>();
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            if (Rotator) {
                Rotator.enabled = false;
            }
            if (Translator) {
                Translator.enabled = false;
            }
        }
    }

    void OnTriggerExit(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            if (Rotator) {
                Rotator.enabled = true;
            }
            if (Translator) {
                Translator.enabled = true;
            }
        }
    }

}
