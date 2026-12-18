
using System;
using System.Collections;
using System.Threading;

using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class DepositLoop : MonoBehaviour
{
    public float totalScoreToGive = 0;
    public float multiplier = 0;
    public float objectValue = 0;
    public int DepositSoundLoop = 0;
    private int depositArea = 0;
    private int depositLoop = 0;
    public GemInventory gemInventory;
    [SerializeField] private SoundManager soundManager;

    [Header("Depot Settings")]
    [SerializeField] float multiplierIncrease;
    [SerializeField] float maxMultiplier;
    [SerializeField] float timeBetweenLoops;
    [SerializeField] List<GemData> currentInventory;

    [SerializeField] Sprite notDepositSprite;
    [SerializeField] Sprite depositSprite;

    SpriteRenderer spriteRenderer;
    float timer;
    PlayerID currentPlayerID;

    [SerializeField] private TextUI _textUI;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _textUI.UpdatePlayer1Score(0);
        _textUI.UpdatePlayer2Score(0);
        spriteRenderer = GetComponent<SpriteRenderer>();
        multiplier = 1;
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (depositArea == 1)
            return;
        if (collision.gameObject.CompareTag("Player"))
        {
            gemInventory = collision.GetComponent<GemInventory>();

            currentInventory = new List<GemData>(gemInventory._heldGems);
          
            currentPlayerID=collision.GetComponentInChildren<PlayerIdentifier>().ID;
            
            collision.GetComponent<GameUI>().TextPopUp();

            if (currentInventory.Count > 0)
            {
               
                currentInventory.Sort((a, b) => a.GemValue.CompareTo(b.GemValue));

            }
            else
                return;

            if (DepositSoundLoop == 0)
            {
                SoundManager.Instance.PlayLoopSound(SoundType.DEPOSITCHARGE);
            }
            gemInventory.ClearInventory();

            depositArea = 1;
            DepositSoundLoop = 1;
        }
    }

   
    void Update()
    {
        if (GameManager.Instance.GetTimeRemaining < 2)
        {
            timeBetweenLoops = 0;// if the game is almost over make the depoisiting instant so you dont lose because you didnt have time to deposit
        }
        if (depositArea == 1)
        {
            if (currentInventory.Count > 0) // if storage > 0
            {
                spriteRenderer.sprite = depositSprite;
                depositLoop = 1;
            }
           
        }
        if (depositLoop == 1)
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
                return;
            }
           
            if (currentInventory.Count > 0)
            {
                objectValue = currentInventory[currentInventory.Count-1].GemValue;
            }
           
           
            if (objectValue > 10) // is it a special object
            {
                
               
                totalScoreToGive = totalScoreToGive + objectValue * multiplier;
                multiplier = multiplier + multiplierIncrease;
                multiplier = Mathf.Clamp(multiplier, 0, maxMultiplier);
            }
            else
            {
                totalScoreToGive = totalScoreToGive + objectValue * multiplier;
            }
            currentInventory.RemoveAt(currentInventory.Count-1);
          
            int count = currentInventory.Count;
            if (count==0||depositArea==0) // if storage <= 0
            {
                SoundManager.Instance.StopLoopSound();
                SoundManager.Instance.PlaySound2D(SoundType.DEPOSITDONE);
                multiplier = 1;
                spriteRenderer.sprite = notDepositSprite;
                depositLoop = 0;
                depositArea = 0;
                DepositSoundLoop = 0;
                PointSystem.Instance.AddScore((int)currentPlayerID, totalScoreToGive);
                if ((int)currentPlayerID == 1)
                    {
                         _textUI.UpdatePlayer1Score(PointSystem.Instance.GetScore(1));
                         
                    }
                else if((int)currentPlayerID==2)
                    {
                         _textUI.UpdatePlayer2Score(PointSystem.Instance.GetScore(2));
                        
                    }
                totalScoreToGive = 0;
            }
            timer =timeBetweenLoops; //delay between logs
        }
    }
}
