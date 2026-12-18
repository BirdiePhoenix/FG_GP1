using System;
using System.Collections;
using UnityEngine;
using Random = System.Random;


public class SoundManager : MonoBehaviour
{
    public SoundLibrary SoundLibrary;
    public static SoundManager Instance;
    [SerializeField]private AudioSource sfx2DAudioSource;
    [SerializeField] private AudioSource crystalAudioSource;
    [SerializeField] private AudioSource loopAudioSource;
    [SerializeField, Range(0, 1)] private float loopVolume;
    [SerializeField] private float loopFadeTime;

    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public void PlaySound3D(AudioClip clip, Vector3 pos)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, pos);
        }
    }

    public void PlaySound3D(SoundType sound, Vector3 pos /*float volume = 1*/)
    {
        AudioClip randomClip = SoundLibrary.GetClipFromName(sound);
        PlaySound3D(SoundLibrary.GetClipFromName(sound), pos);
        
    }

    public void PlaySound2D(SoundType sound)
    {
        if (sound == SoundType.PICKUP || sound == SoundType.PICKUP2)
        {
            crystalAudioSource.PlayOneShot(SoundLibrary.GetClipFromName(sound));
        }
        else
        {
            sfx2DAudioSource.PlayOneShot(SoundLibrary.GetClipFromName(sound));
        }
    }

    public void PlayLoopSound(SoundType sound)
    {
        loopAudioSource.clip = SoundLibrary.GetClipFromName(sound);
        loopAudioSource.Play();
        Debug.Log("Play");
    }

    public void StopLoopSound()
    {
        loopAudioSource.Stop();
        //StartCoroutine(AnimateSoundFadeOut(loopVolume, loopFadeTime));
        Debug.Log("Stop");
    }

    IEnumerator AnimateSoundFadeOut(float volume, float fadeDuration = 0.5f)
    {
        float percent = 0;
        while (percent < 1)
        {
            percent += Time.deltaTime * 1 / fadeDuration;
            loopAudioSource.volume = Mathf.Lerp(volume, 0, percent);
            yield return null;
        }
        
        loopAudioSource.Stop();
        loopAudioSource.volume = volume;
    }
}