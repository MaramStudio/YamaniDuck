using UnityEngine;

public class InputModeButton : MonoBehaviour
{
    public InputMode mode;

    public void OnClickSelectInputMode()
    {
        GameManager.Instance.SetInputMode(mode);

        SceneLoader loader = FindObjectOfType<SceneLoader>();
        if (loader != null)
        {
            loader.LoadScene();
        }
        else
        {
            Debug.LogError("SceneLoader not found in scene!");
        }
    }
}
