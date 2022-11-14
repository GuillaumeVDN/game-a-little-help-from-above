using UnityEngine;

public class ScriptPlayerPCMovement : MonoBehaviour {

    public CharacterController Controller;
    public Animator Animator;
    public GameObject PlayerModel;

    private readonly float SpeedZ = 0.15f;
    private readonly float SpeedX = 0.08f;
    private readonly float MoveSpeedY = 0.05f;

    private readonly float LookSensX = 400f;
    private readonly float LookSensY = 400f;

    private readonly float JumpHeight = 0.75f;

    private Vector3 Velocity;
    private float Yaw;
    private float Gravity;

    void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update() {
        // rotate view
        Yaw += Input.GetAxisRaw("Mouse X") * Time.deltaTime * LookSensX;
        transform.rotation = Quaternion.Euler(0f, Yaw, 0f);

        // calculate gravity and/or jump
        if (Controller.isGrounded) {
            Gravity = 0;
            if (Input.GetKey(KeyCode.Space)) {
                Gravity += Mathf.Sqrt(JumpHeight * 9.81f) * MoveSpeedY;
            }
        } else {
            Gravity -= 9.81f * Time.deltaTime * MoveSpeedY;
        }

        // move player
        float translationZ = Input.GetAxis("Vertical") * SpeedZ; //get values for movement on axes
        float translationX = Input.GetAxis("Horizontal") * SpeedX; //strafe speed is lower than back and forth

        Velocity = new Vector3(translationX, 0, translationZ);
        Velocity = Vector3.ClampMagnitude(Velocity, SpeedZ); //clamp speed to max speed

        var mov = Velocity * 1f;
        mov = Quaternion.AngleAxis(Yaw, Vector3.up) * mov;
        mov.y = Gravity;

        Controller.Move(mov);

        // animate
        var animation = "Idle";
        /*if (Gravity > 0f) {
            animation = "Jumping";
        } else if (Gravity < 0f) {
            animation = "Falling";
        } else*/ if (Velocity.magnitude > 0f) {

            PlayerModel.transform.rotation = Quaternion.LookRotation(mov, Vector3.up);

            animation = "MovingForward";

            /*var look = Quaternion.AngleAxis(Yaw, Vector3.up) * Vector3.forward;
            var angle = Vector3.Angle(look, mov);

            if ((337.5f <= angle && angle < 359f) || (0f <= angle && angle < 22.5f)) {
                animation = "MovingForward";
            } else if (22.5f <= angle && angle < 67.5f) {
                animation = "MovingForwardRight";
            } else if (67.5f <= angle && angle < 112.5f) {
                animation = "MovingRight";
            } else if (112.5f <= angle && angle < 157.5f) {
                animation = "MovingBackwardRight";
            } else if (157.5f <= angle && angle < 202.5f) {
                animation = "MovingBackward";
            } else if (202.5f <= angle && angle < 247.5f) {
                animation = "MovingBackwardLeft";
            } else if (247.5f <= angle && angle < 292.5f) {
                animation = "MovingLeft";
            } else if (292.5f <= angle && angle < 337.5f) {
                animation = "MovingForwardLeft";
            }*/
        }

        if (!Animator.GetCurrentAnimatorStateInfo(0).IsName(animation)) {
            Animator.Play(animation);
        }
    }

}
