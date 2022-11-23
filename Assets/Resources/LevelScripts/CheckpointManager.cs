using UnityEngine;

[System.Serializable]
public struct Checkpoint {

    public GameObject Point;
    public bool AlreadyActivated;

    public Checkpoint(GameObject point) {
        Point = point;
        AlreadyActivated = false;
    }

}

public class CheckpointManager : MonoBehaviour {

    public Checkpoint CurrentCheckpoint;

}
