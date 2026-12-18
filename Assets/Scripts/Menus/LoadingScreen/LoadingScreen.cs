using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private float minimumDisplayTime = 1.5f;
    [SerializeField] private string sceneName = "FinalScene";

    private bool isLoading;

    private void OnEnable()
    {
        Load();
    }
    public void Load()
    {
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        if (isLoading) yield break;

        isLoading = true;

        //float current = SoundsManagerScript.instance.SetCurrentVolume();
        //Debug.Log("Before : " + current);

        SoundsManagerScript.instance.SetMasterVolume(0);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
 
        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        yield return new WaitForSecondsRealtime(
            minimumDisplayTime
        );

        operation.allowSceneActivation = true;

        //SoundsManagerScript.instance.currentAudioMixerValue = current;
        //Debug.Log("After : " + current);
    }
    
}