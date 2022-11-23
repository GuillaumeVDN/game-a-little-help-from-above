using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectRotator : MonoBehaviour
{
    public enum Axis {
        XAxis,
        YAxis,
        ZAxis
    };

    public GameObject ObjectToRotate;
    public CrankRotation CrankRotation;
    public float Gain = 1;
    public Axis RotationAxis;

    void Start()
    {
        
    }

    void Update()
    {
        switch (RotationAxis) {
            case Axis.XAxis:
                ObjectToRotate.transform.Rotate(CrankRotation.Step * 360 * Gain, 0, 0);
                break;
            case Axis.YAxis:
                ObjectToRotate.transform.Rotate(0, CrankRotation.Step * 360 * Gain, 0);
                break;
            default: //Z axis
                ObjectToRotate.transform.Rotate(0, 0, CrankRotation.Step * 360 * Gain);
                break;
        }
    }
}
