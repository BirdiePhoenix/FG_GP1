using UnityEngine;
using System.Collections;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ClosestPlayerUI : MonoBehaviour
{

    [Header("Position assigned to respective components to player")]
    [SerializeField] private GameObject _otherPlayer;
    [SerializeField] private GameObject _playerPosition;

    [Header("Individual Camera to respective player")]
    [SerializeField] private Camera _individualCamera;

    [Header("VFX position & glow")]
    [SerializeField] private RectTransform _indicatorEffect;
    [SerializeField] private ParticleSystem _ParticleEffect;

    [Header("Canvas")]
    [SerializeField] private Canvas _canvas;

    [Header("BELOW ARE ANIMATION SETTINGS AND STUFF")]

    [Header("Padding between VFX and Camera corners")]
    [SerializeField] private float _screenPadding = 100f;

    [Header("Smooth")]
    [SerializeField] private float _smoothtime = 0.1f;

    [Header("Ease in and Ease Out, when close to player")]
    [SerializeField] private float _easeInSpeed = 1f;
    [SerializeField] private float _easeOutSpeed = 1f;

    private Transform _player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _player = _playerPosition.transform;
    }

    private void LateUpdate()
    {
        ClosetPlayerUI();
    }

    private void ClosetPlayerUI()
    {
        Vector3 viewportPosition = _individualCamera.WorldToViewportPoint(
            _otherPlayer.transform.position
        );

        bool isVisible =
            viewportPosition.x >= 0 &&
            viewportPosition.x <= 1 &&
            viewportPosition.y >= 0 &&
            viewportPosition.y <= 1 &&
            viewportPosition.z > 0;

        if (isVisible)
        {
            // Fade out indicator
            return;
        }

        // Fade in indicator
        // Calculate direction towards opponent
        // Clamp indicator to screen edge
        // Move indicator smoothly
    }
}
