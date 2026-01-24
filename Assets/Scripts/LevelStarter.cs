using UnityEngine;

public class LevelStarter : MonoBehaviour
{
    void Start()
    {
        GameManager.Instance.StartLevel();
    }
}
