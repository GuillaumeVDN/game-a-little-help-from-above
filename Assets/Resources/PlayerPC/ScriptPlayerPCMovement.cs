using UnityEngine;

public class ScriptPlayerPCMovement : MonoBehaviour {

    public CharacterController Controller;
    public Animator Animator;
    public GameObject PlayerModel;
    public GameObject CameraHolder;
    public GameObject CameraFocusPoint;

    private readonly float MoveSpeedXZ = 10f;
    private readonly float MoveSpeedY = 0.05f;

    private readonly float CameraSensX = 400f;
    private readonly float CameraSensY = 400f;
    private readonly float CameraDistanceToModel = 3.5f;

    private readonly float JumpHeight = 0.15f;
    private readonly float JumpAcceleration = 10f;
    private readonly float GravityAcceleration = -5f;
    private readonly float GroundedVelocity = -0.5f;  // not zero, otherwise "Controller.isGrounded" will switch between true and false

    private Vector3 _velocityXZ;
    private float _velocityY;
    
    private Vector3 _initialCameraLocalPosition;
    private float _cameraYaw;
    private float _cameraPitch;

    void Start() {
        //_initialCameraLocalPosition = CameraHolder.transform.localPosition * 1f;
        _initialCameraLocalPosition = PlayerModel.transform.localPosition + (Vector3.back * CameraDistanceToModel);  // from player feet

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update() {
        // rotate camera
        _cameraYaw += Input.GetAxisRaw("Mouse X") * CameraSensX * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0f, _cameraYaw, 0f);

        _cameraPitch += -Input.GetAxisRaw("Mouse Y") * CameraSensY * Time.deltaTime;
        _cameraPitch = Mathf.Clamp(_cameraPitch, 0f, 89f);
        CameraHolder.transform.localPosition = Quaternion.AngleAxis(_cameraPitch, Vector3.right) * _initialCameraLocalPosition;
        CameraHolder.transform.localRotation = Quaternion.LookRotation(CameraFocusPoint.transform.localPosition - CameraHolder.transform.localPosition);

        Debug.Log("_pitch " + _cameraPitch);

        // calculate Y velocity
        if (Controller.isGrounded) {
            if (Input.GetKey(KeyCode.Space)) {
                _velocityY = Mathf.Sqrt(JumpHeight * JumpAcceleration) * MoveSpeedY;
            } else {
                _velocityY = GroundedVelocity;
            }
        } else {
            _velocityY += GravityAcceleration * MoveSpeedY * Time.deltaTime;
        }

        // calculate XZ velocity
        float translationZ = Input.GetAxis("Vertical") * MoveSpeedXZ * Time.deltaTime;  // get values for movement on axes
        float translationX = Input.GetAxis("Horizontal") * MoveSpeedXZ * Time.deltaTime;  // strafe speed is lower than back and forth

        _velocityXZ = new Vector3(translationX, 0, translationZ);
        _velocityXZ = Vector3.ClampMagnitude(_velocityXZ, MoveSpeedXZ);  // clamp speed to max speed
        _velocityXZ = Quaternion.AngleAxis(_cameraYaw, Vector3.up) * _velocityXZ;  // rotate the whole thing to match camera

        // move player and rotate model to moving direction
        Controller.Move(new Vector3(_velocityXZ.x, _velocityY, _velocityXZ.z));

        if (_velocityXZ != Vector3.zero) {
            PlayerModel.transform.rotation = Quaternion.LookRotation(_velocityXZ, Vector3.up);
        }

        // animate player
        var animation = "Idle";
        if (_velocityY != GroundedVelocity) {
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
