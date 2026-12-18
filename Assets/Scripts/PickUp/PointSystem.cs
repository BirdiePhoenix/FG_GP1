using NUnit.Framework.Interfaces;
using UnityEngine;

public class PointSystem : MonoBehaviour
{
    [SerializeField] private float _score = 0f;
    [SerializeField] private float _currentPlayerOneScore;
    [SerializeField] private float _currentPlayerTwoScore;
    
    private float _playerOneScore;
    private float _playerTwoScore;

    public float Score => _score;
    public static PointSystem Instance;

    public float CurrentPlayerOneScore { get => _currentPlayerOneScore; set => _currentPlayerOneScore = value; }
    public float CurrentPlayerTwoScore { get => _currentPlayerTwoScore; set => _currentPlayerTwoScore = value; }


    public void Awake()
    {
        Instance = this;
    }
    public void AddScore(int playerID, float amount)
    {
        if (playerID == 1)
        {
            _playerOneScore += amount;
        }
        else if (playerID == 2)
        {
            _playerTwoScore += amount;
        }
    }

    public void AddCurrentScore(int playerID, float amount)
    {
        if (playerID == 1)
        {
            _currentPlayerOneScore += amount;
        }
        else if (playerID == 2)
        {
            _currentPlayerTwoScore += amount;
        }
    }
    public string GetWinner()
    {
        if(_playerOneScore> _playerTwoScore)
        {
            return "Player 1 WINS";
        }
        else if (_playerTwoScore> _playerOneScore)
        {
            return "Player 2 WINS";
        }
        return "TIE";
        
    }
    public float GetScore(int playerID)
    {
        if (playerID == 1)
            return _playerOneScore;

        if (playerID == 2)
            return _playerTwoScore;

        return 0f;
    }

    public float GetCurrentScore(int playerID)
    {
        if (playerID == 1)
            return _currentPlayerOneScore;

        if (playerID == 2)
            return _currentPlayerTwoScore;

        return 0f;
    }

    public void ResetScore()
    {
        _playerOneScore = 0;
        _playerTwoScore = 0;
    }
}
