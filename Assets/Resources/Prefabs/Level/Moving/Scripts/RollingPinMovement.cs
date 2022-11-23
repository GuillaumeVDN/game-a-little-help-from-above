using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RollingPinMovement : MonoBehaviour {

    public Transform StartPoint;
    public Transform EndPoint;
    public GameObject RollingPart;
    public ObjectRotator Rotator;

    private float Threshold = 0.01f;

    void Update()
    {
        if(Vector3.Distance(RollingPart.transform.position, StartPoint.position) < Threshold || Vector3.Distance(RollingPart.transform.position, EndPoint.position) < Threshold) {
            Rotator.enabled = false;
        } else {
            Rotator.enabled = true;
        }
    }
}
