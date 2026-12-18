using System;
using Unity.Mathematics;
using UnityEngine;

public class DepositVisible : MonoBehaviour
{
    [SerializeField] private GameObject hideVFX;
    [SerializeField] private float destroyTimeCheckpoint;
    [SerializeField] private SoundManager soundManager;
    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= destroyTimeCheckpoint)
        {
            HideDeposit();
        }
    }

    private void HideDeposit()
    {
        //soundManager.StopLoopSound();
        soundManager.PlaySound3D(SoundType.DEPOSITGONE, transform.position);
        Instantiate(hideVFX, transform.position, quaternion.identity);
        Destroy(gameObject);
    }
}
