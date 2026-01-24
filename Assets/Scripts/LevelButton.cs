using UnityEngine;

public class LevelButton : MonoBehaviour
{
    public int levelIndex;

    public void PlayLevel()
    {
        GameManager.Instance.SelectLevel(levelIndex);
    }
}
