using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerPressurePlate : MonoBehaviour {

    [Header("Plate")]
    [SerializeField] private float PressYMin = 0f;
    [SerializeField] private float PressYMax = 0.0065f;

    [Header("Effect")]
    [SerializeField] private AbstractEffect Effect;
    [SerializeField] private bool OnlyOnEnter = false;

    private Transform _press;
    private List<GameObject> _objects = new();
    private float _pressAnimateStep;

    void Start() {
        _press = transform.Find("Press");
        _pressAnimateStep = (PressYMax - PressYMin) / 10f;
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
        for (float y = _press.localPosition.y; y > PressYMin; y -= _pressAnimateStep) {
            _press.localPosition = new(0f, y, 0f);
            yield return null;
        }
    }

    private IEnumerator AnimatePressUp() {
        for (float y = _press.localPosition.y; y < PressYMax; y += _pressAnimateStep) {
            _press.localPosition = new(0f, y, 0f);
            yield return null;
        }
    }

}
