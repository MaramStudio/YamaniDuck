using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public int levelIndex;
    private Button button;
    private Image lockedImage;

    void Start()
    {
        button = GetComponent<Button>();
        lockedImage = GetComponentInChildren<Image>();

        UpdateLevelLock();
    }

    void UpdateLevelLock()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 0);
        bool isLocked = levelIndex > unlockedLevel;

        if (button != null)
            button.interactable = !isLocked;

        if (lockedImage != null)
        {
            lockedImage.color = isLocked
                ? new Color(0.5f, 0.5f, 0.5f, 0.7f)
                : Color.white;
        }
    }

    public void PlayLevel()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 0);

        if (levelIndex > unlockedLevel)
        {
            Debug.LogWarning($"المرحلة {levelIndex + 1} مقفولة! يجب أن تفوز بالمرحلة {unlockedLevel + 1} أولاً");
            return;
        }

        GameManager.Instance.SelectLevel(levelIndex);
    }
}
