using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerPressurePlate : MonoBehaviour {

    [SerializeField] private float PressYMin = 0f;
    [SerializeField] private float PressYMax = 0.0065f;

    [SerializeField] private EffectList EffectsOnEnter;
    [SerializeField] private EffectList EffectsOnStay;
    [SerializeField] private EffectList EffectsOnExit;
    
    [SerializeField] private bool CancelOnEnter = true;
    [SerializeField] private bool CancelOnExit = true;

    [SerializeField] private SoundToPlay SoundToPlayEnter;
    [SerializeField] private SoundToPlay SoundToPlayExit;

    private Transform _press;
    private List<GameObject> _objects = new();
    private float _pressAnimateStep;
    private PlayerPCMovement _pcMovement;

    void Start() {
        _press = transform.Find("Press");
        _pressAnimateStep = (PressYMax - PressYMin) / 100f;
    }

    void OnTriggerEnter(Collider other) {
        if (!_pcMovement) _pcMovement = FindObjectOfType<PlayerPCMovement>();
        
        _objects.Add(other.gameObject);
        if (_objects.Count == 1) {  // only when first object enters
            if (CancelOnEnter) {
                EffectsOnStay?.CancelActive();
                EffectsOnExit?.CancelActive();
            }
            EffectsOnEnter?.Apply();
            SoundToPlayEnter?.Play(_press);
            StopAllCoroutines();
            StartCoroutine(AnimatePressDown());
        }
    }

    void OnTriggerStay(Collider other) {
        if (EffectsOnStay != null && other.gameObject == _objects[0]) {  // only tick once when multiple objects
            EffectsOnStay.Apply();
        }
    }

    void OnTriggerExit(Collider other) {
        _objects.Remove(other.gameObject);
        if (_objects.Count == 0) {  // only when last object leaves
            if (CancelOnExit) {
                EffectsOnEnter?.CancelActive();
                EffectsOnStay?.CancelActive();
            }
            EffectsOnExit?.Apply();
            SoundToPlayExit?.Play(_press);
            StopAllCoroutines();
            StartCoroutine(AnimatePressUp());
        }
    }

    private IEnumerator AnimatePressDown() {
        for (float y = _press.localPosition.y; y > PressYMin; y -= _pressAnimateStep) {
            _press.localPosition = new(0f, y, 0f);
            _pcMovement.RedetecteGroundedHitAndFixToGroundHitYIfNeeded(_press.name);
            yield return null;
        }
    }

    private IEnumerator AnimatePressUp() {
        for (float y = _press.localPosition.y; y < PressYMax; y += _pressAnimateStep) {
            _press.localPosition = new(0f, y, 0f);
            _pcMovement.RedetecteGroundedHitAndFixToGroundHitYIfNeeded(_press.name);
            yield return null;
        }
    }

}
