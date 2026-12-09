using UnityEngine;
using UnityEngine.SceneManagement;

public class StartAtMenu : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    static void LoadStartMenu()
    {
        if (SceneManager.GetActiveScene().name != "StartMenu")
        {
            SceneManager.LoadScene("StartMenu");
        }
    }
}
