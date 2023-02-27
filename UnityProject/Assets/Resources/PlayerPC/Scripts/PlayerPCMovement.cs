using UnityEngine;
using System.Collections.Generic;

public enum PlayerMovementState {
    GROUNDED,
    IN_AIR,
    IN_AIR_JUMPING,  // when in air but just pressed the jump button and falling did not begin yet
}

public enum InAirReason {
    JUMPING,  // when pressing the jump button
    HOVERING,  // when walking up and losing contact with ground
    FALLING,  // when walking off an edge, for instance
}

public class PlayerPCMovement : MonoBehaviour {

    [Header("Speed")]
    [SerializeField] private float MovingVelocity = 0.9f;
    [SerializeField] private float FallingVelocity = 4f;
    [SerializeField] private float LeapingVelocity = 0.9f;
    [SerializeField] private float JumpHeight = 0.05f;

    [Header("On ground")]
    [SerializeField] private LayerMask GroundMask;
    [SerializeField] private float SlopeAngleLimit = 30f;

    [Header("In-air")]
    [SerializeField] private float GravityIntensity = -20f;
    [SerializeField] private float FallingAnimationYTreshold = 0.045f;
    [SerializeField] private float DampenXZSmoothTime = 2f;
    [SerializeField] private float DampenXZSmoothTimeNoInput = 0.4f;

    [Header("References/misc")]
    [SerializeField] private Rigidbody Rigidbody;
    [SerializeField] private Transform GroundRaycastStart;
    [SerializeField] private Transform GroundRaycastStartRadius;
    [SerializeField] private Transform GroundRaycastLimit;
    [SerializeField] private GameObject PlayerModel;
    [SerializeField] private GameObject PlayerModelOutline;
    [SerializeField] private Animator Animator;
    [SerializeField] private Animator OutlineAnimator;
    [SerializeField] private bool Log;

    private float GroundRaycastRadius;
    private float GroundRaycastMaxDistance;
    
    public PlayerMovementState State { get; private set; }
    //public List<string> MustFixToGroundHitYForGround { get; } = new(5);
    
    private RaycastHit _groundHit;
    private bool _isOnSlope;
    private float _slopeAngle;
    private bool _slopeIgnoreLimit;
    private float _lastY;
    private float _lastGroundedY;
    private string _lastGroundName;
    
    private float _inAirTimer;
    private int _inAirTicks;
    private InAirReason _inAirReason;
    private bool _hadInputAtTimeOfJump;
    private Vector3 _jumpDampenVelocity = Vector3.zero;

    private Vector3 _velocityXZ;
    private Vector3 _velocityXZSlope;

    private void Start() {
        GroundRaycastRadius = Vector3.Distance(GroundRaycastStart.position, GroundRaycastStartRadius.position);
        GroundRaycastMaxDistance = GroundRaycastStart.position.y - GroundRaycastLimit.position.y;
        
        Rigidbody.freezeRotation = true;
    }

    private void Update() {
        // jump here since FixedUpdate is not called every frame
        if (Input.GetButtonDown("Jump") && State == PlayerMovementState.GROUNDED && (!_isOnSlope || _slopeAngle <= SlopeAngleLimit))
            Jump();
    }

    private void Jump() {
        State = PlayerMovementState.IN_AIR_JUMPING;
        _inAirReason = InAirReason.JUMPING;
        _hadInputAtTimeOfJump = Input.GetAxis("Vertical") != 0f || Input.GetAxis("Horizontal") != 0f;
        _lastY = transform.position.y;

        var vel = Rigidbody.velocity;
        vel.y = Mathf.Sqrt(-2f * GravityIntensity * JumpHeight);
        Rigidbody.velocity = vel;
    }

    // ... shared variables used in FixedUpdate() and its subfunctions
    private float __inputAxisZ;
    private float __inputAxisX;
    private bool __hasInputXZ;
    private float __diffY;
    private Vector3 __move;

    void FixedUpdate() {
        __inputAxisZ = Input.GetAxis("Vertical");  // get values for movement on axes
        __inputAxisX = Input.GetAxis("Horizontal");
        __hasInputXZ = __inputAxisZ != 0f || __inputAxisX != 0f;
        __diffY = transform.position.y - _lastY;
        __move = new();

        DetectGroundedAndSlope();

        // handle grounded movements
        if (State == PlayerMovementState.GROUNDED) {
            var movedFromInputs = CalculateVelocityXZFromInputs();
            if (movedFromInputs)
                HandleSlope();

            // apply velocity after inputs
            Rigidbody.velocity = __move;

            // set correct animation and rotate model according to inputs
            SetAnimationBool("IsIdle", !movedFromInputs);
            if (__hasInputXZ) {
                PlayerModel.transform.rotation = Quaternion.LookRotation(_velocityXZ, Vector3.up);
                PlayerModelOutline.transform.rotation = Quaternion.LookRotation(_velocityXZ, Vector3.up);
            }
        }
        // handle in-air movements
        else {
            UpdateAirStatus();
            
            HandleHovering();
            HandleFall();
            DampenVelocityXZAndRotateModel();

            // set falling animation if above treshold
            if (Mathf.Abs(_lastGroundedY - transform.position.y) > FallingAnimationYTreshold) {
                SetAnimationBools(false, false, true);
            }
        }
        
        _lastY = transform.position.y;
        
        // debug
        if (Log) {
            Debug.LogWarning("------ MOVEMENT LOG");
            Debug.Log("State : " + State);
            if (_groundHit.collider) {
                Debug.Log("Ground/slope : " + _groundHit.collider.name + " and normal is " + _groundHit.normal + ", " + _isOnSlope + " " + _slopeAngle + "°");
                Debug.DrawRay(_groundHit.point, Vector3.up, Color.blue);
                Debug.DrawRay(_groundHit.point, _groundHit.normal, Color.red);
            }
            if (State != PlayerMovementState.GROUNDED) {
                Debug.Log("In air : " + _inAirReason + " for " + _inAirTicks + " ticks");
            }
        }
    }

