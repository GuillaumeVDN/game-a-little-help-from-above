using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerPressurePlatePC : MonoBehaviour {

    private const float PRESS_Y_MAX = 0.0065f;
    private const float PRESS_Y_MIN = 0f;
    private const float PRESS_ANIMATE_STEP = (PRESS_Y_MAX - PRESS_Y_MIN) / 10f;

    public AbstractEffect Effect;
    public bool OnlyOnEnter = false;

    private Transform Press;
    private List<GameObject> _objects = new();

    void Start() {
        Press = transform.Find("Press");
    }

    void OnTriggerEnter(Collider other) {
        _objects.Add(other.gameObject);
        if (_objects.Count == 1) {  // only apply on enter for first object
            Effect.Apply();
            StopAllCoroutines();
            StartCoroutine(AnimatePressDown());
        }
    }

    void OnTriggerStay(Collider other) {
        if (!OnlyOnEnter && other.gameObject == _objects[0]) {  // only tick once when multiple objects
            Effect.Apply();
        }
    }

    void OnTriggerExit(Collider other) {
        _objects.Remove(other.gameObject);
        if (_objects.Count == 0) {
            StopAllCoroutines();
            StartCoroutine(AnimatePressUp());
        }
    }

    private IEnumerator AnimatePressDown() {
        for (float y = Press.localPosition.y; y > PRESS_Y_MIN; y -= PRESS_ANIMATE_STEP) {
            Press.localPosition = new(0f, y, 0f);
            yield return null;
        }
    }

    private IEnumerator AnimatePressUp() {
        for (float y = Press.localPosition.y; y < PRESS_Y_MAX; y += PRESS_ANIMATE_STEP) {
            Press.localPosition = new(0f, y, 0f);
            yield return null;
        }
    }

}
