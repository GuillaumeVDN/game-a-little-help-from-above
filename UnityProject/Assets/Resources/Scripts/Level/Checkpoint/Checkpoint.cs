using UnityEngine;

[System.Serializable]
public class Checkpoint {

    [SerializeField] public Transform Point;
    [SerializeField] public CheckpointType Type = CheckpointType.PLATFORM;
    [SerializeField] public GameObject[] RemoveObjectsOnActivate = new GameObject[0];

    public override string ToString() {
        return "(" + Type + ", " + Point.position + ")";
    }

}

public enum CheckpointType {
    PUZZLE,
    PLATFORM
}
