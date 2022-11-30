using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerPressurePlate : MonoBehaviour {

    [Header("Plate")]
    [SerializeField] private float PressYMin = 0f;
    [SerializeField] private float PressYMax = 0.0065f;

    [Header("Effects")]
    [SerializeField] private AbstractEffect EffectOnEnter;
    [SerializeField] private AbstractEffect EffectOnStay;
    [SerializeField] private AbstractEffect EffectOnExit;
    [SerializeField] private bool CancelOnExit = true;

    private Transform _press;
    private List<GameObject> _objects = new();
    private float _pressAnimateStep;

    void Start() {
        _press = transform.Find("Press");
        _pressAnimateStep = (PressYMax - PressYMin) / 10f;
    }

    void OnTriggerEnter(Collider other) {
        _objects.Add(other.gameObject);
        if (_objects.Count == 1) {  // only when first object enters
            EffectOnEnter?.Apply();
            StopAllCoroutines();
            StartCoroutine(AnimatePressDown());
        }
    }

    void OnTriggerStay(Collider other) {
        if (EffectOnStay && other.gameObject == _objects[0]) {  // only tick once when multiple objects
            EffectOnStay.Apply();
        }
    }

    void OnTriggerExit(Collider other) {
        _objects.Remove(other.gameObject);
        if (_objects.Count == 0) {  // only when last object leaves
            if (CancelOnExit) {
                EffectOnEnter?.CancelActive();
                EffectOnStay?.CancelActive();
            }
            EffectOnExit?.Apply();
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
