using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class CrankRotation : MonoBehaviour
{
    public LinearMapping LinearMapping;

    public float OutputValue = 0; //gives number of rotations done by the crank, can be negative

    public float Step; //gives frame by frame rotation increment of the crank

    private float LastValue;

    private float MaxSetp = 0.6f;

    void Start() {
        LastValue = LinearMapping.value;
    }

    void Update() {
        Step = LinearMapping.value - LastValue;
        if (Mathf.Abs(Step) < MaxSetp) {
            OutputValue += Step;
        } else {
            if(LinearMapping.value > LastValue) {
                Step = 1 - LinearMapping.value + LastValue;
                OutputValue -= Step;
            } else {
                Step = 1 - LastValue + LinearMapping.value;
                OutputValue += Step;
            }
        }
        LastValue = LinearMapping.value;
    }
}
