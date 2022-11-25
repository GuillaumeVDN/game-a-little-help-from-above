using UnityEngine;

public class Exiter : MonoBehaviour {

    void OnCollisionEnter(Collision collision) {
        if (collision.collider.gameObject.name == "PlayerPC") {
            Debug.Log(">>>>>>>>>> Wouhouuuu! <<<<<<<<<<");
        }
    }

}
