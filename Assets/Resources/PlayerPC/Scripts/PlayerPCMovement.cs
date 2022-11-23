using System;
using UnityEngine;

public class PlayerPCMovement : MonoBehaviour {

    /*
     * TODO :
     * - Autoriser la rotation du modèle (XZ) en cours de chute
     * - Collision sur le côté (ex. forbidden blue zone) fait que la vélocité y s'arrête (pas de falling)
     * - Slope (suite du tuto : https://www.youtube.com/watch?v=7Db8dA3Eup8&list=PLD_vBJjpCwJsqpD8QRPNPMfVUpPFLVGg4&index=9)
     * - Voir pour les masses etc. (pour pas DEFONCER les objets)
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

                    SetAnimation("Idle");
                }
            }
            Grounded = overlapping.Length > 0;
            Jumping = Jumping && !Grounded;
        }

        // fall
        if (!Grounded && !Jumping) {
            _inAirTimer += Time.deltaTime;
            Rigidbody.AddForce(transform.forward * LeapingVelocity);  // when running from edge, keep going a bit toward that direction
            Rigidbody.AddForce(Vector3.down * (_inAirTimer * FallingVelocity));

            SetAnimation("Falling");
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

        // dampen XZ
        if (!Grounded) {
            _velocityXZ = Vector3.SmoothDamp(_velocityXZ, Vector3.zero, ref _jumpDampenVelocity, DampenSmoothTime, MaxDampenSpeed);

            var mov = Rigidbody.velocity * 1f;
            mov.x = _velocityXZ.x;
            mov.z = _velocityXZ.z;
            Rigidbody.velocity = mov;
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
