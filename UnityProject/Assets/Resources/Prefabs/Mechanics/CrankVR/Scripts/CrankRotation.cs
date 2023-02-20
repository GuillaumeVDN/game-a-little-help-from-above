using System;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class CrankRotation : MovementOutput {

    [SerializeField] private LinearMapping LinearMapping;
    [SerializeField] private float MaxStep = 0.6f;
    [SerializeField] private float SoundStepTreshold = 0.05f;
    [SerializeField] private SoundToPlay SoundToPlayStep;

    private float _lastValue;
    private DateTime _lastStepAt;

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
        
        if (Mathf.Abs(Step) >= SoundStepTreshold) {
            _lastStepAt = DateTime.Now;
            SoundToPlayStep?.Start(gameObject);
        } else {
            if ((DateTime.Now - _lastStepAt).Milliseconds >= 50)
                SoundToPlayStep?.Stop();
        }
    }
    
}
