using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class CrankRotation : MonoBehaviour
{
    public LinearMapping LinearMapping;

    public float OutputValue = 0;

    private float LastValue;

    private float MaxSetp = 0.6f;

    void Start() {
        LastValue = LinearMapping.value;
    }

    void Update() {
        float step = LinearMapping.value - LastValue;
        if (Mathf.Abs(step) < MaxSetp) {
            OutputValue += step;
        } else {
            if(LinearMapping.value > LastValue) {
                step = 1 - LinearMapping.value + LastValue;
                OutputValue -= step;
            } else {
                step = 1 - LastValue + LinearMapping.value;
                OutputValue += step;
            }
        }
        if(LastValue != LinearMapping.value) {
            Debug.Log("output : " + OutputValue);
        }
        LastValue = LinearMapping.value;
    }
}
