using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum SceneType
{
    MAINMENU,
    GAMESCENE,
    PAUSEMENU
}

public class MusicTrigger : MonoBehaviour
{
    [SerializeField] private MusicManager musicManager;
    private SceneType currentScene;
    public SceneType CurrentScene { get => currentScene; set => currentScene = value; }
    public static MusicTrigger Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void TriggerMusic(MusicType musicType)
    {
        MusicManager.Instance.PlayMusic(musicType);
        // switch (CurrentScene)
        // {
        //     case SceneType.MAINMENU:
        //         MusicManager.Instance.PlayMusic(MusicType.MAINMENU);
        //         break;
        //     case SceneType.GAMESCENE:
        //         MusicManager.Instance.PlayMusic(MusicType.BGM);
        //         break;
        //     case SceneType.PAUSEMENU:
        //         Debug.Log("Ducking Music");
        //         break;
        //     default:
        //         throw new InvalidOperationException("Not a valid Scene Type");
        // }
    }
}
