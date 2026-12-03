using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnNextLevel : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)

    {
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                LoadNextScene();
            }
        }
    }
    
    private void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // Check if there is a next scene in Build Settings so you don't get an out-of-bounds error
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            SceneManager.LoadScene("WinScene");
        }
    }
}