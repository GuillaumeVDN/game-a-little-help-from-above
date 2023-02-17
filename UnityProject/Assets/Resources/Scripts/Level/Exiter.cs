using UnityEngine;
using UnityEngine.SceneManagement;
using Valve.VR;
using Valve.VR.InteractionSystem;

public class Exiter : MonoBehaviour {

    [SerializeField] private string NextSceneName;
    [SerializeField] private SoundToPlay ExitSound;

    void OnCollisionEnter(Collision collision) {
        if (collision.collider.gameObject.name == "PlayerPC") {
            Exit();
        }
    }

    public void Exit() {
        // destroying interactable objects from current scene
        Throwable[] throwables = (Throwable[]) GameObject.FindObjectsOfType<Throwable>();
        foreach(Throwable throwable in throwables) {
            Destroy(throwable.gameObject);
        }

        Debug.Log("Done! Loading scene: " + NextSceneName);
        //SceneManager.LoadSceneAsync(NextSceneName);
        SteamVR_LoadLevel.Begin(NextSceneName);

        ExitSound?.Play(transform);
    }

}
