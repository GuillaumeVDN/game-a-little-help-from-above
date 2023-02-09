using UnityEngine;

[System.Serializable]
public class CheckpointData {

    [SerializeField] public Transform Point;
    [SerializeField] public Transform FlagPoint;
    [SerializeField] public CheckpointType Type = CheckpointType.PLATFORM;
    [SerializeField] public GameObject[] RemoveObjectsOnActivate = new GameObject[0];
    [SerializeField] public MonoBehaviour[] EnableScriptsOnActivate = new MonoBehaviour[0];
    [SerializeField] public MonoBehaviour[] DisableScriptsOnActivate = new MonoBehaviour[0];
    [SerializeField] public EffectList EffectsOnActivate;

    public override string ToString() {
        return "(" + Type + ", " + Point.position + ")";
    }

}

public enum CheckpointType {
    PUZZLE,
    PLATFORM
}
