using System;
using UnityEngine;

public class ForbiddenZoneBlueColorChange : MonoBehaviour {

    [SerializeField] private float ColorChangeDistance = 1f;
    [SerializeField] private float ColorRadius = 1f;

    private Renderer _renderer;
    private Collider _collider;
    private Renderer _playerPC;

    void Start() {
        _renderer = GetComponentInChildren<MeshRenderer>();
        _collider = GetComponentInChildren<BoxCollider>();
        _renderer.material.SetVector("_HitPoint2", new Vector4(Single.PositiveInfinity, Single.PositiveInfinity, Single.PositiveInfinity, Single.PositiveInfinity));
    }

    void Update() {
        if (!_playerPC) {
            _playerPC = GameObject.Find("PlayerPC")?.GetComponentInChildren<Renderer>();
            if (!_playerPC) return;  // not spawned yet
        }

        float distance = Vector3.Distance(_collider.ClosestPoint(_playerPC.bounds.center), _playerPC.bounds.center);
        if (distance < ColorChangeDistance) {
            _renderer.material.SetVector("_HitPoint", _collider.ClosestPoint(_playerPC.bounds.center));
            _renderer.material.SetFloat("_ColorRadius", Mathf.Lerp(0, ColorRadius, 1 - (distance/ColorChangeDistance)) );
        } else {
            _renderer.material.SetVector("_HitPoint", new Vector4(Single.PositiveInfinity, Single.PositiveInfinity, Single.PositiveInfinity, Single.PositiveInfinity));
        }
    }

}
