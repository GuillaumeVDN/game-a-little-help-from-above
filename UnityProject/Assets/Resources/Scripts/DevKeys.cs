using System.Collections.Generic;
using UnityEngine;

public class DevKeys : MonoBehaviour {

    [SerializeField] private KeyCode KeyLevelExit = KeyCode.Backspace;
    [SerializeField] private KeyCode KeyToggleCheats = KeyCode.Return;

    private Transform _cheats;
    private Dictionary<Transform, Vector3> _cheatLocalPositions = new();
    private Exiter _exiter;

    void Start() {
        _cheats = GameObject.Find("Cheats")?.transform;
        if (_cheats) {
            foreach (Transform child in _cheats) {
                _cheatLocalPositions.Add(child, child.localPosition);
            }
        }
        _exiter = FindObjectOfType<Exiter>();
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
        
        // exit
        if (_exiter && Input.GetKeyDown(KeyLevelExit)) {
            _exiter.Exit();
        }
    }

}
