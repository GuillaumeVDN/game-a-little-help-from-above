using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DevUtils : MonoBehaviour {

    [SerializeField] private KeyCode KeyLevelExit = KeyCode.Backspace;
    [SerializeField] private KeyCode KeyToggleCheats = KeyCode.Return;
    
    [SerializeField] private GameObject GameScriptsPrefab;

    private Exiter _exiter;
    private Transform _cheats;
    private Dictionary<Transform, Vector3> _cheatLocalPositions = new();

    void Start() {
        _exiter = FindObjectOfType<Exiter>();

        // save cheats positions
        _cheats = GameObject.Find("Cheats")?.transform;
        if (_cheats) {
            foreach (Transform child in _cheats) {
                _cheatLocalPositions.Add(child, child.localPosition);
            }
        }
        
        // init game scripts if not present
        if (GameObject.Find("GameScripts") is null) {
            var obj = Instantiate(GameScriptsPrefab);
            obj.name = "GameScripts";
            DontDestroyOnLoad(obj);
        }
    }

    void Update() {
        // toggle cheats
        if (_cheats && Input.GetKeyDown(KeyToggleCheats)) {
            _cheats.localPosition = new(0f, _cheats.localPosition.y != 0f ? 0f : -25f, 0f);
            foreach (Transform child in _cheats) {
                var rb = child.GetComponent<Rigidbody>();
                if (rb) {
                    rb.velocity = new();
                }

                child.localPosition = _cheatLocalPositions[child];
            }
        }
        
        // exit level manually
        if (_exiter && Input.GetKeyDown(KeyLevelExit)) {
            _exiter.Exit();
        }
    }

}
