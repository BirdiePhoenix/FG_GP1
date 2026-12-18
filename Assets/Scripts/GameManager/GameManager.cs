using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    private bool _isGameRunning;

    private float _timeRemaning;

    [SerializeField] float _gameTime;

    [SerializeField] string timeFormatted;
    public static GameManager Instance;
    public string GetTimeString => timeFormatted;
    [SerializeField] GameObject gameOverParent;
    // [SerializeField] TextMeshProUGUI winText;
    // [SerializeField] private TextMeshProUGUI timerText;
    private List<PlayerInput> players = new List<PlayerInput>();

    [SerializeField] private TextUI _textUI;
    public float GetTimeRemaining => _timeRemaning;
    
    private void Start()
    {
        StartGame();
    }
    private void Awake()
    {
        Instance = this;
        
    }
    public void SetPlayer(PlayerInput player)
    {
        players.Add(player);
        
    }

    private void StartGame()
    {
        _timeRemaning = _gameTime;
    }

    private void Update()
    {
        if (_timeRemaning > 0)
        {
            _timeRemaning -= Time.deltaTime;
            int seconds = ((int)_timeRemaning % 60);
            int minutes = ((int)_timeRemaning / 60);
            timeFormatted = string.Format("{0:00}:{1:00}", minutes, seconds);
            //timerText.text = timeFormatted; //Changed by Felix
            _textUI.UpdateTimer(timeFormatted);
           
            if (_timeRemaning <= 0)
            {
                EndGame();
            }
        }
    }

    private void EndGame()
    {
        
        foreach (PlayerInput player in players)
        {
            //player.GetComponent<GemInventory>().AutoDeposit();
            player.enabled = false;
        }
        _textUI.GameEnd(PointSystem.Instance.GetScore(1)+PointSystem.Instance.GetCurrentScore(1), PointSystem.Instance.GetScore(2)+ PointSystem.Instance.GetCurrentScore(2));

        //gameOverParent.SetActive(true);
        //winText.text = PointSystem.Instance.GetWinner();
    }

    public void ResetTime()
    {
        _timeRemaning = _gameTime;
        int seconds = ((int)_timeRemaning % 60);
        int minutes = ((int)_timeRemaning / 60);
        timeFormatted = string.Format("{0:00}:{1:00}", minutes, seconds);
        //timerText.text = timeFormatted; //Changed by Felix
        
    }

}
