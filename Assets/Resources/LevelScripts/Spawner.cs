using UnityEngine;

public class Spawner : MonoBehaviour {
    
    [SerializeField] private GameObject PlayerPrefab;
    [SerializeField] private GameObject SpawnPoint;

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = GameObject.Find("SpawnExit").GetComponent<CheckpointManager>();
        _checkpointManager.CurrentCheckpoint = new(SpawnPoint);

        GameObject player = Instantiate(PlayerPrefab, transform);
        player.name = "PlayerPC";
    }

}
