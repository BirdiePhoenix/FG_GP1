using UnityEngine;

public class IndicatorPulse : MonoBehaviour
{
    [Header("Pulse settings")]
    [SerializeField] private float _pulseSpeed = 2f;
    [SerializeField] private float _pulseAmount = 0.1f;

    private Vector3 _originalScale;

    private void Start()
    {
        _originalScale = transform.localScale;
    }

    private void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * _pulseSpeed) * _pulseAmount;

        transform.localScale = _originalScale * pulse;
    }
}
