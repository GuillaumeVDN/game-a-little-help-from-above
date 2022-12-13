using UnityEngine;
using UnityEngine.SceneManagement;
using Valve.VR;

public class Exiter : MonoBehaviour {

    [SerializeField] private string NextSceneName;

    void OnCollisionEnter(Collision collision) {
        if (collision.collider.gameObject.name == "PlayerPC") {
            Debug.Log("Done! Loading scene: " + NextSceneName);
            //SceneManager.LoadSceneAsync(NextSceneName);
            SteamVR_LoadLevel.Begin(NextSceneName);
        }
    }

}
