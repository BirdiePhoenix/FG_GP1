using System;
using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    [SerializeField] private MusicLibrary musicLibrary;
    [SerializeField] private AudioSource[] musicSources;
    [SerializeField, Range(0, 1)] private float musicVolume;

    private int sourceIndex = 0;
    AudioSource currentSource;
    AudioSource nextSource;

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

    public void PlayMusic(MusicType typeName, float fadeDuration = 0.5f)
    {
        StartCoroutine(AnimateMusicCrossfade(typeName, musicLibrary.GetClipFromName(typeName), musicVolume, fadeDuration));
    }

    IEnumerator AnimateMusicCrossfade(MusicType typeName ,AudioClip nextTrack, float volume, float fadeDuration = 0.5f)
    {
        float percent = 0;
        while (percent < 1)
        {
            Debug.Log(percent);
            percent += Time.deltaTime * 1 / fadeDuration;
            musicSources[sourceIndex].volume = Mathf.Lerp(volume, 0, percent);
            yield return null;
        }

        musicSources[sourceIndex].Stop();
        
        if (typeName == MusicType.MAINMENU)
        {
            sourceIndex = 0;
        }
        else if(typeName == MusicType.BGM)
        {
            sourceIndex = 1;
        }

        musicSources[sourceIndex].clip = nextTrack;
        musicSources[sourceIndex].Play();

        percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 1 / fadeDuration;
            musicSources[sourceIndex].volume = Mathf.Lerp(0, volume, percent);
            yield return null;
        }
    }
}


