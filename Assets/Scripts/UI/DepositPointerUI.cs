
using System.Collections;
using UnityEngine;
// This script makes it so there is a glow pointing towards the nearest deposit site, now i kind of understand this code.
// But not all of it lol. Anyways feel free to make changes if you know how to manage this properly - Emanuel

public class DepositPointerUI : MonoBehaviour
{
    [Header("Position assigned to respective components to player")]
    [SerializeField] private GameObject[] _depositSites;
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

    [Header("Ease in and Ease Out, when disabling and enabling pointer")]
    [SerializeField] private float _easeInSpeed = 2f;
    [SerializeField] private float _easeOutSpeed = 2f;

    // Variables
    private Vector2 _indicatorVelocity;
    private Transform _player;
    private Transform nearestDeposit;

    private ParticleSystemRenderer _particleRenderer;
    private Material _particleMaterial;
    private Coroutine _animationCoroutine;

    private float _currentAlpha = 1f;
    private bool _indicatorIsVisible;

    // Shader color properties
    private static readonly int BaseColor =
        Shader.PropertyToID("_BaseColor");

    private static readonly int ColorProperty =
        Shader.PropertyToID("_Color");

    private int _colorPropertyID;


    // Initializes position of _player and gets the particle material
    private void Start()
    {
        _player = _playerPosition.transform;

        _depositSites = GameObject.FindGameObjectsWithTag("DepositSite");

        _particleRenderer =
            _ParticleEffect.GetComponent<ParticleSystemRenderer>();

        // Creates a separate material instance for this player
        _particleMaterial = _particleRenderer.material;

        // Checks which color property the particle shader uses
        if (_particleMaterial.HasProperty(BaseColor))
            _colorPropertyID = BaseColor;
        else
            _colorPropertyID = ColorProperty;

        // Sets the initial particle opacity to fully visible
        Color initialColor = _particleMaterial.GetColor(_colorPropertyID);
        initialColor.a = 1f;
        _particleMaterial.SetColor(_colorPropertyID, initialColor);

        // Initially hides the indicator
        _indicatorEffect.gameObject.SetActive(false);
        _indicatorIsVisible = false;
    }

    private void Update()
    {
        nearestDeposit = FindNearestDeposit();
    }


    // UI updates in LateUpdate so we don't get frame jitter
    private void LateUpdate()
    {
        if (nearestDeposit == null)
            return;

        UpdateIndicatorUI(nearestDeposit);
    }


    // Animates the opacity of the entire particle effect
    private IEnumerator AnimateOpacity(float targetAlpha)
    {
        while (!Mathf.Approximately(_currentAlpha, targetAlpha))
        {
            float speed = targetAlpha > _currentAlpha
                ? _easeInSpeed
                : _easeOutSpeed;

            _currentAlpha = Mathf.MoveTowards(
                _currentAlpha,
                targetAlpha,
                Time.deltaTime * speed
            );

            // Changes the material opacity instead of individual particles
            Color color = _particleMaterial.GetColor(_colorPropertyID);
            color.a = _currentAlpha;
            _particleMaterial.SetColor(_colorPropertyID, color);

            yield return null;
        }

        // Hides the indicator only after the fade-out is finished
        if (targetAlpha == 0f)
        {
            _indicatorEffect.gameObject.SetActive(false);
        }

        _animationCoroutine = null;
    }


    // Finds the nearest deposit site
    private Transform FindNearestDeposit()
    {
        Transform nearest = null;
        float nearestDistance = Mathf.Infinity;

        // Goes through the _depositSites array in a loop
        foreach (GameObject depositeSite in _depositSites)
        {
            // Safety check
            if (depositeSite == null)
                continue;

            // Gets the Transform from the individual deposit sites
            Transform depositTransform = depositeSite.transform;

            // Calculates the distance between the player's position and the deposit position
            float distance = Vector2.Distance(
                _player.position,
                depositTransform.position
            );

            // Compares distances and finds the closest deposit
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = depositTransform;
            }
        }

        // Returns the closest deposit
        return nearest;
    }


    // Handles enabling and disabling the indicator
    private void SetIndicatorVisible(bool visible)
    {
        // Prevents the animation from restarting every frame
        if (_indicatorIsVisible == visible)
            return;

        _indicatorIsVisible = visible;

        // Stops the previous animation if one is still running
        if (_animationCoroutine != null)
            StopCoroutine(_animationCoroutine);

        // Enables the indicator before fading in
        if (visible)
        {
            _indicatorEffect.gameObject.SetActive(true);
        }

        // Starts the correct animation depending on visibility
        _animationCoroutine = StartCoroutine(
            AnimateOpacity(visible ? 1f : 0f)
        );
    }


    // Target represents the nearest deposit site
    private void UpdateIndicatorUI(Transform target)
    {
        // Converts world position into viewport position
        Vector3 viewportPosition =
            _individualCamera.WorldToViewportPoint(target.position);


        // Checks whether the deposit is actually visible
        bool isVisible =
            viewportPosition.x >= 0 &&
            viewportPosition.x <= 1 &&
            viewportPosition.y >= 0 &&
            viewportPosition.y <= 1 &&
            viewportPosition.z > 0;


        // Hides the indicator if the deposit is visible
        if (isVisible)
        {
            _indicatorVelocity = Vector2.zero;
            SetIndicatorVisible(false);
            return;
        }

        // If the deposit site isn't visible, enable the glow
        SetIndicatorVisible(true);


        // Calculates the direction
        Vector2 direction = new Vector2(
            viewportPosition.x - 0.5f,
            viewportPosition.y - 0.5f
        );

        if (viewportPosition.z < 0)
            direction = -direction;

        direction.Normalize();


        // Calculates the available screen space
        float halfWidth =
            0.5f - _screenPadding / _individualCamera.pixelWidth;

        float halfHeight =
            0.5f - _screenPadding / _individualCamera.pixelHeight;


        // Finds the distance to the screen border
        float distance = Mathf.Min(
            halfWidth / Mathf.Max(Mathf.Abs(direction.x), 0.0001f),
            halfHeight / Mathf.Max(Mathf.Abs(direction.y), 0.0001f)
        );


        // Calculates the final viewport position
        Vector2 edgePosition = new Vector2(
            0.5f + direction.x * distance,
            0.5f + direction.y * distance
        );


        // Converts viewport coordinates into screen coordinates
        Vector3 screenPosition =
            _individualCamera.ViewportToScreenPoint(edgePosition);


        // Fetches the Canvas component
        RectTransform canvasRect =
            _canvas.GetComponent<RectTransform>();


        // Checks the UI camera
        Camera uiCamera =
            _canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : _canvas.worldCamera;


        // Converts screen coordinates into Canvas coordinates
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            uiCamera,
            out Vector2 localPosition))
        {
            // Positions the glow smoothly
            _indicatorEffect.anchoredPosition = Vector2.SmoothDamp(
                _indicatorEffect.anchoredPosition,
                localPosition,
                ref _indicatorVelocity,
                _smoothtime
            );
        }
    }


    // Cleans up the material instance when this object is destroyed
    private void OnDestroy()
    {
        if (_particleMaterial != null)
            Destroy(_particleMaterial);
    }
}
