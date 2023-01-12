using System;
using System.Linq;
using UnityEngine;

public enum PlayerMovementState {
    GROUNDED, FALLING, JUMPING
}

public class PlayerPCMovement : MonoBehaviour {

    [Header("Velocity")]
    [SerializeField] private float MovingVelocity = 0.9f;
    [SerializeField] private float FallingVelocity = 4f;
    [SerializeField] private float LeapingVelocity = 0.9f;

    [Header("Gravity/jump")]
    [SerializeField] private LayerMask GroundMask;
    [SerializeField] private float StepSmooth = 2f;
    [SerializeField] private float SlopeAngleLimit = 30f;
    [SerializeField] private float JumpHeight = 0.05f;

    [Header("In-air")]
    [SerializeField] private float GravityIntensity = -20f;
    [SerializeField] private float FallingAnimationYTreshold = 0.045f;
    [SerializeField] private float DampenXZSmoothTime = 2f;
    [SerializeField] private float DampenXZSmoothTimeNoInput = 0.4f;

    [Header("References")]
    [SerializeField] private Rigidbody Rigidbody;
    [SerializeField] private CapsuleCollider Collider;
    [SerializeField] private GameObject GroundCollider;
    [SerializeField] private GameObject JumpGroundToleranceCollider;
    [SerializeField] private GameObject[] StepRayUpper;
    [SerializeField] private GameObject[] StepRayLower;
    [SerializeField] private GameObject PlayerModel;
    [SerializeField] private GameObject PlayerModelOutline;
    [SerializeField] private Animator Animator;
    [SerializeField] private Animator OutlineAnimator;

    public PlayerMovementState State { get; private set; }
    public bool IsOnSlope { get; private set; }

    //private DateTime _lastGrounded = DateTime.Now;
    //private DateTime _lastStepped = DateTime.Now;
    private float _lastGroundedY;
    private RaycastHit _slopeHit;
    private float _slopeAngle;
    private float _playerHeight;
    private float _stairsRaycastMaxDistance;
    private Vector3 _velocityXZ = new();
    private Vector3 _velocityXZSlope = new();

    private DateTime _lastJump = DateTime.MinValue;
    private DateTime _lastFallStart = DateTime.MinValue;
    public DateTime LastLanding { get; private set; } = DateTime.MinValue;
    public float VelocityYBeforeLastLanding { get; private set; } = 0f;
    private float _inAirTimer = 0;
    private bool _inAirBecauseJump = false;
    private bool _hadInputAtTimeOfJump = false;
    private Vector3 _jumpDampenVelocity = Vector3.zero;
    private BoxCollider _groundColliderComp;
    private BoxCollider _jumpToleranceGroundColliderComp;
    
    void Start() {
        Rigidbody.freezeRotation = true;
        _groundColliderComp = GroundCollider.GetComponent<BoxCollider>();
        _jumpToleranceGroundColliderComp = JumpGroundToleranceCollider.GetComponent<BoxCollider>();
        _playerHeight = transform.TransformVector(0f, Collider.height, 0f).y;
        _stairsRaycastMaxDistance = _playerHeight * 0.1f;
    }

    void Update() {
        // jump here since FixedUpdate is not called every frame
        if (Input.GetButtonDown("Jump")) {
            // jump because is on the ground
            if (State == PlayerMovementState.GROUNDED) {
                Jump();
            }
            // jump because tolerance of small falling (such as when going down stairs or down a slope)
            else {
                if (!DelaySince(_lastFallStart, 500)) {  // make sure we just only started falling (to avoid falling for a while and then jumping on an object that's not supposed to be ground)
                    int overlapping = Physics.OverlapBox(JumpGroundToleranceCollider.transform.position, _jumpToleranceGroundColliderComp.bounds.extents, JumpGroundToleranceCollider.transform.rotation, GroundMask).Where(x => !x.isTrigger).Count();
                    if (overlapping > 0) {  // make sure there's something below our feet (to avoid jumping mid-air)
                        Jump();
                    }
                }
            }
        }
    }

    private void Jump() {
        State = PlayerMovementState.JUMPING;
        _lastJump = DateTime.Now;
        _inAirBecauseJump = true;
        _hadInputAtTimeOfJump = Input.GetAxis("Vertical") != 0f || Input.GetAxis("Horizontal") != 0f;

        var vel = Rigidbody.velocity;
        vel.y = Mathf.Sqrt(-2f * GravityIntensity * JumpHeight);
        Rigidbody.velocity = vel;
    }

