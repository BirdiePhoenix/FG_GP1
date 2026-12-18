using Unity.VisualScripting;
using UnityEngine;

public class DepositScript : MonoBehaviour
{

    [SerializeField] private PointSystem _pointSystem;
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private TextUI _textUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) 
            return;
        GemInventory inventory = other.GetComponent<GemInventory>();
        PlayerIdentifier player = other.GetComponent<PlayerIdentifier>();

        if (inventory == null || player == null) return;

        DepositZone(inventory, player.ID);

    }

    private void DepositZone(GemInventory inventory, PlayerID playerID)
    {
        if (inventory.IsEmpty()) return;

        float value = inventory.GetTotalValue();

        PointSystem.Instance.AddScore((int)playerID,value);
        
        Debug.Log("Trigger");
        inventory.ClearInventory();

        if((int)playerID==1)
        {
            _textUI.UpdatePlayer1Score(PointSystem.Instance.GetScore(1));
        }
        else if((int)playerID==2)
        {
            _textUI.UpdatePlayer2Score(PointSystem.Instance.GetScore(2));
        }
    }
}
