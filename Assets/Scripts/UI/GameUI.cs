
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    // References to scripts
    [Header("References")]
    [SerializeField] private GemInventory _gemInventory;
    [SerializeField] private PointSystem _pointSystem;
    [SerializeField] private int _playerID;

    [Header("Text")]
    [SerializeField] private TextMeshProUGUI _totalHeldGemsText;

    // Current HeldGems UI that pivots around the player.
    [Header("Total HeldGems UI")]
    [SerializeField] private Transform _player;
    [SerializeField] private Vector3 _textOffset = new Vector3(0, 1f, 0);

    [Header("Held Gems UI")]
    [SerializeField] private Transform _heldGemsContainer;
    [SerializeField] private Image _gemIcon;

    // Animation
    [Header("Animation to text")]
    [SerializeField] private float _textPopUpDuration = 1.5f;
    [SerializeField] private float _textAnimationSpeed = 5f;
    [SerializeField] private float _textFadeSpeed = 2f;

    private Vector3 _originalScale;
    private Coroutine _popUpCoroutine;

    private void Start()
    {
        _originalScale = _heldGemsContainer.localScale;
        _heldGemsContainer.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        if (_player == null || _heldGemsContainer == null)
            return;

        _heldGemsContainer.position = _player.position + _textOffset;
        _heldGemsContainer.rotation = Quaternion.identity;
    }
    
    // Updates the icon to display the latest collected gem.
    public void UpdateGemIcon(GemData gemData)
    {
        if (gemData == null || _gemIcon == null)
            return;

        _gemIcon.sprite = gemData.GemSprite;
        _gemIcon.enabled = gemData.GemSprite != null;
    }

    // Displays the total amount of gems currently held.
    public void TextPopUp()
    {
        if (_gemInventory == null || _totalHeldGemsText == null)
            return;

        _totalHeldGemsText.text = _gemInventory.GetItemTotal().ToString();

        StartPopup();
    }

    // Displays the current deposited score for the player.
    public void TextPopUpCurrent()
    {
        if (_totalHeldGemsText == null)
            return;

        PlayerIdentifier playerIdentifier = GetComponent<PlayerIdentifier>();

        if (playerIdentifier == null)
            return;

        if (playerIdentifier.ID == PlayerID.PlayerOne)
        {
            _totalHeldGemsText.text =
                PointSystem.Instance.CurrentPlayerOneScore.ToString();
        }
        else if (playerIdentifier.ID == PlayerID.PlayerTwo)
        {
            _totalHeldGemsText.text =
                PointSystem.Instance.CurrentPlayerTwoScore.ToString();
        }
        _totalHeldGemsText.text = _gemInventory.GetTotalValue().ToString();

        StartPopup();
    }

    private void StartPopup()
    {
        if (_heldGemsContainer == null)
            return;

        if (_popUpCoroutine != null)
        {
            StopCoroutine(_popUpCoroutine);
        }

        SetAlpha(1f);

        _popUpCoroutine = StartCoroutine(PopupAnimation());
    }

    private IEnumerator PopupAnimation()
    {
        _heldGemsContainer.gameObject.SetActive(true);
        _heldGemsContainer.localScale = Vector3.zero;

        // Popup animation
        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.deltaTime * _textAnimationSpeed;

            _heldGemsContainer.localScale = Vector3.Lerp(
                Vector3.zero,
                _originalScale,
                Mathf.Clamp01(timer)
            );

            yield return null;
        }

        _heldGemsContainer.localScale = _originalScale;

        // Stay visible for a few seconds
        yield return new WaitForSeconds(_textPopUpDuration);

        // Fadeout
        float alpha = 1f;

        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * _textFadeSpeed;
            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(0f);

        _heldGemsContainer.gameObject.SetActive(false);
        _popUpCoroutine = null;
    }

    private void SetAlpha(float alpha)
    {
        if (_totalHeldGemsText != null)
        {
            Color textColor = _totalHeldGemsText.color;
            textColor.a = alpha;
            _totalHeldGemsText.color = textColor;
        }

        if (_gemIcon != null)
        {
            Color iconColor = _gemIcon.color;
            iconColor.a = alpha;
            _gemIcon.color = iconColor;
        }
    }
}