    // ... shared variables used in FixedUpdate() and its subfunctions
    private float __inputAxisZ;
    private float __inputAxisX;
    private bool __hasInputXZ;
    private Vector3 __move;

    void FixedUpdate() {
        __inputAxisZ = Input.GetAxis("Vertical");  // get values for movement on axes
        __inputAxisX = Input.GetAxis("Horizontal");
        __hasInputXZ = __inputAxisZ != 0f || __inputAxisX != 0f;
        __move = new();

        DetectGroundedAndSlope();

        // handle grounded movements
        if (State == PlayerMovementState.GROUNDED) {

            // call various subfunctions for different scenarios (normal, slope, etc.)
            bool movedFromInputs = CalculateVelocityXZFromInputs();
            if (movedFromInputs) {
                if (!HandleSlope()) {
                    HandleSteps();
                }
            }

            // apply velocity after inputs
            Rigidbody.velocity = __move;

            // set idle animation if moved
            Animator.SetBool("IsIdle", !movedFromInputs);
            OutlineAnimator.SetBool("IsIdle", !movedFromInputs);

            // rotate model according to inputs
            if (__hasInputXZ) {
                PlayerModel.transform.rotation = Quaternion.LookRotation(_velocityXZ, Vector3.up);
                PlayerModelOutline.transform.rotation = Quaternion.LookRotation(_velocityXZ, Vector3.up);
            }
        }
        // handle in-air movements
        else {
            DampenVelocityXZAndRotateModel();
            HandleFall();

            //if (DelaySince(_lastGrounded, 50) && DelaySince(_lastStepped, 250)) { // TODO: rework steps
            if (Mathf.Abs(_lastGroundedY - transform.position.y) > FallingAnimationYTreshold) {
                Animator.SetBool("IsFalling", true);
                Animator.SetBool("IsIdle", false);
                Animator.SetBool("IsJumping", false);
                OutlineAnimator.SetBool("IsFalling", true);
                OutlineAnimator.SetBool("IsIdle", false);
                OutlineAnimator.SetBool("IsJumping", false);
            }
        }
    }

    private void DetectGroundedAndSlope() {
        if (DelaySince(_lastJump, 50)) {  // small delay because of our colliding box
            // box overlaps : we're grounded
            int overlapping = Physics.OverlapBox(GroundCollider.transform.position, _groundColliderComp.bounds.extents, GroundCollider.transform.rotation, GroundMask).Where(x => !x.isTrigger).Count();
            if (overlapping > 0) {
                if (State != PlayerMovementState.GROUNDED) {
                    Animator.SetBool("IsFalling", false);
                    Animator.SetBool("IsIdle", true);
                    Animator.SetBool("IsJumping", false);
                    OutlineAnimator.SetBool("IsFalling", false);
                    OutlineAnimator.SetBool("IsIdle", true);
                    OutlineAnimator.SetBool("IsJumping", false);
                    State = PlayerMovementState.GROUNDED;
                    _inAirTimer = 0f;
                    _inAirBecauseJump = false;
                    _hadInputAtTimeOfJump = false;
                    _jumpDampenVelocity = Vector3.zero;  // reset dampening

                    LastLanding = DateTime.Now;
                    VelocityYBeforeLastLanding = Rigidbody.velocity.y;
                }

                _lastGroundedY = transform.position.y;
                //_lastGrounded = DateTime.Now;

                IsOnSlope = Physics.Raycast(transform.position, Vector3.down, out _slopeHit, _playerHeight / 2f) && _slopeHit.normal != Vector3.up;
                _slopeAngle = IsOnSlope ? Vector3.Angle(_slopeHit.normal, Vector3.up) : 0f;
            }
            // not overlap : start falling
            else {
                if (State == PlayerMovementState.GROUNDED) {
                    State = PlayerMovementState.FALLING;
                    _lastFallStart = DateTime.Now;
                }
            }
        }
    }

    private bool CalculateVelocityXZFromInputs() {
        // calculate velocity from inputs
        if (__hasInputXZ) {
            _velocityXZ = new Vector3(__inputAxisX, 0, __inputAxisZ).normalized * MovingVelocity;
            _velocityXZ = transform.rotation * _velocityXZ;  // rotate the whole thing to match transform orientation
            __move = _velocityXZ;
            return true;
        }

        _velocityXZ = new();  // reset our local velocity if not moving, to avoid applying forward movement when jumping from standing still
        return false;
    }

