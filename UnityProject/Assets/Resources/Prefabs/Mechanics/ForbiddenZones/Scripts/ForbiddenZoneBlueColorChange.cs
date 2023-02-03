using UnityEngine;

public class ForbiddenZoneBlueColorChange : MonoBehaviour {

    [SerializeField] private Material Transparent;
    [SerializeField] private Material Color;
    [SerializeField] private float ColorChangeDistance = 0.5f;

    private Renderer _renderer;
    private Collider _collider;
    private Transform _playerPC;

    void Start() {
        _renderer = GetComponentInChildren<MeshRenderer>();
        _collider = GetComponentInChildren<BoxCollider>();
    }

    void Update() {
        if (!_playerPC) {
            _playerPC = GameObject.Find("PlayerPC")?.transform;
            if (!_playerPC) return;  // not spawned yet
        }

        float distance = Vector3.Distance(_collider.ClosestPoint(_playerPC.position), _playerPC.position);
        if (distance < ColorChangeDistance) {
            _renderer.material.Lerp(Color, Transparent, distance / ColorChangeDistance);
        }
    }

}
