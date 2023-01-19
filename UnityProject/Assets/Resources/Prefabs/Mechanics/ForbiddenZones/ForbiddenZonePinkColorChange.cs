using UnityEngine;

public class ForbiddenZonePinkColorChange : MonoBehaviour {

    [SerializeField] private Material Transparent;
    [SerializeField] private Material Color;
    [SerializeField] private float ColorChangeDistance = 0.5f;

    private Renderer _renderer;
    private Collider _collider;
    private Transform _leftHand;
    private Transform _rightHand;

    void Start() {
        _renderer = GetComponentInChildren<MeshRenderer>();
        _collider = GetComponentInChildren<BoxCollider>();
        _leftHand = GameObject.Find("LeftHand")?.transform;
        _rightHand = GameObject.Find("RightHand")?.transform;
    }

    void Update() {
        if (_leftHand && _rightHand) {  // when debugging with no VR player
            float distance = Mathf.Min(
                Vector3.Distance(_collider.ClosestPoint(_leftHand.position), _leftHand.position),
                Vector3.Distance(_collider.ClosestPoint(_rightHand.position), _rightHand.position)
                );
            if (distance < ColorChangeDistance) {
                _renderer.material.Lerp(Color, Transparent, distance / ColorChangeDistance);
            }
        }
    }

}
