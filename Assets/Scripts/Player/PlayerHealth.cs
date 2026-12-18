using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{


    [SerializeField] float health;
    [SerializeField] float maxHealth;

    [SerializeField] GameObject gemPrefab;
    Collider2D collider;
    GemInventory inventory;
    [SerializeField] float respawnTime;
    [SerializeField]TextUI textUI;
    float healTimer;

    float hitEffectTime;
    [SerializeField] float timeNeededToHeal;
    SpriteRenderer spriteRenderer;
   
    Movement moveScript;
    PlayerID id;
    PlayerIdentifier playerID;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerID = GetComponent<PlayerIdentifier>();
        health = maxHealth;
        id = playerID.ID;
        inventory = GetComponent<GemInventory>();
        collider = GetComponent<Collider2D>();
        moveScript = GetComponent<Movement>();
        spriteRenderer= GetComponent<SpriteRenderer>();
        UpdateHealthUI();
     
    }
    private void OnEnable()
    {
        health = maxHealth;
    }
    private void Update()
    {
        if (hitEffectTime > 0)
        {
            hitEffectTime -= Time.deltaTime*4;
            hitEffectTime = Mathf.Clamp(hitEffectTime, 0, 1);
            spriteRenderer.color=Color.Lerp(Color.white,Color.red, hitEffectTime);
        }
        healTimer += Time.deltaTime;
        if (healTimer > timeNeededToHeal)
        {
            UpdateHealthUI();
            health += 1;
            health = Mathf.Clamp(health,0, maxHealth);
            healTimer = 0;
        }
    }
    void UpdateHealthUI()
    {
        switch (id)
        {
            case PlayerID.PlayerOne:
              
                textUI.p1Health = (int)health;
                break;
            case PlayerID.PlayerTwo:
               
                textUI.p2Health = (int)health;
                break;
          
        }
    }

    // Update is called once per frame

    public void Hit()
    {

        hitEffectTime = 1;
        healTimer = 0;
        health -= 1;
        UpdateHealthUI();
        SoundManager.Instance.PlaySound2D(SoundType.COMBATHIT);
        if (inventory._heldGems.Count > 0)
        {
            GemPickUp droppedGem = Instantiate(gemPrefab, transform.position, quaternion.identity).GetComponent<GemPickUp>();
            droppedGem.SetGemData(inventory._heldGems[inventory._heldGems.Count-1]);
            inventory._heldGems.RemoveAt(inventory._heldGems.Count - 1);
            droppedGem.OnDrop(2, collider);

        }
        if (health <= 0)
        {
            
            foreach (GemData gem in inventory._heldGems)
            {
                GemPickUp droppedGem = Instantiate(gemPrefab, transform.position, quaternion.identity).GetComponent<GemPickUp>();
                droppedGem.SetGemData(gem);
                
                
            }
            inventory.ClearInventory();
            spriteRenderer.color=Color.white;
            hitEffectTime = 0;
            PlayerManager.instance.RespawnPlayerStart(gameObject, respawnTime);

        }
    }
}
