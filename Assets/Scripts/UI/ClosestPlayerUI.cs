using UnityEngine;
using System.Collections;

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

    [Header("Distance before indicator disappears")]
    [SerializeField] private float _closeDistance = 5f;

    [Header("BELOW ARE ANIMATION SETTINGS AND STUFF")]

    [Header("Padding between VFX and Camera corners")]
    [SerializeField] private float _screenPadding = 100f;

    [Header("Smooth")]
    [SerializeField] private float _smoothtime = 0.1f;

    [Header("Ease in and Ease Out, when close to player")]
    [SerializeField] private float _easeInSpeed = 1f;
    [SerializeField] private float _easeOutSpeed = 1f;

    private Vector2 _indicatorVelocity;
    private Transform _player;

    private CanvasGroup _canvasGroup;
    private Coroutine _fadeCoroutine;
    private bool _isVisible;

    private void Start()
    {
        _player = _playerPosition.transform;

        _canvasGroup = _indicatorEffect.GetComponent<CanvasGroup>();

        if (_canvasGroup == null)
        {
            _canvasGroup = _indicatorEffect.gameObject.AddComponent<CanvasGroup>();
        }

        _canvasGroup.alpha = 0f;
        _indicatorEffect.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        ClosetPlayerUI();
    }

    private void ClosetPlayerUI()
    {
        float distance = Vector2.Distance(
            _player.position,
            _otherPlayer.transform.position
        );

        Vector3 viewportPosition = _individualCamera.WorldToViewportPoint(
            _otherPlayer.transform.position
        );

        bool isVisible =
            viewportPosition.x >= 0 &&
            viewportPosition.x <= 1 &&
            viewportPosition.y >= 0 &&
            viewportPosition.y <= 1 &&
            viewportPosition.z > 0;

        // Hide indicator when players are close or opponent is visible.
        if (distance <= _closeDistance || isVisible)
        {
            SetIndicatorVisible(false);
            return;
        }

        SetIndicatorVisible(true);

        // Calculate direction towards opponent
        Vector3 direction = viewportPosition - new Vector3(0.5f, 0.5f, 0f);

        // If opponent is behind the camera, reverse direction
        if (viewportPosition.z < 0)
        {
            direction *= -1;
        }

        // Calculate padding in viewport coordinates
        float paddingX = _screenPadding / _individualCamera.pixelWidth;
        float paddingY = _screenPadding / _individualCamera.pixelHeight;

        float xLimit = 0.5f - paddingX;
        float yLimit = 0.5f - paddingY;

        // Find the scale needed to reach the screen edge
        float scaleX = Mathf.Abs(direction.x) > 0.001f
            ? xLimit / Mathf.Abs(direction.x)
            : float.MaxValue;

        float scaleY = Mathf.Abs(direction.y) > 0.001f
            ? yLimit / Mathf.Abs(direction.y)
            : float.MaxValue;

        float scale = Mathf.Min(scaleX, scaleY);

        // Final position at screen edge
        Vector3 edgePosition = new Vector3(0.5f, 0.5f, 0f) + direction * scale;

        Vector2 screenPosition = _individualCamera.ViewportToScreenPoint(edgePosition);

        RectTransform canvasRect = _canvas.transform as RectTransform;

        Camera uiCamera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : _canvas.worldCamera;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            uiCamera,
            out Vector2 localPosition
        );

        // Move indicator smoothly
        _indicatorEffect.anchoredPosition = Vector2.SmoothDamp(
            _indicatorEffect.anchoredPosition,
            localPosition,
            ref _indicatorVelocity,
            _smoothtime
        );
    }

    private void SetIndicatorVisible(bool visible)
    {
        if (_isVisible == visible)
            return;

        _isVisible = visible;

        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
        }

        _fadeCoroutine = StartCoroutine(FadeIndicator(visible));
    }

    private IEnumerator FadeIndicator(bool fadeIn)
    {
        if (fadeIn)
        {
            _indicatorEffect.gameObject.SetActive(true);
        }

        float targetAlpha = fadeIn ? 1f : 0f;
        float fadeSpeed = fadeIn ? _easeInSpeed : _easeOutSpeed;

        while (!Mathf.Approximately(_canvasGroup.alpha, targetAlpha))
        {
            _canvasGroup.alpha = Mathf.MoveTowards(
                _canvasGroup.alpha,
                targetAlpha,
                fadeSpeed * Time.deltaTime
            );

            yield return null;
        }

        if (!fadeIn)
        {
            _indicatorEffect.gameObject.SetActive(false);
        }

        _fadeCoroutine = null;
    }
}