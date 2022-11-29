using UnityEngine;

public enum RotationAxis {
    XAxis,
    YAxis,
    ZAxis
}

public class ObjectRotator : MonoBehaviour {

    [SerializeField] private GameObject ObjectToRotate;
    [SerializeField] private MovementOutput MovementOutput;
    [SerializeField] private float Gain = 1;
    [SerializeField] private RotationAxis RotationAxis;

    void Update()
    {
        switch (RotationAxis) {
            case RotationAxis.XAxis:
                ObjectToRotate.transform.Rotate(MovementOutput.Step * 360 * Gain, 0, 0);
                break;
            case RotationAxis.YAxis:
                ObjectToRotate.transform.Rotate(0, MovementOutput.Step * 360 * Gain, 0);
                break;
            default: //Z axis
                ObjectToRotate.transform.Rotate(0, 0, MovementOutput.Step * 360 * Gain);
                break;
        }
    }

}
