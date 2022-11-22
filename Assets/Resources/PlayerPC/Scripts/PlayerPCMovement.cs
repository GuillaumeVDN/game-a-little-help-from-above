using System;
using System.Collections;
using UnityEngine;

public class PlayerPCMovement : MonoBehaviour {

    private const float MoveSpeedXZ = 1f;
    private const float Gravity = -5f;
    public const float GravityReset = -1f;
    private const float JumpSpeed = 1.8f;
    private const float SmoothTime = 0.7f;
    private const float MaxDampenSpeed = 3f;

    public CharacterController Controller;
    public Animator Animator;
    public GameObject PlayerModel;

    public Vector3 VelocityXZ { get; private set; }
    public float VelocityY { get; set; }
    public DateTime LastLanding { get; private set; } = DateTime.Now;
    private Vector3 _jumpDampenVelocity = Vector3.zero;

    private Vector3 KnockbackVector;

    void Update() {
        // calculate Y velocity
        if (Controller.isGrounded) {
            // reset gravity when just landed ; otherwise it'll be in huge negatives if fell from far up ; also allows for landing tracking
            if (VelocityY < 0f && VelocityY != GravityReset) {
                VelocityY = GravityReset;
                LastLanding = DateTime.Now;
            }
            // jump key
            if (Input.GetKeyDown(KeyCode.Space)) {
                VelocityY = JumpSpeed;
            }
        } else {
            // apply gravity
            VelocityY += Gravity * Time.deltaTime;
        }

        // calculate XZ velocity
        float translationMultiplier = 1f;

        if (Controller.isGrounded) {
            _jumpDampenVelocity = Vector3.zero;  // reset dampening
        } else {
            VelocityXZ = Vector3.SmoothDamp(VelocityXZ, Vector3.zero, ref _jumpDampenVelocity, SmoothTime, MaxDampenSpeed);
            translationMultiplier = 0.5f;
        }

        float translationZ = Input.GetAxis("Vertical") * MoveSpeedXZ * translationMultiplier;  // get values for movement on axes
        float translationX = Input.GetAxis("Horizontal") * MoveSpeedXZ * translationMultiplier;  // strafe speed is lower than back and forth

        VelocityXZ = new Vector3(translationX, 0, translationZ);
        VelocityXZ = Vector3.ClampMagnitude(VelocityXZ, MoveSpeedXZ);  // clamp speed to max speed
        VelocityXZ = transform.rotation * VelocityXZ;  // rotate the whole thing to match transform orientation

        // move player and rotate model to moving direction
        Controller.Move(new Vector3(VelocityXZ.x, VelocityY, VelocityXZ.z) * Time.deltaTime);
        if (VelocityXZ != Vector3.zero) {
            PlayerModel.transform.rotation = Quaternion.LookRotation(VelocityXZ, Vector3.up);
        }

        // play correct animation
        var animation = "Idle";
        if (!Controller.isGrounded) {
            if (VelocityY > 0f) {
                animation = "Jumping";
            } else if (VelocityY < 0f) {
                animation = "Jumping";  // "Falling";
            }
        } else if (VelocityXZ != Vector3.zero) {
            animation = "MovingForward";
        }
        if (!Animator.GetCurrentAnimatorStateInfo(0).IsName(animation)) {
            Animator.Play(animation);
        }
    }

    /*
    public IEnumerator KnockbackPlayer(Vector3 direction) {
        KnockbackVector = direction * Time.deltaTime;
        while(!Controller.isGrounded) {
            yield return null;
        }
        KnockbackVector = Vector3.zero;
    }
    */
}
