using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopMovementWhenPlayer : MonoBehaviour {

    private ObjectRotator Rotator;
    private ObjectTranslator Translator;

    void Start()
    {
        if(gameObject.GetComponent<ObjectRotator>() != null) {
            Rotator = gameObject.GetComponent<ObjectRotator>();
        }
        if(gameObject.GetComponent<ObjectTranslator>() != null) {
            Translator = gameObject.GetComponent<ObjectTranslator>();
        }
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.name == "PlayerPC") {
            if (Rotator != null) {
                Rotator.enabled = false;
            }
            if (Translator != null) {
                Translator.enabled = false;
            }
        }
    }

    void OnCollisionExit(Collision collision) {
        if (collision.gameObject.name == "PlayerPC") {
            if (Rotator != null) {
                Rotator.enabled = true;
            }
            if (Translator != null) {
                Translator.enabled = true;
            }
        }
    }
}
