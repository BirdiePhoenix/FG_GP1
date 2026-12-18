using UnityEngine;
using System;
using Random = System.Random;

public enum SoundType
{
    DIRTHIT,
    DIRTBREAK,
    STONEHIT,
    STONEBREAK,
    OBSIDIANHIT,
    OBSIDIANBREAK,
    BEDROCKHIT,
    PICKUP,
    PICKUP2,
    CRYSTALDROP,
    CRYSTALDROP2,
    DEPOSITCHARGE,
    DEPOSITDONE,
    DEPOSITGONE,
    COMBATHIT,
    GOBLIN,
    STARTHOVER,
    STARTCLICK,
    ENDHOVER,
    ENDCLICK,
}
public class SoundLibrary : MonoBehaviour
{
    public SoundsSO SO;
    [SerializeField] private SoundList[] soundLists;

    public AudioClip GetClipFromName(SoundType sound)
    {
        SoundList soundList = soundLists[(int)sound];
        AudioClip[] clips = soundList.Sounds;
        foreach (var sounds in soundLists) 
        {
            if (sounds.soundType == sound)
            {
                return soundList.Sounds[UnityEngine.Random.Range(0, clips.Length)];
            }
        }

        return null;
    }
#if UNITY_EDITOR
    private void OnEnable()
    {
        string[] names = Enum.GetNames(typeof(SoundType));
        Array.Resize(ref soundLists, names.Length);
        for (int i = 0; i < soundLists.Length; i++)
        {
            soundLists[i].name = names[i];
        }
    }
#endif
}

[Serializable]
public struct SoundList
{
    [HideInInspector] public string name;
    public AudioClip[] Sounds { get => sounds; }
    public SoundType soundType;
    [SerializeField] private AudioClip[] sounds;
}
