using System;
using UnityEngine;

public class PlayerPCMovement : MonoBehaviour {

    /*
     * TODO :
     * - Collision sur le côté (ex. forbidden blue zone) fait que la vélocité y s'arrête (pas de falling)
     * - Slope (suite du tuto : https://www.youtube.com/watch?v=7Db8dA3Eup8&list=PLD_vBJjpCwJsqpD8QRPNPMfVUpPFLVGg4&index=9)
     * - Refactor en sous-fonctions pour propreté
     * - Voir pour les masses etc. (pour pas DEFONCER les objets)
     * - Parfois le rectangle de box collision réapparaît (supprimer le mesh renderer entièrement maintenant que c'est fonctionnel)
     */

    [Header("Settings")]
    public float MoveSpeedXZ = 1f;
    public float FallingVelocity = 0.3f;
    public float LeapingVelocity = 1f;
    public LayerMask GroundMask;
    public float GravityIntensity = -15f;
    public float JumpHeight = 0.3f;
    public float MaxDampenSpeed = 3f;
    public float DampenSmoothTime = 0.7f;
    public float StepHeight = 0.3f;
    public float StepSmooth = 2f;

    [Header("References")]
    public Rigidbody Rigidbody;
    public CapsuleCollider Collider;
    public GameObject PlayerModel;
    public GameObject GroundCollider;
    private BoxCollider _groundColliderComp;
    public GameObject StepRayUpper;
    public GameObject StepRayLower;
    public Animator Animator;

    [Header("Active variables")]
    public bool Grounded;
    public bool Jumping;
    public DateTime LastLanding = DateTime.Now;
    public DateTime LastJump = DateTime.Now;

    private float _inAirTimer = 0;
    private Vector3 _velocityXZ = new();
    private Vector3 _velocityXZSlope = new();
    private Vector3 _jumpDampenVelocity = Vector3.zero;
    private RaycastHit _slopeHit;
    private float _playerHeight;
    private float _stairsRaycastMaxDistance;
    

    void Start() {
        Rigidbody.freezeRotation = true;
        _groundColliderComp = GroundCollider.GetComponent<BoxCollider>();
        _playerHeight = transform.TransformVector(0f, Collider.height, 0f).y;
        _stairsRaycastMaxDistance = _playerHeight * 0.1f;
    }
    
