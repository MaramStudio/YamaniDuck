using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteUI : MonoBehaviour
{
    public void NextLevel()
    {
        GameManager.Instance.LoadNextLevel();
    }

    public void ReplayLevel()
    {
        // إعادة نفس المرحلة
        SceneManager.LoadScene(GameManager.Instance.levels[GameManager.Instance.currentLevelIndex].sceneName);
        GameManager.Instance.StartLevel(); // تصفير العداد
    }
}
