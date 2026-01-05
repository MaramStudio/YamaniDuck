using UnityEngine;

public enum InputMode
{
    Touch,
    Voice
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public InputMode CurrentInputMode;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadInputMode();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetInputMode(InputMode mode)
    {
        CurrentInputMode = mode;
        PlayerPrefs.SetInt("InputMode", (int)mode);
        PlayerPrefs.Save();
    }

    void LoadInputMode()
    {
        CurrentInputMode = (InputMode)PlayerPrefs.GetInt("InputMode", 0);
    }
}
