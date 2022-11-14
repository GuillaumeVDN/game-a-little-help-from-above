using UnityEngine;

public class ScriptPlayerPCMovement : MonoBehaviour {

    public CharacterController Controller;
    public float MoveSpeedX;
    public float MoveSpeedY;
    public float LookSensX;
    public float LookSensY;
    public float JumpHeight;
    
    private float Yaw;
    private float Gravity;

    void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update() {
        // rotate view
        Yaw += Input.GetAxisRaw("Mouse X") * Time.deltaTime * LookSensY;
        transform.rotation = Quaternion.Euler(0f, Yaw, 0f);

        // calculate gravity and/or jump
        if (Controller.isGrounded) {
            Gravity = 0;
            if (Input.GetKey(KeyCode.Space)) {
                Gravity += Mathf.Sqrt(JumpHeight * 9.81f) * MoveSpeedY;
            }
        } else {
            Gravity -= 9.81f * Time.deltaTime * MoveSpeedY;
            Debug.Log("Gravity : " + Gravity + ", player Y " + Controller.transform.position.y + ", grav " + (9.81f * Time.deltaTime));
        }

        // move player
        var x = (Input.GetKey(KeyCode.D) ? 1 : Input.GetKey(KeyCode.Q) ? -1 : 0) * Time.deltaTime * MoveSpeedX;
        var z = (Input.GetKey(KeyCode.Z) ? 1 : Input.GetKey(KeyCode.S) ? -1 : 0) * Time.deltaTime * MoveSpeedX;
        var mov = new Vector3(x, 0f, z);
        mov = Quaternion.AngleAxis(Yaw, Vector3.up) * mov;
        mov.y = Gravity;

        Controller.Move(mov);
    }

}
