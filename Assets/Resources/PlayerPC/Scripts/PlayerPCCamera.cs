using System.Collections.Generic;
using UnityEngine;

public class PlayerPCCamera : MonoBehaviour {

    [Header("Camera")]
    [SerializeField] private float CameraSensX = 400f;
    [SerializeField] private float CameraSensY = 400f;
    [SerializeField] private float CameraClampY = 60f;
    [SerializeField] private float InvisibleBelowDistance = 2.5f;

    [Header("References")]
    [SerializeField] private GameObject CameraHolder;
    [SerializeField] private GameObject CameraObject;
    [SerializeField] private GameObject CameraRaycastTarget;
    [SerializeField] private GameObject PlayerModel;

    private float _cameraYaw;
    private float _cameraPitch;
    private float _initialDistance;

    private readonly List<Renderer> _playerModelRenderers = new();
    private bool _isModelVisible = true;
    private RaycastHit _raycastHit;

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
            var dist = _raycastHit.distance * Mathf.Sign(_initialDistance) * (1 / transform.localScale.z);
            CameraObject.transform.localPosition = new Vector3(0f, 0f, dist);
            UpdateModelVisibility(Mathf.Abs(dist) >= InvisibleBelowDistance);
        } else {
            CameraObject.transform.localPosition = new Vector3(0f, 0f, _initialDistance);
            UpdateModelVisibility(true);
        }
    }

    private void UpdateModelVisibility(bool shouldBeVisible) {
        if (_isModelVisible != shouldBeVisible) {
            _playerModelRenderers.ForEach(r => r.enabled = shouldBeVisible);
            _isModelVisible = shouldBeVisible;
        }
    }

    public void SetRotation(Quaternion rotation) {
        PlayerModel.transform.rotation = rotation;
        _cameraYaw = rotation.eulerAngles.y;
    }

}
