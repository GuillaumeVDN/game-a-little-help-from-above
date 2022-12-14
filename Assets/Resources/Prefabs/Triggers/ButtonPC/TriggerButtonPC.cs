using System.Linq;
using UnityEngine;

public class TriggerButtonPC : MonoBehaviour {

    [SerializeField] private float TriggerRadius = 0.1f;
    [SerializeField] private EffectList PressEffects;

    private Transform _press;
    private GameObject _playerPC;

    void Start() {
        _press = transform.Find("Press");
        _playerPC = GameObject.Find("PlayerPC");
    }

    void Update() {
        if (Input.GetButtonDown("Interact")) {
            var colliders = Physics.OverlapSphere(_press.position, TriggerRadius);
            if (colliders.FirstOrDefault(c => c.gameObject == _playerPC) != null) {
                PressEffects.Apply();
            }
        }
    }

}
