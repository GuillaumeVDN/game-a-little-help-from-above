using UnityEngine;

[System.Serializable]
public class CheckpointData {

    [SerializeField] public Transform Point;
    [SerializeField] public Transform FlagPoint;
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
