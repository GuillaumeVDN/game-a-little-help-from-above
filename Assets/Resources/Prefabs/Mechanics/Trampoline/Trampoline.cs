using UnityEngine;

public class Trampoline : MonoBehaviour {

    public float Multiplier = 1.1f;
    public float MinVelocity = 3f;

    void OnTriggerEnter(Collider other) {
        var obj = other.gameObject;
        if (obj.name == "PlayerPC") {
            var mov = obj.GetComponent<PlayerPCMovement>();
            Debug.Log("trampoline hit " + mov.VelocityY);
            if (mov.VelocityY < 0f && !obj.GetComponent<CharacterController>().isGrounded) {
                mov.VelocityY = Mathf.Max(-mov.VelocityY * Multiplier, MinVelocity);
            }
        }
    }

}
