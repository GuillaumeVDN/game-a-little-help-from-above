using System.Collections;
using System.Linq;
using UnityEngine;

public class TriggerButtonPC : MonoBehaviour {

    [SerializeField] private float ButtonXMax = 0f;
    [SerializeField] private float ButtonXMin = -0.01f;

    [SerializeField] private float TriggerRadius = 0.1f;
    [SerializeField] private EffectList PressEffects;
    [SerializeField] private bool AllowPressBeforeEffectsEnd = false;

    private Transform _button;
    private float _buttonAnimateStep;
    private bool _active = false;
    private bool _mustAnimateDownAtEffectsCallback = false;

    void Start() {
        _button = transform.Find("Button");
        _buttonAnimateStep = (ButtonXMax - ButtonXMin) / 100f;
    }

    void Update() {
        if ((!_active || AllowPressBeforeEffectsEnd) && Input.GetButtonDown("Interact")) {
            var colliders = Physics.OverlapSphere(_button.position, TriggerRadius);
            if (colliders.FirstOrDefault(c => c.gameObject.name == "PlayerPC") != null) {
                PressEffects.CancelActive();

                _active = true;
                _mustAnimateDownAtEffectsCallback = false;
                PressEffects.Apply(_ => {
                    _active = false;
                    if (_mustAnimateDownAtEffectsCallback) {  // if after effects are done, the animation has already been made back up
                        StopAllCoroutines();
                        StartCoroutine(AnimateButtonUp());
                    }
                });

                StopAllCoroutines();
                StartCoroutine(AnimateButtonDown());
            }
        }
    }
    
    private IEnumerator AnimateButtonDown() {
        for (float x = _button.localPosition.y; x > ButtonXMin; x -= _buttonAnimateStep) {
            _button.localPosition = new(x, 0f, 0f);
            yield return null;
        }
        if (_active) {  // if after down animation, effects are still active, then animate back up will be done in callback
            _mustAnimateDownAtEffectsCallback = true;
        } else {  // otherwise, animate back up instantly
            StartCoroutine(AnimateButtonUp());
        }
    }

    private IEnumerator AnimateButtonUp() {
        for (float x = _button.localPosition.x; x < ButtonXMax; x += _buttonAnimateStep) {
            _button.localPosition = new(x, 0f, 0f);
            yield return null;
        }
    }

}