    private bool HandleSlope() {
        /* if is on slope ensure he can only move up if either
             (a) the angle is low enough
             (b) the angle is too high but we're trying to go down */

        if (IsOnSlope) {
            _velocityXZSlope = Vector3.ProjectOnPlane(_velocityXZ, _slopeHit.normal);
            if (_slopeAngle <= SlopeAngleLimit || (transform.position + _velocityXZSlope).y < transform.position.y) {
                __move = _velocityXZSlope;
            } else {
                __move = new();
            }
            return true;
        }
        return false;
    }

    private bool HandleSteps() {
        var raycastDirection = PlayerModel.transform.forward;

        if (StepRayLower.Any(r => Physics.Raycast(r.transform.position, raycastDirection, out RaycastHit hitLower, _stairsRaycastMaxDistance, GroundMask))) {
            if (StepRayUpper.All(r => !Physics.Raycast(r.transform.position, raycastDirection, out RaycastHit hitUpper, _stairsRaycastMaxDistance, GroundMask))) {
                Rigidbody.position -= new Vector3(0f, -StepSmooth * Time.deltaTime, 0f);
                //_lastStepped = DateTime.Now;
                return true;
            }
        }

        /*if (Physics.Raycast(StepRayLower.transform.position, raycastDirection, out RaycastHit hitLower, _stairsRaycastMaxDistance, GroundMask)) {
            if (!Physics.Raycast(StepRayUpper.transform.position, raycastDirection, out RaycastHit hitUpper, _stairsRaycastMaxDistance, GroundMask)) {
                Rigidbody.position -= new Vector3(0f, -StepSmooth * Time.deltaTime, 0f);
                return true;
            }
        }*/

        return false;
    }

    private void DampenVelocityXZAndRotateModel() {
        // has input now and didn't have it at time of jump ? calculate XZ movement
        if (_inAirBecauseJump && !_hadInputAtTimeOfJump && __hasInputXZ) {
            _hadInputAtTimeOfJump = true;
            CalculateVelocityXZFromInputs();
        }

        var smoothTime = __hasInputXZ ? DampenXZSmoothTime : DampenXZSmoothTimeNoInput;
        _velocityXZ = Vector3.SmoothDamp(_velocityXZ, Vector3.zero, ref _jumpDampenVelocity, smoothTime);

        // rotate direction from input and rotate model
        if (__hasInputXZ) {
            var dir = transform.rotation * new Vector3(__inputAxisX, 0, __inputAxisZ).normalized;  // rotate the whole thing to match transform orientation
            _velocityXZ = Vector3.RotateTowards(_velocityXZ, dir, Mathf.Infinity, 0f);

            if (float.IsNaN(_velocityXZ.x)) _velocityXZ.x = 0f;
            if (float.IsNaN(_velocityXZ.y)) _velocityXZ.y = 0f;
            if (float.IsNaN(_velocityXZ.z)) _velocityXZ.z = 0f;

            PlayerModel.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            PlayerModelOutline.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }

        Rigidbody.velocity = new(_velocityXZ.x, Rigidbody.velocity.y, _velocityXZ.z);
    }

    private void HandleFall() {
        _inAirTimer += Time.deltaTime;
        Rigidbody.AddForce(Vector3.down * (_inAirTimer * FallingVelocity));

        if (!_inAirBecauseJump) {
            Rigidbody.AddForce(transform.forward * LeapingVelocity);  // when running from edge, keep going a bit toward that direction
        }
    }

    private void SetAnimation(string animation) {
        if (!Animator.GetCurrentAnimatorStateInfo(0).IsName(animation)) {
            Animator.Play(animation);
            OutlineAnimator.Play(animation);
        }
    }

    public void AddForceY(float y) {
        Rigidbody.AddForce(Vector3.up * y);
    }

    private static bool DelaySince(DateTime date, double delayMillis) {
        return (DateTime.Now - date).TotalMilliseconds >= delayMillis;
    }

    /*
    public IEnumerator KnockbackPlayer(Vector3 direction) {
        KnockbackVector = direction * Time.deltaTime;
        while(!Grounded) {
            yield return null;
        }
        KnockbackVector = Vector3.zero;
    }
    */

}