    void Update() {
        float translationZ = Input.GetAxis("Vertical");  // get values for movement on axes
        float translationX = Input.GetAxis("Horizontal");
        bool movingXZ = translationZ != 0f || translationX != 0f;

        // detect grounded
        if ((DateTime.Now - LastJump).TotalMilliseconds >= 200) {  // small delay because of our colliding box
            var overlapping = Physics.OverlapBox(GroundCollider.transform.position, _groundColliderComp.bounds.extents, GroundCollider.transform.rotation, GroundMask);
            if (overlapping.Length > 0) {
                if (!Grounded) {
                    LastLanding = DateTime.Now;
                    _inAirTimer = 0f;
                    _jumpDampenVelocity = Vector3.zero;  // reset dampening

                    SetAnimation("Idle");
                }
            }
            Grounded = overlapping.Length > 0;
            Jumping = Jumping && !Grounded;
        }

        // move + jump
        if (Grounded) {
            Vector3 mov = new();

            // xz velocity
            if (movingXZ) {
                _velocityXZ = new Vector3(translationX, 0, translationZ).normalized * MoveSpeedXZ;
                _velocityXZ = transform.rotation * _velocityXZ;  // rotate the whole thing to match transform orientation

                mov = _velocityXZ;
            } else {
                _velocityXZ = new();  // reset our local velocity if not moving, to avoid applying forward movement when jumping from standing still
            }

            // jump
            if (Input.GetKeyDown(KeyCode.Space)) {
                Grounded = false;
                Jumping = true;
                LastJump = DateTime.Now;
                mov.y = Mathf.Sqrt(-2f * GravityIntensity * JumpHeight);
            }
            // handle slopes on ground
            else if (IsOnSlope()) {
                _velocityXZSlope = Vector3.ProjectOnPlane(_velocityXZ, _slopeHit.normal);
                mov = _velocityXZSlope;
            }
            // handle steps on ground
            else if (movingXZ) {
                StepClimb();
            }

            // apply velocity
            Rigidbody.velocity = mov;

            // rotate model to moving direction and set animation
            SetAnimation(Jumping ? "Jumping" : (movingXZ ? "MovingForward" : "Idle"));
            if (movingXZ) {
                PlayerModel.transform.rotation = Quaternion.LookRotation(_velocityXZ, Vector3.up);
            }
        }

        // in air : dampen XZ + rotate
        if (!Grounded) {
            // dampen XZ
            _velocityXZ = Vector3.SmoothDamp(_velocityXZ, Vector3.zero, ref _jumpDampenVelocity, DampenSmoothTime, MaxDampenSpeed);

            // rotate model rotation from XZ
            if (movingXZ) {
                var dir = transform.rotation * new Vector3(translationX, 0, translationZ);  // rotate the whole thing to match transform orientation
                _velocityXZ = Vector3.RotateTowards(_velocityXZ, dir, Mathf.Infinity, Mathf.Infinity);
                
                if (float.IsNaN(_velocityXZ.x)) _velocityXZ.x = 0f;
                if (float.IsNaN(_velocityXZ.y)) _velocityXZ.y = 0f;
                if (float.IsNaN(_velocityXZ.z)) _velocityXZ.z = 0f;

                if (_velocityXZ != Vector3.zero) {
                    PlayerModel.transform.rotation = Quaternion.LookRotation(_velocityXZ, Vector3.up);
                }
            }

            // re-apply velocity with new values
            Rigidbody.velocity = new(_velocityXZ.x, Rigidbody.velocity.y, _velocityXZ.z);
        }

        // fall
        if (!Grounded && !Jumping) {
            _inAirTimer += Time.deltaTime;
            Rigidbody.AddForce(transform.forward * LeapingVelocity);  // when running from edge, keep going a bit toward that direction
            Rigidbody.AddForce(Vector3.down * (_inAirTimer * FallingVelocity));

            SetAnimation("Falling");
        }
    }

    private void SetAnimation(string animation) {
        if (!Animator.GetCurrentAnimatorStateInfo(0).IsName(animation)) {
            Animator.Play(animation);
        }
    }

    private bool IsOnSlope() {
        if (Physics.Raycast(transform.position, Vector3.down, out _slopeHit, _playerHeight / 2f)) {
            if (_slopeHit.normal != Vector3.up) {
                return true;
            }
        }
        return false;
    }

    /* Adapted from https://github.com/DawnsCrowGames/Unity-Rigidbody_Step_Up_Stairs_Tutorial/blob/main/StairClimb.cs */
    private void StepClimb() {
        var raycastDirection = PlayerModel.transform.forward;

        if (Physics.Raycast(StepRayLower.transform.position, raycastDirection, out RaycastHit hitLower, _stairsRaycastMaxDistance, GroundMask)) {
            if (!Physics.Raycast(StepRayUpper.transform.position, raycastDirection, out RaycastHit hitUpper, _stairsRaycastMaxDistance, GroundMask)) {
                Rigidbody.position -= new Vector3(0f, -StepSmooth * Time.deltaTime, 0f);
            }
        }

        /*RaycastHit hitLower45;
        if (Physics.Raycast(StepRayLower.transform.position, transform.TransformDirection(1.5f, 0, 1), out hitLower45, 0.1f)) {

            RaycastHit hitUpper45;
            if (!Physics.Raycast(StepRayUpper.transform.position, transform.TransformDirection(1.5f, 0, 1), out hitUpper45, 0.2f)) {
                Rigidbody.position -= new Vector3(0f, -StepSmooth * Time.deltaTime, 0f);
            }
        }

        RaycastHit hitLowerMinus45;
        if (Physics.Raycast(StepRayLower.transform.position, transform.TransformDirection(-1.5f, 0, 1), out hitLowerMinus45, 0.1f)) {

            RaycastHit hitUpperMinus45;
            if (!Physics.Raycast(StepRayUpper.transform.position, transform.TransformDirection(-1.5f, 0, 1), out hitUpperMinus45, 0.2f)) {
                Rigidbody.position -= new Vector3(0f, -StepSmooth * Time.deltaTime, 0f);
            }
        }*/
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
