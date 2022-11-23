using UnityEngine;

public class Spawner : MonoBehaviour {
    
    public GameObject PlayerPrefab;
    public GameObject SpawnPoint;

    private CheckpointManager CheckpointManager;

    void Start() {
        CheckpointManager = GameObject.Find("SpawnExit").GetComponent<CheckpointManager>();
        CheckpointManager.CurrentCheckpoint = new(SpawnPoint);

        GameObject player = Instantiate(PlayerPrefab, transform);
        player.name = "PlayerPC";
    }

}
