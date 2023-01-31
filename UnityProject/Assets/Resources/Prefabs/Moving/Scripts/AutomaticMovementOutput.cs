using UnityEngine;

public class AutomaticMovementOutput : MovementOutput {

    [SerializeField] private float Increment = 0.0005f;

    void Update() {
        Step = Increment;
    }

}
