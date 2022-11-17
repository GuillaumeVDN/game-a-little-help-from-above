using UnityEngine;

public class PlayerPCCamera : MonoBehaviour {

    private const float CameraSensX = 400f;
    private const float CameraSensY = 400f;
    private const float CameraDistanceToModel = 10f;
    private const float CameraClampY = 60f;

    public GameObject PlayerModel;
    public GameObject CameraHolder;
    public GameObject CameraFocusPoint;

    private Vector3 _initialCameraLocalPosition = Vector3.back * CameraDistanceToModel;
    private float _cameraYaw;
    private float _cameraPitch;

    void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update() {
        // rotate horizontally (yaw)
        var cameraYawDelta = Input.GetAxisRaw("Mouse X") * CameraSensX * Time.deltaTime;
        if (cameraYawDelta != 0f) {
            _cameraYaw += cameraYawDelta;
            transform.rotation = Quaternion.Euler(0f, _cameraYaw, 0f);
            PlayerModel.transform.rotation *= Quaternion.Euler(0f, -cameraYawDelta, 0f);  // keep model rotation so they can look at it from angles
        }

        // rotate vertically (pitch)
        _cameraPitch += -Input.GetAxisRaw("Mouse Y") * CameraSensY * Time.deltaTime;
        _cameraPitch = Mathf.Clamp(_cameraPitch, -CameraClampY, CameraClampY);
        CameraHolder.transform.localPosition = Quaternion.AngleAxis(_cameraPitch, Vector3.right) * _initialCameraLocalPosition;
        CameraHolder.transform.localRotation = Quaternion.LookRotation(CameraFocusPoint.transform.localPosition - CameraHolder.transform.localPosition);
    }

}
