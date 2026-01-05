using UnityEngine;

public class GameplayInitializer : MonoBehaviour
{
    public GameObject touchController;
    public GameObject voiceController;

    void Start()
    {
        if (GameManager.Instance.CurrentInputMode == InputMode.Touch)
        {
            touchController.SetActive(true);
            voiceController.SetActive(false);
        }
        else
        {
            touchController.SetActive(false);
            voiceController.SetActive(true);
        }
    }
}
