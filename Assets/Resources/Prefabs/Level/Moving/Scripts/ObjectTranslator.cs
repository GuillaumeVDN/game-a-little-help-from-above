using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectTranslator : MonoBehaviour {

    public enum Axis {
        XAxis,
        YAxis,
        ZAxis
    };

    public GameObject ObjectToTranslate;
    public CrankRotation CrankRotation;
    public float Gain = 1;
    public Axis TranslationAxis;

    public Transform StartPoint;
    public Transform EndPoint;

    private Vector3 StartPosition;
    private Vector3 EndPosition;

    private float TranslateSpeed;

    void Start() {
        if(StartPoint == null) {
            StartPosition = Vector3.negativeInfinity;
        } else {
            StartPosition = StartPoint.transform.position;
        }
        if(EndPoint == null) {
            EndPosition = Vector3.positiveInfinity;
        } else {
            EndPosition = EndPoint.transform.position;
        }
        if(StartPoint != null && EndPoint != null) {
            TranslateSpeed = Vector3.Distance(StartPosition, EndPosition);
        } else {
            TranslateSpeed = 2.5f;
        }
    }

    void Update()
    {
        float increment = CrankRotation.Step * TranslateSpeed * Gain;
        switch (TranslationAxis) {
            case Axis.XAxis:
                if (ObjectToTranslate.transform.position.x + increment > StartPosition.x && ObjectToTranslate.transform.position.x + increment < EndPosition.x) {
                    ObjectToTranslate.transform.Translate(new Vector3(increment, 0, 0), Space.World);
                }
                break;
            case Axis.YAxis:
                if (ObjectToTranslate.transform.position.y + increment > StartPosition.y && ObjectToTranslate.transform.position.y + increment < EndPosition.y) {
                    ObjectToTranslate.transform.Translate(new Vector3(0, increment, 0), Space.World);
                }
                break;
            default: //Z axis
                if (ObjectToTranslate.transform.position.z + increment > StartPosition.z && ObjectToTranslate.transform.position.z + increment < EndPosition.z) {
                    ObjectToTranslate.transform.Translate(new Vector3(0, 0, increment), Space.World);
                }
                break;
        }
    }
}
