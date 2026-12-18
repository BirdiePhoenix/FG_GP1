
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class GemPickUp : MonoBehaviour
{
    // Settings for the gems
    [Header("Gem Settings")]
    [SerializeField] private float _gemSpeed = 10f;
    [SerializeField] private GemData _gemData;
    [SerializeField] float _gemRange;
    [SerializeField] private float _delayTime = 1;

    // Check, only the player should be able to pick up
    [Header("Layer mask check")]
    [SerializeField] LayerMask playerLayer;

    // VFX
    [Header("VFX")]
    [SerializeField] private GameObject _visualEffectPickUp;

    float pickupDelay;
    Collider2D immunePlayer;
    private SoundManager soundManager;
    private bool hasWaited = false;



    private void Start()
    {
        soundManager = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<SoundManager>();
        SetGemProperties();
    }

    public void SetGemData(GemData gemData)
    {
        _gemData = gemData;
    }

    void SetGemProperties()
    {
        if (_gemData.GemSprite != null)
        {
            GetComponent<SpriteRenderer>().sprite= _gemData.GemSprite;
        }
    }

    public void OnDrop(float delay, Collider2D droppedBy)
    {
        transform.position += (Vector3)Random.insideUnitCircle*2;
        immunePlayer = droppedBy;
        pickupDelay = delay;
    }

    public void OnDrop()
    {
        transform.position += (Vector3)Random.insideUnitCircle * 2;
      
    }

    public void PickUpVFX()
    {
        if (_visualEffectPickUp != null)
        Instantiate(_visualEffectPickUp, transform.position, Quaternion.identity);
    }

    void Update()
    {
        StartCoroutine(DelayTimer());
        if (hasWaited)
        {
            // Calculates the distance between transform.postion(The gem's position) to _playerTransform.position(This Being the players position)
            Collider2D[] closestPlayers = Physics2D.OverlapCircleAll(transform.position, _gemRange, playerLayer);
            if (closestPlayers.Length>0)
            {
                Collider2D pickUpPlayer = closestPlayers[0];
                if (pickUpPlayer == immunePlayer&&pickupDelay>0)
                {
                    pickupDelay -= Time.deltaTime;
                    if (closestPlayers.Length > 1)
                    {
                        pickUpPlayer=closestPlayers[1];
                    }
                    else
                    {
                        return;
                    }
                }
                Vector3 playerPos = pickUpPlayer.transform.position;

                // Here the pick up happens
                if (Vector2.Distance(transform.position, playerPos) < 0.5f)
                {
                    pickUpPlayer.GetComponent<GemInventory>().AddGem(_gemData);
                    soundManager.PlaySound2D(_gemData.SoundType);
                    PickUpVFX();
                    Destroy(gameObject);
                }
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    playerPos,
                    _gemSpeed * Time.deltaTime);
            }  
        }
        
       

    }

    IEnumerator DelayTimer()
    {
        yield return new WaitForSeconds(_delayTime);
        hasWaited = true;
    }
}
