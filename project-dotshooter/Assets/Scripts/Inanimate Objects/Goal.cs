using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            StartCoroutine(ReloadSceneCoroutine());
        }
    }

    private IEnumerator ReloadSceneCoroutine()
    {
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDisable()
    {
        Time.timeScale = 1;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            Time.timeScale = 1;
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (!pauseStatus)
            Time.timeScale = 1;
    }
}
