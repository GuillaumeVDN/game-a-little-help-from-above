using UnityEngine;
using Valve.VR.InteractionSystem;

public class CrankRotation : MovementOutput {

    [SerializeField] private LinearMapping LinearMapping;
    //[field: SerializeField] public float TotalValue { get; private set; } = 0;  // gives number of rotations done by the crank, can be negative
    //[field: SerializeField] public float Step { get; set; }  // gives frame by frame rotation increment of the crank
    [SerializeField] private float MaxStep = 0.6f;

    private float _lastValue;

    void Start() {
        _lastValue = LinearMapping.value;
    }

    void Update() {
        Step = LinearMapping.value - _lastValue;
        if (Mathf.Abs(Step) < MaxStep) {
            TotalValue += Step;
        } else {
            if (LinearMapping.value > _lastValue) {
                Step = 1 - LinearMapping.value + _lastValue;
                TotalValue -= Step;
            } else {
                Step = 1 - _lastValue + LinearMapping.value;
                TotalValue += Step;
            }
        }
        _lastValue = LinearMapping.value;
    }
}
