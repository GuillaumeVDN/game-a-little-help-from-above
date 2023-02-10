using UnityEngine;

public class DevKeys : MonoBehaviour {

    [SerializeField] private KeyCode KeyToggleCheats = KeyCode.Return;

    private Transform _cheats;

    void Start() {
        _cheats = GameObject.Find("Cheats")?.transform;
    }

    void Update() {
        // toggle cheats
        if (_cheats && Input.GetKeyDown(KeyToggleCheats)) {
            _cheats.localPosition = new(0f, _cheats.localPosition.y != 0f ? 0f : -25f, 0f);
        }
    }

}
