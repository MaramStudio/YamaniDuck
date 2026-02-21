using UnityEngine;
using UnityEngine.UI;

public class HeartsShopItem : MonoBehaviour
{
    [Header("Config")]
    public int heartsAmount;
    public int price;

    [Header("UI")]
    public Button buyButton;
    public GameObject lockImage;

    void Start()
    {
        UpdateState();

        if (GameManager.Instance != null)
            GameManager.Instance.onMoneyChanged += OnMoneyChanged;

        if (buyButton != null)
            buyButton.onClick.AddListener(Buy);
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.onMoneyChanged -= OnMoneyChanged;

        if (buyButton != null)
            buyButton.onClick.RemoveListener(Buy);
    }

    void OnMoneyChanged(int newMoney)
    {
        UpdateState();
    }

    public void UpdateState()
    {
        if (GameManager.Instance == null) return;

        bool canBuy = GameManager.Instance.money >= price;

        if (buyButton != null)
            buyButton.interactable = canBuy;

        if (lockImage != null)
            lockImage.SetActive(!canBuy);
    }

    public void Buy()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        if (gm.money < price)
        {
            UIManager.Instance.ShowNotEnoughMoney();
            return;
        }

        gm.SpendMoney(price);
        gm.AddLife(heartsAmount);

        UIManager.Instance.HideHeartsShop();
        Time.timeScale = 1f;
    }
}
