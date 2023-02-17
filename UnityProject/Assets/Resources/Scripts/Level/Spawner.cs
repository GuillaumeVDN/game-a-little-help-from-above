using UnityEngine;

public class Spawner : MonoBehaviour {
    
    [SerializeField] private GameObject PlayerPrefab;
    [SerializeField] private Transform SpawnPoint;
    [field: SerializeField] private CheckpointData InitialCheckpoint;

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = FindObjectOfType<CheckpointManager>();
        _checkpointManager.SetCurrentCheckpoint(InitialCheckpoint, true);

        GameObject player = Instantiate(PlayerPrefab, SpawnPoint.position, SpawnPoint.rotation);
        player.name = "PlayerPC";
        player.GetComponent<PlayerPCCamera>().SetRotation(SpawnPoint.rotation);  // set proper rotation for model and camera
    }

}
