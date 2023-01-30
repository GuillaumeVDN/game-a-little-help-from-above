using UnityEngine;

public class AutomaticMovementOutput : MovementOutput {

    [SerializeField] private float Increment = 0.001f;

    void Update() {
        Step = Increment;
    }

}
