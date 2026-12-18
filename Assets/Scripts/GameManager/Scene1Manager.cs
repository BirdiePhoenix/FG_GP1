using UnityEngine;

public class Scene1Manager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MusicTrigger.Instance.CurrentScene = SceneType.GAMESCENE;
        MusicTrigger.Instance.TriggerMusic(MusicType.BGM);
    }
    
}
