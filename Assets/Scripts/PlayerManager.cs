using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    PlayerInputManager manager;
    List<PlayerInput> players = new List<PlayerInput>();

    public static PlayerManager instance;
    public bool playerJoinEnabled;

    [SerializeField] Transform[] spawnPositions;

  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        
        instance = this;

        if (!playerJoinEnabled)
            return;
        manager = GetComponent<PlayerInputManager>();
        manager.onPlayerJoined += SetUpPlayer;
        if (FindAnyObjectByType<PlayerInput>() != null)
        {
          
            SetUpPlayer(FindAnyObjectByType<PlayerInput>());
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnEnable()
    {
        if(playerJoinEnabled)
            manager.onPlayerJoined += SetUpPlayer;
        
    }
    public void RespawnPlayerStart(GameObject player, float time)
    {
      
        StartCoroutine(RespawnPlayer(player,time));
    }
    IEnumerator RespawnPlayer(GameObject player,float time)
    {
        player.SetActive(false);
        yield return new WaitForSeconds(time);
        player.GetComponent<Movement>().OnRespawn();
        player.SetActive(true);
        
        
    }
    private void OnDisable()
    {
        if (playerJoinEnabled)
            manager.onPlayerJoined -= SetUpPlayer;
    }
    public void SetUpPlayer(PlayerInput player)
    {
        if (!this.enabled)
            return;

      
        Transform playerParent = player.transform.parent;
        players.Add(player);
        int id = players.Count;
        player.GetComponent<Movement>().SetSpawnPosition(spawnPositions[id - 1]);
        player.GetComponent<PlayerIdentifier>().ID = (PlayerID)id;
        OutputChannels channel = (OutputChannels)(players.Count * 2);

        playerParent.GetComponentInChildren<CinemachineCamera>().OutputChannel = channel;
        playerParent.GetComponentInChildren<CinemachineBrain>().ChannelMask = channel;
       
    }
    
}
