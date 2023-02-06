using System.Linq;
using UnityEngine;

public class TriggerButtonPC : MonoBehaviour {

    [SerializeField] private float TriggerRadius = 0.1f;
    [SerializeField] private EffectList PressEffects;
    [SerializeField] private bool AllowPressBeforeEffectsEnd = false;

    private Transform _press;
    private bool _pressing = false;

    void Start() {
        _press = transform.Find("Press");
    }

    void Update() {
        if ((!_pressing || AllowPressBeforeEffectsEnd) && Input.GetButtonDown("Interact")) {
            var colliders = Physics.OverlapSphere(_press.position, TriggerRadius);
            if (colliders.FirstOrDefault(c => c.gameObject.name == "PlayerPC") != null) {
                _pressing = true;
                PressEffects.CancelActive();
                PressEffects.Apply(_ => _pressing = false);
            }
        }
    }

}
