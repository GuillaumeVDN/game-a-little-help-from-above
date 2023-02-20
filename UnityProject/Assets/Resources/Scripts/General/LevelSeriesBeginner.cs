using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class LevelSeriesBeginner : MonoBehaviour {
    
    [SerializeField] private LevelManager.LevelSeriesType SeriesType;
    
    private LevelManager _levelManager;
    
    
    void Start() {
        _levelManager = GameObject.Find("GameScripts").GetComponent<LevelManager>();
    }
    
    void OnCollisionEnter(Collision collision) {
        if (collision.collider.gameObject.name == "PlayerPC") {
            BeginSeries();
        }
    }

    private void BeginSeries() {
        // destroying interactable objects from current scene
        Throwable[] throwables = (Throwable[]) GameObject.FindObjectsOfType<Throwable>();
        foreach(Throwable throwable in throwables) {
            Destroy(throwable.gameObject);
        }
        
        _levelManager.BeginSeries(SeriesType);
    }
}
