using UnityEngine;

public class AutomaticMovementOutput : MovementOutput {

    [SerializeField] private float Increment = 0.25f;

    void Update() {
        Step = Increment * Time.deltaTime;
    }

}
