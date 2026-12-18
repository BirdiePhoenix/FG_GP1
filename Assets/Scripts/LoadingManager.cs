using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    [SerializeField] private float secondsToLoad = 6;
    void Start()
    {
        StartCoroutine(LoadingTimer());
    }

    private IEnumerator LoadingTimer()
    {
        yield return new WaitForSeconds(secondsToLoad);
        
        SceneManager.LoadScene("level 3");
    }
}
