using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelLoader : MonoBehaviour
{

    [SerializeField] private Animator transition;
    void Start()
    {
        PlayerInputManager.escapePerformed += LoadScene;
    }

    // void Update()
    // {

    // }

    public void LoadScene()
    {
        int numberOfScenes = SceneManager.sceneCountInBuildSettings;
        int sceneId = SceneManager.GetActiveScene().buildIndex + 1;
        if (sceneId >= numberOfScenes)
            sceneId = 0;

        StartCoroutine(LoadSceneAsync(sceneId));
    }

    IEnumerator LoadSceneAsync(int sceneId)
    {
        PlayerInputManager.escapePerformed -= LoadScene;

        transition.SetTrigger("Start");
        //loadingScreen.SetActive(true);

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneId);
        op.allowSceneActivation = false;

        yield return new WaitForSeconds(1f);

        while (op.progress < 0.9f)
        {
            //float progress = Mathf.Clamp01(op.progress / 0.9f);
            //loadingBarFill.fillAmount = progress;
            yield return null;
        }
        op.allowSceneActivation = true;
    }
}
