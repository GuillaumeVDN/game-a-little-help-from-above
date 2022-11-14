using UnityEngine;

public class ScriptPlayerPCMovement : MonoBehaviour {

    public CharacterController Controller;
    public float MoveSpeed;
    public float Gravity;
    public float LookSensX;
    public float LookSensY;
    
    private float Yaw;

    void Start() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update() {
        // rotate view
        Yaw += Input.GetAxisRaw("Mouse X") * Time.deltaTime * LookSensY;
        transform.rotation = Quaternion.Euler(0f, Yaw, 0f);

        // move player
        var x = (Input.GetKey(KeyCode.D) ? 1 : Input.GetKey(KeyCode.Q) ? -1 : 0) * Time.deltaTime * MoveSpeed;
        var z = (Input.GetKey(KeyCode.Z) ? 1 : Input.GetKey(KeyCode.S) ? -1 : 0) * Time.deltaTime * MoveSpeed;
        var mov = new Vector3(x, 0f, z);
        mov = Quaternion.AngleAxis(Yaw, Vector3.up) * mov;

        Controller.Move(mov);
    }

}
