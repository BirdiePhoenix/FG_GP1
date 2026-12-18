using UnityEngine;
using System;

public enum MusicType
{
    BGM,
    MAINMENU,
    AMBIENCE,
    GAMEOVER
}
public class MusicLibrary : MonoBehaviour
{
    public MusicTrack[] musicList;
    // Start is called once before the first execution of Update after the MonoBehaviour is createdg
    public AudioClip GetClipFromName(MusicType typeName) //Dictionary?
    {
        foreach (var track in musicList)
        {
            if (track.trackName == typeName.ToString())
            {
                return track.clip;
            }
        }

        return null;
    }
    
#if UNITY_EDITOR
    private void OnEnable()
    {
        string[] names = Enum.GetNames(typeof(MusicType));
        Array.Resize(ref musicList, names.Length);
        for (int i = 0; i < musicList.Length; i++)
        {
            musicList[i].trackName = names[i];
        }
    }
#endif
}

[Serializable]
public struct MusicTrack
{
    public string trackName;
    public AudioClip clip;
    public MusicType musicType;
}
