using UnityEngine;
using UnityEngine.UI;

public class CharacterShopItem : MonoBehaviour
{
    public int characterID;
    public int unlockAtLevel;

    public Button buyButton;
    public GameObject lockObj;
    public Image characterImage;

    void Start()
    {
        Refresh();

        if (GameManager.Instance != null)
            GameManager.Instance.onLevelUnlocked += OnLevelUnlocked;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.onLevelUnlocked -= OnLevelUnlocked;
    }

    void OnLevelUnlocked(int unlockedLevel)
    {
        Refresh();
    }

    public void Refresh()
    {
        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 0);
        bool isUnlocked = unlocked >= unlockAtLevel;

        lockObj.SetActive(!isUnlocked);
        buyButton.interactable = isUnlocked;

        characterImage.color = isUnlocked
            ? Color.white
            : new Color(1, 1, 1, 0.4f);
    }
}
