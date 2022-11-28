using UnityEngine;

public class StopMovementWhenPlayer : MonoBehaviour {

    private ObjectRotator Rotator;
    private ObjectTranslator Translator;

    void Start() {
        Rotator = gameObject.GetComponent<ObjectRotator>();
        Translator = gameObject.GetComponent<ObjectTranslator>();
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.name == "PlayerPC") {
            if (Rotator) {
                Rotator.enabled = false;
            }
            if (Translator) {
                Translator.enabled = false;
            }
        }
    }

    void OnCollisionExit(Collision collision) {
        if (collision.gameObject.name == "PlayerPC") {
            if (Rotator) {
                Rotator.enabled = true;
            }
            if (Translator) {
                Translator.enabled = true;
            }
        }
    }

}
