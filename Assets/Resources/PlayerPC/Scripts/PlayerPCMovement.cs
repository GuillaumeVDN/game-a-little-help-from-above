using UnityEngine;

public class PlayerPCMovement : MonoBehaviour {

    private const float CameraSensX = 400f;
    private const float CameraSensY = 400f;
    private const float CameraDistanceToModel = 10f;
    private const float MoveSpeedXZ = 1.75f;
    private const float Gravity = -5f;
    private const float JumpSpeed = 1.8f;

    public CharacterController Controller;
    public Animator Animator;
    public GameObject PlayerModel;
    public GameObject CameraHolder;
    public GameObject CameraFocusPoint;

    private Vector3 _velocityXZ;
    private float _velocityY;

    private Vector3 _initialCameraLocalPosition = Vector3.back * CameraDistanceToModel;
    private float _cameraYaw;
    private float _cameraPitch;

    private Vector3 JumpDampenVelocity = Vector3.zero;
    private readonly float SmoothTime = 0.7f;
    private readonly float MaxDampenSpeed = 3f;

    void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update() {
        // rotate camera
        var cameraYawDelta = Input.GetAxisRaw("Mouse X") * CameraSensX * Time.deltaTime;
        if (cameraYawDelta != 0f) {
            _cameraYaw += cameraYawDelta;
            transform.rotation = Quaternion.Euler(0f, _cameraYaw, 0f);
            PlayerModel.transform.rotation *= Quaternion.Euler(0f, -cameraYawDelta, 0f);  // keep model rotation so they can look at it from angles
        }

        _cameraPitch += -Input.GetAxisRaw("Mouse Y") * CameraSensY * Time.deltaTime;
        _cameraPitch = Mathf.Clamp(_cameraPitch, -89f, 89f);
        CameraHolder.transform.localPosition = Quaternion.AngleAxis(_cameraPitch, Vector3.right) * _initialCameraLocalPosition;
        CameraHolder.transform.localRotation = Quaternion.LookRotation(CameraFocusPoint.transform.localPosition - CameraHolder.transform.localPosition);

        // calculate Y velocity
        if (Controller.isGrounded) {
            if (Input.GetKeyDown(KeyCode.Space)) {
                _velocityY = JumpSpeed;
            }
        } else {
            _velocityY += Gravity * Time.deltaTime;
        }

        // calculate XZ velocity
        float translationMultiplier = 1f;

        if (Controller.isGrounded) {
            JumpDampenVelocity = Vector3.zero; //reset dampening
        } else {
            _velocityXZ = Vector3.SmoothDamp(_velocityXZ, Vector3.zero, ref JumpDampenVelocity, SmoothTime, MaxDampenSpeed);
            translationMultiplier = 0.5f;
        }

        float translationZ = Input.GetAxis("Vertical") * MoveSpeedXZ * translationMultiplier;  // get values for movement on axes
        float translationX = Input.GetAxis("Horizontal") * MoveSpeedXZ * translationMultiplier;  // strafe speed is lower than back and forth

        _velocityXZ = new Vector3(translationX, 0, translationZ);
        _velocityXZ = Vector3.ClampMagnitude(_velocityXZ, MoveSpeedXZ);  // clamp speed to max speed
        _velocityXZ = Quaternion.AngleAxis(_cameraYaw, Vector3.up) * _velocityXZ;  // rotate the whole thing to match camera

        // move player and rotate model to moving direction
        Controller.Move(new Vector3(_velocityXZ.x, _velocityY, _velocityXZ.z) * Time.deltaTime);
        if (_velocityXZ != Vector3.zero) {
            PlayerModel.transform.rotation = Quaternion.LookRotation(_velocityXZ, Vector3.up);
        }

        // play correct animation
        var animation = "Idle";
        if (!Controller.isGrounded) {
            if (_velocityY > 0f) {
                animation = "Jumping";
            } else if (_velocityY < 0f) {
                animation = "Jumping";  // "Falling";
            }
        } else if (_velocityXZ != Vector3.zero) {
            animation = "MovingForward";
        }
        if (!Animator.GetCurrentAnimatorStateInfo(0).IsName(animation)) {
            Animator.Play(animation);
        }
    }

}
