using UnityEngine;

public class Checkpoint : MonoBehaviour {

    [SerializeField] private CheckpointData Data;
    [SerializeField] private GameObject FlagPrefab;

    private CheckpointManager _checkpointManager;
    private Transform _flag;

    void Start() {
        _checkpointManager = FindObjectOfType<CheckpointManager>();

        // spawn flag pole
        if (Data.Type == CheckpointType.PUZZLE && Data.FlagPoint) {
            _flag = Instantiate(FlagPrefab, Data.FlagPoint).transform;
        }
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            _checkpointManager.SetCurrentCheckpoint(Data);

            // make flag visible
            if (_flag) {
                var flagRenderer = _flag.Find("Flag").GetComponent<Renderer>();
                if (flagRenderer) {
                    flagRenderer.enabled = true;
                }
            }
        }
    }

}
