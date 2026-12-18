using UnityEngine;
using UnityEngine.InputSystem;
public enum PlayerID
{
    PlayerOne = 1,
    PlayerTwo = 2
}



public class PlayerIdentifier : MonoBehaviour
{
    public PlayerID ID;
  
    void Start()
    {
        if (ID == PlayerID.PlayerTwo)
        {
            GetComponent<PlayerInput>().enabled = true; // slightly stupid way to fix an issue where the side each player was on was inconsistent
                                                        // player two will be enable after player one so it will always be on the left side of the screen
        }
    }
}
