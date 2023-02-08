using UnityEngine;
using Valve.VR;

public class ObjectTranslator : MonoBehaviour {

    [SerializeField] private GameObject ObjectToTranslate;
    [SerializeField] private Transform StartPoint;
    [SerializeField] private Transform EndPoint;
    [SerializeField] private MovementOutput MovementInput;
    [SerializeField] private float Gain = 1;
    [SerializeField] private bool InfiniteMovement = true;
    [SerializeField] private bool WaitForAllAxesToInvertDirection = true;

    private Vector3 _start, _end;
    private float _minX, _maxX, _minY, _maxY, _minZ, _maxZ;
    private float _translateSpeed;
    private float _directionX, _directionY, _directionZ;

    private int _usedAxes;
    private int _waitingToInvertAxes;
    private bool _waitingToInvertX = false;
    private bool _waitingToInvertY = false;
    private bool _waitingToInvertZ = false;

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

        _waitingToInvertAxes = _usedAxes = (int) (Mathf.Abs(_directionX) + Mathf.Abs(_directionY) + Mathf.Abs(_directionZ));
    }

    void Update() {
        float step = MovementInput.Step * _translateSpeed * Gain;
        if (step == 0f) {
            return;
        }

        var current = ObjectToTranslate.transform.position;
        var translation = new Vector3(
            TranslateCoord(current.x, step, ref _minX, ref _maxX, ref _directionX, ref _waitingToInvertX),
            TranslateCoord(current.y, step, ref _minY, ref _maxY, ref _directionY, ref _waitingToInvertY),
            TranslateCoord(current.z, step, ref _minZ, ref _maxZ, ref _directionZ, ref _waitingToInvertZ)
            );

        if (WaitForAllAxesToInvertDirection && _waitingToInvertAxes <= 0) {  // all axes have been inverted, reset that
            _waitingToInvertAxes = _usedAxes;
            _waitingToInvertX = _waitingToInvertY = _waitingToInvertZ = false;
        }

        if (translation != Vector3.zero) {
            ObjectToTranslate.transform.position += translation;
        }
    }

    private float TranslateCoord(float current, float step, ref float min, ref float max, ref float direction, ref bool waitingToInvert) {
        
        // no movement allowed for this coord / waiting to invert other directions
        if (direction == 0f || waitingToInvert) {
            return 0f;
        }

        // no infinite movement allowed and already at extreme
        float offset = step * direction;
        if (!InfiniteMovement && (offset > 0f ? current >= max : current <= min)) {
            return 0f;
        }

        // translate coord and clamp
        float newCoord = Mathf.Clamp(current + offset, min, max);

        // invert movement direction if infinite and all axes are done
        if (InfiniteMovement && (direction > 0f ? current >= max : current <= min)) {
            direction *= -1f;
            waitingToInvert = true;
            --_waitingToInvertAxes;
        }

        return newCoord - current;
    }

}
