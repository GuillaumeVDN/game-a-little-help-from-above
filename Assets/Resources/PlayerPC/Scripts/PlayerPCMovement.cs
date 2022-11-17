using UnityEngine;

public class PlayerPCMovement : MonoBehaviour {

    private const float MoveSpeedXZ = 1.75f;
    private const float Gravity = -5f;
    private const float JumpSpeed = 1.8f;
    private const float SmoothTime = 0.7f;
    private const float MaxDampenSpeed = 3f;

    public CharacterController Controller;
    public Animator Animator;
    public GameObject PlayerModel;

    private Vector3 _velocityXZ;
    private float _velocityY;
    private Vector3 _jumpDampenVelocity = Vector3.zero;

    void Update() {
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
            _jumpDampenVelocity = Vector3.zero; //reset dampening
        } else {
            _velocityXZ = Vector3.SmoothDamp(_velocityXZ, Vector3.zero, ref _jumpDampenVelocity, SmoothTime, MaxDampenSpeed);
            translationMultiplier = 0.5f;
        }

        float translationZ = Input.GetAxis("Vertical") * MoveSpeedXZ * translationMultiplier;  // get values for movement on axes
        float translationX = Input.GetAxis("Horizontal") * MoveSpeedXZ * translationMultiplier;  // strafe speed is lower than back and forth

        _velocityXZ = new Vector3(translationX, 0, translationZ);
        _velocityXZ = Vector3.ClampMagnitude(_velocityXZ, MoveSpeedXZ);  // clamp speed to max speed
        _velocityXZ = transform.rotation * _velocityXZ;  // rotate the whole thing to match transform orientation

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
