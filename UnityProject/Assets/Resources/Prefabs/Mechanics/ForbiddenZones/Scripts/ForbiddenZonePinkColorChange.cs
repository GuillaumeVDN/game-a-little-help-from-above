using System;
using UnityEngine;

public class ForbiddenZonePinkColorChange : MonoBehaviour {
    
    [SerializeField] private float ColorChangeDistance = 1f;
    [SerializeField] private float ColorRadius = 1f;

    private Renderer _renderer;
    private Collider _collider;
    private Renderer _leftHand;
    private Renderer _rightHand;

    void Start() {
        _renderer = GetComponentInChildren<MeshRenderer>();
        _collider = GetComponentInChildren<BoxCollider>();
        _leftHand = GameObject.Find("LeftHand")?.GetComponentInChildren<Renderer>();
        _rightHand = GameObject.Find("RightHand")?.GetComponentInChildren<Renderer>();
    }

    void Update() {
        if (_leftHand && _rightHand) {  // when debugging with no VR player

            float leftDistance = Vector3.Distance(_collider.ClosestPoint(_leftHand.bounds.center), _leftHand.bounds.center);
            if (leftDistance < ColorChangeDistance) {
                _renderer.material.SetVector("_HitPoint", _collider.ClosestPoint(_leftHand.bounds.center));
                _renderer.material.SetFloat("_ColorRadius", Mathf.Lerp(0, ColorRadius, 1 - (leftDistance/ColorChangeDistance)) );
            }
            else {
                _renderer.material.SetVector("_HitPoint", new Vector4(Single.PositiveInfinity, Single.PositiveInfinity, Single.PositiveInfinity, Single.PositiveInfinity));
            }

            float rightDistance = Vector3.Distance(_collider.ClosestPoint(_rightHand.bounds.center), _rightHand.bounds.center);
            if (rightDistance < ColorChangeDistance) {
                _renderer.material.SetVector("_HitPoint2", _collider.ClosestPoint(_rightHand.bounds.center));
                _renderer.material.SetFloat("_ColorRadius2", Mathf.Lerp(0, ColorRadius, 1 - (rightDistance/ColorChangeDistance)) );
            } else {
                _renderer.material.SetVector("_HitPoint2", new Vector4(Single.PositiveInfinity, Single.PositiveInfinity, Single.PositiveInfinity, Single.PositiveInfinity));
            }
        } else {
            _leftHand = GameObject.Find("LeftHand")?.GetComponentInChildren<Renderer>();
            _rightHand = GameObject.Find("RightHand")?.GetComponentInChildren<Renderer>();
        }
    }

}
