using UnityEngine;

[System.Serializable]
public class Checkpoint {

    [field: SerializeField] public Transform Point { get; set; }
    [field: SerializeField] public bool AlreadyActivated { get; set; } = false;

}
