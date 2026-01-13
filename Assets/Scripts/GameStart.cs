using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStart : MonoBehaviour
{
    public void Play()
    {
        if (PlayerPrefs.GetInt("Welcome", 0) == 0)
        {
            SceneManager.LoadScene("Welcome");
        }
        else
        {
            SceneManager.LoadScene("Start");
        }
    }
}
