using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Valve.VR;
using Valve.VR.InteractionSystem;

public class Exiter : MonoBehaviour {
    
    [SerializeField] private SoundToPlay ExitSound;

    private LevelManager _levelManager;

    private void Start() {
        _levelManager = GameObject.Find("GameScripts").GetComponent<LevelManager>();
    }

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
        
        //SceneManager.LoadSceneAsync(NextSceneName);
        
        // play win sound
        ExitSound?.Play(transform);
        
        // load next level
        _levelManager.MoveToNextLevel();

        
    }

}
