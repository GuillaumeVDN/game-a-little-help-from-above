using UnityEngine;

public class Spawner : MonoBehaviour {
    
    [SerializeField] private GameObject PlayerPrefab;
    [SerializeField] private Transform SpawnPoint;
    [field: SerializeField] private Checkpoint InitialCheckpoint;

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = GameObject.Find("SpawnExit").GetComponent<CheckpointManager>();
        _checkpointManager.CurrentCheckpoint = InitialCheckpoint;

        GameObject player = Instantiate(PlayerPrefab, transform);
        player.name = "PlayerPC";
    }

}
