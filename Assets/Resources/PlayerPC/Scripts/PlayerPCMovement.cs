using System;
using UnityEngine;

public class PlayerPCMovement : MonoBehaviour {

    /*
     * TODO :
     * - Autoriser la rotation du modèle (XZ) en cours de chute
     * - Collision sur le côté (ex. forbidden blue zone) fait que la vélocité y s'arrête (pas de falling)
     * - Slope (suite du tuto : https://www.youtube.com/watch?v=7Db8dA3Eup8&list=PLD_vBJjpCwJsqpD8QRPNPMfVUpPFLVGg4&index=9)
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

    [Header("References")]
    public Rigidbody Rigidbody;
    public CapsuleCollider Collider;
    public GameObject PlayerModel;
    public GameObject GroundCollider;
    private BoxCollider _groundColliderComp;
    public Animator Animator;

    [Header("Active variables")]
    public bool Grounded;
    public bool Jumping;

    public DateTime LastLanding = DateTime.Now;
    public DateTime LastJump = DateTime.Now;
    private float _inAirTimer = 0;
    private Vector3 _velocityXZ = new();
    private Vector3 _jumpDampenVelocity = Vector3.zero;


    void Start() {
        Rigidbody.freezeRotation = true;
        _groundColliderComp = GroundCollider.GetComponent<BoxCollider>();
    }
    
    void Update() {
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
            float translationZ = Input.GetAxis("Vertical");  // get values for movement on axes
            float translationX = Input.GetAxis("Horizontal");
            bool movingXZ = translationZ != 0f || translationX != 0f;

            if (movingXZ) {
                _velocityXZ = new Vector3(translationX, 0, translationZ).normalized * MoveSpeedXZ;
                _velocityXZ = transform.rotation * _velocityXZ;  // rotate the whole thing to match transform orientation

                mov += _velocityXZ;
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
            var translationZ = Input.GetAxis("Vertical");  // get values for movement on axes
            var translationX = Input.GetAxis("Horizontal");
            bool movingXZ = translationZ != 0f || translationX != 0f;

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
