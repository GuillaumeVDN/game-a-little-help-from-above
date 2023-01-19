using UnityEngine;

public class RollingPinMovement : MonoBehaviour {

    [SerializeField] private GameObject RollingPart;
    [SerializeField] private ObjectRotator Rotator;
    [SerializeField] private float Threshold = 0.01f;
    [SerializeField] private Transform StartPoint;
    [SerializeField] private Transform EndPoint;

    void Update() {
        if (Vector3.Distance(RollingPart.transform.position, StartPoint.position) < Threshold || Vector3.Distance(RollingPart.transform.position, EndPoint.position) < Threshold) {
            Rotator.enabled = false;
        } else {
            Rotator.enabled = true;
        }
    }

}
