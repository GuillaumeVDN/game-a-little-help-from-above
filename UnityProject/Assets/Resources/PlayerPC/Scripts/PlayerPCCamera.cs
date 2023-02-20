using System.Collections.Generic;
using UnityEngine;

public class PlayerPCCamera : MonoBehaviour {

    [Header("Camera")]
    [SerializeField] private float CameraSensX = 400f;
    [SerializeField] private float CameraSensY = 400f;
    [SerializeField] private float CameraClampY = 60f;
    [SerializeField] private float InvisibleBelowDistance = 2.5f;
    [SerializeField] private LayerMask CameraRaycastMask;
    [SerializeField] private LayerMask CameraCullingMaskVisible;
    [SerializeField] private LayerMask CameraCullingMaskInvisible;

    [Header("References")]
    [SerializeField] private Transform CameraHolder;
    [SerializeField] private Camera CameraObject;
    [SerializeField] private Transform CameraRaycastTarget;
    [SerializeField] private GameObject PlayerModel;
    [SerializeField] private GameObject PlayerModelVRUI;

    private float _cameraYaw;
    private float _cameraPitch;
    private float _initialDistance;

    private readonly List<Renderer> _playerModelRenderers = new();
    private bool _isModelVisible = true;

    void Start() {
        _initialDistance = CameraObject.transform.localPosition.z;
        _playerModelRenderers.AddRange(PlayerModel.GetComponentsInChildren<Renderer>());

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update() {
        // update horizontal rotation (yaw)
        var cameraYawDelta = Input.GetAxisRaw("Mouse X") * CameraSensX * Time.deltaTime;
        if (cameraYawDelta != 0f) {
            _cameraYaw += cameraYawDelta;
            transform.rotation = Quaternion.Euler(0f, _cameraYaw, 0f);
            PlayerModel.transform.rotation *= Quaternion.Euler(0f, -cameraYawDelta, 0f);  // keep model rotation so they can look at it from angles
            PlayerModelVRUI.transform.rotation *= Quaternion.Euler(0f, -cameraYawDelta, 0f);
        }

        // update vertical rotation (pitch)
        var cameraPitchDelta = -Input.GetAxisRaw("Mouse Y") * CameraSensY * Time.deltaTime;
        if (cameraPitchDelta != 0f) {
            _cameraPitch += cameraPitchDelta;
            _cameraPitch = Mathf.Clamp(_cameraPitch, -CameraClampY, CameraClampY);
            CameraHolder.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
        }

        // maybe bring closer to player to avoid clipping
        var initialLayer = gameObject.layer;
        gameObject.layer = 2;  // ignore raycast
        var hit = Physics.Linecast(CameraHolder.position, CameraRaycastTarget.position, out RaycastHit raycastHit, CameraRaycastMask, QueryTriggerInteraction.Ignore);
        gameObject.layer = initialLayer;

        if (hit) {
            var dist = raycastHit.distance * Mathf.Sign(_initialDistance) * (1 / transform.localScale.z);
            CameraObject.transform.localPosition = new Vector3(0f, 0f, dist * 0.75f);
            UpdateModelVisibility(Mathf.Abs(dist) >= InvisibleBelowDistance);
        } else {
            CameraObject.transform.localPosition = new Vector3(0f, 0f, _initialDistance);
            UpdateModelVisibility(true);
        }
    }

    private void UpdateModelVisibility(bool shouldBeVisible) {
        if (_isModelVisible != shouldBeVisible) {
            CameraObject.cullingMask = shouldBeVisible ? CameraCullingMaskVisible : CameraCullingMaskInvisible;
            _isModelVisible = shouldBeVisible;
        }
    }

    public void SetRotation(Quaternion rotation) {
        _cameraYaw = rotation.eulerAngles.y;
        _cameraPitch = rotation.eulerAngles.x;

        PlayerModel.transform.rotation = Quaternion.Euler(0f, _cameraYaw, 0f);
        PlayerModelVRUI.transform.rotation = Quaternion.Euler(0f, _cameraYaw, 0f);
        CameraHolder.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
    }

}
