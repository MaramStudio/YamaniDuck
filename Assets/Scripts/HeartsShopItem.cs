using UnityEngine;
using UnityEngine.UI;

public class HeartsShopItem : MonoBehaviour
{
    [Header("Config")]
    public int heartsAmount;      // عدد القلوب لهذا الزر
    public int price;             // سعر هذا الزر

    [Header("UI")]
    public Button buyButton;      // زر الشراء
    public GameObject lockImage;  // صورة القفل إذا المال قليل

    void Start()
    {
        // تحديث حالة الزر عند البداية
        UpdateState();

        // نتابع تغيّر المال عند GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.onMoneyChanged += OnMoneyChanged;

        // ربط الزر بوظيفة الشراء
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

    public void UpdateState()   // <-- خليها public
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
            // يظهر رسالة "فلوسك غير كافية"
            UIManager.Instance.ShowNotEnoughMoney();
            return;
        }

        // خصم الفلوس وإضافة القلوب
        gm.SpendMoney(price);
        gm.AddLife(heartsAmount);

        // إخفاء المتجر واستئناف اللعب
        UIManager.Instance.HideHeartsShop();
        Time.timeScale = 1f;
    }
}
