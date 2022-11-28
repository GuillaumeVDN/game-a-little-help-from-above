using UnityEngine;

/* Used to "attach" this gameObject to another and rotate it */
public class ContactPointRotation : MonoBehaviour {

    [field: SerializeField] public Transform ObjectTransform { get; set; }

    private Vector3 _lastState;

    public void RotationStart() {
        _lastState = ObjectTransform.rotation.eulerAngles;
    }

    void Update() {
        Vector3 rotate = ObjectTransform.rotation.eulerAngles - _lastState;
        gameObject.transform.Rotate(rotate);
        _lastState = ObjectTransform.rotation.eulerAngles;
    }

}
