using UnityEngine;

public class ObjectTranslator : MonoBehaviour {

    [SerializeField] private GameObject ObjectToTranslate;
    [SerializeField] private Transform StartPoint;
    [SerializeField] private Transform EndPoint;
    [SerializeField] private MovementOutput MovementInput;
    [SerializeField] private float Gain = 1;
    [SerializeField] private bool InfiniteMovement = true;
    [SerializeField] private bool PositiveMovement = true;

    private Vector3 _startPosition;
    private Vector3 _endPosition;
    private float _translateSpeed;
    private float _directionMultiplierX = 1f;
    private float _directionMultiplierY = 1f;
    private float _directionMultiplierZ = 1f;
    private float _absoluteDirectionMultilpier = 1;

    void Start() {
        _startPosition = StartPoint != null ? StartPoint.transform.position : Vector3.negativeInfinity;
        _endPosition = EndPoint != null ? EndPoint.transform.position : Vector3.positiveInfinity;
        _translateSpeed = StartPoint != null && EndPoint != null ? Vector3.Distance(_startPosition, _endPosition) : 2.5f;

        if (!PositiveMovement) {
            _directionMultiplierX = _directionMultiplierY = _directionMultiplierZ = -1;
        }
    }

    void Update() {
        float increment = MovementInput.Step * _translateSpeed * Gain;
        var current = ObjectToTranslate.transform.position;
        var translation = Vector3.zero;

        float newX = current.x + increment * _directionMultiplierX;
        if (newX > _startPosition.x && newX < _endPosition.x) {
            translation.x = increment * _directionMultiplierX;
        } else if (InfiniteMovement) {
            _directionMultiplierX *= -1;
        } else return;

        float newY = current.y + increment * _directionMultiplierY;
        if (newY > _startPosition.y && newY < _endPosition.y) {
            translation.y = increment * _directionMultiplierX;
        } else if (InfiniteMovement) {
            _directionMultiplierY *= -1;
        } else return;

        float newZ = current.z + increment * _directionMultiplierZ;
        if (newZ > _startPosition.z && newZ < _endPosition.z) {
            translation.z = increment * _directionMultiplierX;
        } else if (InfiniteMovement) {
            _directionMultiplierZ *= -1;
        } else return;

        ObjectToTranslate.transform.Translate(translation, Space.World);
    }

}