    private void DetectGroundedAndSlope() {
        if (State == PlayerMovementState.IN_AIR_JUMPING)
            return;  // state will be changed to IN_AIR eventually when the y will start going down ; it's useless to check for ground when y is increasing after jump
        
        // raycast down to detect ground
        if (SphereCastGround()) {
            var pos = transform.position;
            _lastGroundedY = pos.y;
            
            // detect slope
            _isOnSlope = _groundHit.normal != Vector3.up;
            _slopeAngle = !_isOnSlope ? 0f : Vector3.Angle(Vector3.up, _groundHit.normal);
            _slopeIgnoreLimit = _groundHit.collider.GetComponent<IgnorePCSlopeLimit>();
            
            // newly grounded : set state and animation
            var wasGrounded = State == PlayerMovementState.GROUNDED;
            if (!wasGrounded) {
                State = PlayerMovementState.GROUNDED;
                _inAirTimer = 0f;
                _inAirTicks = 0;
                _hadInputAtTimeOfJump = false;
                _jumpDampenVelocity = Vector3.zero;  // reset dampening
                
                SetAnimationBools(true, false, false);
            }
            
            // set player Y to match new ground if hit (new) ground (raycast could detect something a bit below the feet) OR if forced by external script
            var groundName = _groundHit.collider.name;
            if (!wasGrounded || groundName != _lastGroundName) {
                pos.y = _groundHit.point.y;
                transform.position = pos;
            }
            _lastGroundName = groundName;
        }
        // no raycast hit : we're in-air
        else {
            if (State == PlayerMovementState.GROUNDED) {
                State = PlayerMovementState.IN_AIR;
                _inAirReason = __diffY > 0f ? InAirReason.HOVERING : InAirReason.FALLING;
            }
        }
    }

    public void RedetecteGroundedHitAndFixToGroundHitYIfNeeded(string forGround) {
        if (SphereCastGround() && forGround == _groundHit.collider.name) {
            var pos = transform.position;
            pos.y = _groundHit.point.y;
            transform.position = pos;
            
            _lastY = pos.y;
            _lastGroundedY = _lastY;
        }
    }
    
    private bool SphereCastGround() => 
        Physics.SphereCast(GroundRaycastStart.transform.position, GroundRaycastRadius, Vector3.down, out _groundHit,
            GroundRaycastMaxDistance - GroundRaycastRadius /* so that the sphere edge will hit the floor, not its center */,GroundMask, QueryTriggerInteraction.Ignore);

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

    private void HandleSlope() {
        if (_isOnSlope) {
            _velocityXZSlope = Vector3.ProjectOnPlane(_velocityXZ, _groundHit.normal);
            __move = _slopeAngle <= SlopeAngleLimit  // angle is low enough
                     || _slopeIgnoreLimit  // angle is too high but hit ground is allowed to ignore slope limit
                     || _velocityXZSlope.y < 0f  // angle is too high but we're going down
                ? _velocityXZSlope
                : new();
        }
    }

    private void DampenVelocityXZAndRotateModel() {
        
        // has input now and didn't have it at time of jump ? calculate XZ movement
        if (_inAirReason == InAirReason.JUMPING && !_hadInputAtTimeOfJump && __hasInputXZ) {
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

    private void UpdateAirStatus() {
        _inAirTimer += Time.deltaTime;
        ++_inAirTicks;
        
        if (State == PlayerMovementState.IN_AIR_JUMPING && __diffY < 0f)  // switch status from JUMPING to FALLING when no longer gaining Y
            State = PlayerMovementState.IN_AIR;
    }

    private void HandleHovering() {
        // completely reset y velocity if we're hovering, or change status to falling if it's been too long
        if (_inAirReason == InAirReason.HOVERING) {
            if (_inAirTicks >= 30)
                _inAirReason = InAirReason.FALLING;
            else {
                var velocity = Rigidbody.velocity;
                velocity.y = 0f;
                Rigidbody.velocity = velocity;
            }
        }
    }

    private void HandleFall() {
        Rigidbody.AddForce(Vector3.down * (_inAirTimer * FallingVelocity));
        if (_inAirReason == InAirReason.FALLING && _inAirTicks <= 1)
            Rigidbody.AddForce(transform.forward * LeapingVelocity);  // when running from edge, keep going a bit toward that direction
    }

    private void SetAnimationBools(bool isIdle, bool isJumping, bool isFalling) {
        SetAnimationBool("IsIdle", isIdle);
        SetAnimationBool("IsJumping", isJumping);
        SetAnimationBool("IsFalling", isFalling);
    }

    private void SetAnimationBool(string animationName, bool value) {
        Animator.SetBool(animationName, value);
        OutlineAnimator.SetBool(animationName, value);
    }
    
}
