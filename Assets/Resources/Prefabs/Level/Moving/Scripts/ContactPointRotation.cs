using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContactPointRotation : MonoBehaviour {
    //Used to "attach" this gameObject to another and rotate it

    public Transform ObjectTransform;

    private Vector3 LastState;

    public void RotationStart() {
        LastState = ObjectTransform.rotation.eulerAngles;
    }

    void Update()
    {
        Vector3 rotate = ObjectTransform.rotation.eulerAngles - LastState;
        gameObject.transform.Rotate(rotate);
        LastState = ObjectTransform.rotation.eulerAngles;
    }
}
