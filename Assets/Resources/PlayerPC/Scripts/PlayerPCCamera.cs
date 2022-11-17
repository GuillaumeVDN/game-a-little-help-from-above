using UnityEngine;

public class PlayerPCCamera : MonoBehaviour {

    private const float CameraSensX = 400f;
    private const float CameraSensY = 400f;
    private const float CameraClampY = 60f;
    private const float InvisibleBelowDistance = 3f;

    public GameObject PlayerModel;
    public GameObject CameraHolder;
    public GameObject CameraObject;
    public GameObject CameraRaycastTarget;

    private float InitialCameraZ;
    private float _cameraYaw;
    private float _cameraPitch;
    private RaycastHit _raycastHit;

    void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        InitialCameraZ = CameraObject.transform.localPosition.z;
    }

    void Update() {
        // update horizontal rotation (yaw)
        var cameraYawDelta = Input.GetAxisRaw("Mouse X") * CameraSensX * Time.deltaTime;
        if (cameraYawDelta != 0f) {
            _cameraYaw += cameraYawDelta;
            transform.rotation = Quaternion.Euler(0f, _cameraYaw, 0f);
            PlayerModel.transform.rotation *= Quaternion.Euler(0f, -cameraYawDelta, 0f);  // keep model rotation so they can look at it from angles
        }

        // update vertical rotation (pitch)
        var cameraPitchDelta = -Input.GetAxisRaw("Mouse Y") * CameraSensY * Time.deltaTime;
        if (cameraPitchDelta != 0f) {
            _cameraPitch += cameraPitchDelta;
            _cameraPitch = Mathf.Clamp(_cameraPitch, -CameraClampY, CameraClampY);
            CameraHolder.transform.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
        }

        // maybe bring closer to player to avoid clipping
        var initialLayer = gameObject.layer;
        gameObject.layer = 2;  // ignore raycast
        var hit = Physics.Linecast(CameraHolder.transform.position, CameraRaycastTarget.transform.position, out _raycastHit);
        gameObject.layer = initialLayer;

        if (hit) {
            var dist = _raycastHit.distance * Mathf.Sign(InitialCameraZ) * (1 / transform.localScale.z);
            CameraObject.transform.localPosition = new Vector3(0f, 0f, dist);
            if (dist < InvisibleBelowDistance) {
                // TODO : make player model invisible
            }
        } else {
            CameraObject.transform.localPosition = new Vector3(0f, 0f, InitialCameraZ);
        }
    }

}
