using System.Collections.Generic;
using UnityEngine;

public class GemInventory : MonoBehaviour
{
   
    public List<GemData> _heldGems = new List<GemData>();

    [SerializeField] private GameUI _gameUI;

    public void AddGem(GemData gem)
    {
        if (gem == null) return;
        _heldGems.Add(gem);
        _gameUI.UpdateGemIcon(gem);
        if (_gameUI != null)
        {
            if (GetComponent<PlayerIdentifier>().ID == PlayerID.PlayerOne)
            {
                int id = 1;
                PointSystem.Instance.CurrentPlayerOneScore = GetTotalValue();
                //PointSystem.Instance.AddCurrentScore(id, gem.GemValue);
            }
            else if(GetComponent<PlayerIdentifier>().ID == PlayerID.PlayerTwo)
            {
                int id = 2;
                PointSystem.Instance.CurrentPlayerTwoScore = GetTotalValue();
                //PointSystem.Instance.AddCurrentScore(id, gem.GemValue);
            }
            //_gameUI.TextPopUp();
            _gameUI.TextPopUpCurrent();
        }
        
    }

    public void ClearInventory()
    {
        _heldGems.Clear();
    }

    public float GetTotalValue()
    {
       
        float totalValue = 0f;

        foreach (GemData gem in _heldGems)
        {
            totalValue += gem.GemValue;
        }

        return totalValue;
    }

    public bool IsEmpty()
    {
        return _heldGems.Count == 0;
    }
    public void AutoDeposit()
    {
        int id = (int)GetComponent<PlayerIdentifier>().ID;
        PointSystem.Instance.AddScore(id, GetTotalValue());
        ClearInventory();
    }
    public float GetItemTotal()
    {
        return _heldGems.Count;
    }
}
