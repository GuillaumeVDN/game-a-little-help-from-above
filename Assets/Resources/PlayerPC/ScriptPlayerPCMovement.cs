using UnityEngine;

public class ScriptPlayerPCMovement : MonoBehaviour {

    public CharacterController Controller;
    public Animator Animator;

    private readonly float MoveSpeedXZ = 0.25f;
    private readonly float MoveAccelerationXZ = 0.05f;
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
        /*var x = (Input.GetKey(KeyCode.D) ? 1 : Input.GetKey(KeyCode.Q) ? -1 : 0) * Time.deltaTime * MoveSpeedX;
        var z = (Input.GetKey(KeyCode.Z) ? 1 : Input.GetKey(KeyCode.S) ? -1 : 0) * Time.deltaTime * MoveSpeedX;
        var mov = new Vector3(x, 0f, z);
        mov = Quaternion.AngleAxis(Yaw, Vector3.up) * mov;
        mov.y = Gravity;*/

        var up = Input.GetKey(KeyCode.D);
        if (up && Velocity.magnitude <= MoveSpeedXZ) {
            Velocity.x += MoveAccelerationXZ;
        } else if (!up && Velocity.x > 0f) {
            Velocity.x -= MoveAccelerationXZ;
        }

        var down = Input.GetKey(KeyCode.Q);
        if (down && Velocity.magnitude <= MoveSpeedXZ) {
            Velocity.x -= MoveAccelerationXZ;
        } else if (!down && Velocity.x < 0f) {
            Velocity.x += MoveAccelerationXZ;
        }

        var right = Input.GetKey(KeyCode.Z);
        if (right && Velocity.magnitude <= MoveSpeedXZ) {
            Velocity.z += MoveAccelerationXZ;
        } else if (!right && Velocity.z > 0f) {
            Velocity.z -= MoveAccelerationXZ;
        }

        var left = Input.GetKey(KeyCode.S);
        if (left && Velocity.magnitude <= MoveSpeedXZ) {
            Velocity.z -= MoveAccelerationXZ;
        } else if (!left && Velocity.z < 0f) {
            Velocity.z += MoveAccelerationXZ;
        }

        var mov = Velocity * 1f;
        mov = Quaternion.AngleAxis(Yaw, Vector3.up) * mov;
        mov.y = Gravity;

        Controller.Move(mov);

        // animate
        var animation = "Idle";
        if (mov.magnitude <= 0.01f) {
            var look = Quaternion.AngleAxis(Yaw, Vector3.up) * Vector3.forward;
            var angle = Vector3.Angle(look, mov);

            if ((angle >= 315f && angle <= 360f) || (angle >= 0f && angle < 45f)) {
                animation = "MovingForward";
            } else if (angle >= 45f && angle < 135f) {
                animation = "MovingRight";
            } else if (angle >= 135f && angle < 225f) {
                animation = "MovingBackward";
            } else if (angle >= 225f && angle < 315f) {
                animation = "MovingLeft";
            }
        }

        if (!Animator.GetCurrentAnimatorStateInfo(0).IsName(animation)) {
            Animator.Play(animation);
        }
    }

}
