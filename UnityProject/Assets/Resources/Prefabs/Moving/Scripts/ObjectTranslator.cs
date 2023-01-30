using System;
using UnityEngine;

public class ObjectTranslator : MonoBehaviour {

    [SerializeField] private GameObject ObjectToTranslate;
    [SerializeField] private Transform StartPoint;
    [SerializeField] private Transform EndPoint;
    [SerializeField] private MovementOutput MovementInput;
    [SerializeField] private float Gain = 1;
    [SerializeField] private bool InfiniteMovement = true;

    private Vector3 _start, _end;
    private float _minX, _maxX, _minY, _maxY, _minZ, _maxZ;
    private float _translateSpeed;
    private float _directionX;
    private float _directionY;
    private float _directionZ;

    void Start() {
        _start = StartPoint.position;
        _end = EndPoint.position;
        _minX = Mathf.Min(_start.x, _end.x);
        _minY = Mathf.Min(_start.y, _end.y);
        _minZ = Mathf.Min(_start.z, _end.z);
        _maxX = Mathf.Max(_start.x, _end.x);
        _maxY = Mathf.Max(_start.y, _end.y);
        _maxZ = Mathf.Max(_start.z, _end.z);
        _translateSpeed = Vector3.Distance(StartPoint.position, EndPoint.position);
        _directionX = _start.x == _end.x ? 0f : _start.x < _end.x ? 1f : -1f;
        _directionY = _start.y == _end.y ? 0f : _start.y < _end.y ? 1f : -1f;
        _directionZ = _start.z == _end.z ? 0f : _start.z < _end.z ? 1f : -1f;
    }

    void Update() {
        float step = MovementInput.Step * _translateSpeed * Gain;
        var current = ObjectToTranslate.transform.position;
        var translation = new Vector3(
            TranslateCoord(current.x, step, ref _minX, ref _maxX, ref _directionX),
            TranslateCoord(current.y, step, ref _minY, ref _maxY, ref _directionY),
            TranslateCoord(current.z, step, ref _minZ, ref _maxZ, ref _directionZ)
            );
        if (translation != Vector3.zero) {
            ObjectToTranslate.transform.position += translation;
        }
    }

    private float TranslateCoord(float current, float step, ref float min, ref float max, ref float direction) {
        // no movement allowed for this coord
        if (direction == 0f) {
            return 0f;
        }

        // no infinite movement allowed and already at extreme
        if (!InfiniteMovement && (direction > 0f ? current >= min : current <= max)) {
            return 0f;
        }

        // translate coord and maybe invert movement direction if infinite
        float newCoord = Mathf.Clamp(current + step * direction, min, max);
        if (InfiniteMovement && (direction > 0f ? current >= max : current <= min)) {
            direction *= -1f;
        }

        return newCoord - current;
    }

}
