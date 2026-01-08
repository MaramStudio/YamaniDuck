using UnityEngine;
using TMPro;

public class MoneyUI : MonoBehaviour
{
    public TMP_Text moneyText;

    void Awake()
    {
        // تحديث فوري عند الإنشاء
        RefreshMoney();
    }

    void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.onMoneyChanged += UpdateMoney;
            RefreshMoney();
        }
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.onMoneyChanged -= UpdateMoney;
    }

    void UpdateMoney(int value)
    {
        if (moneyText != null)
            moneyText.text = value.ToString();
    }

    // دالة عامة لتحديث المال
    public void RefreshMoney()
    {
        if (moneyText != null && GameManager.Instance != null)
            moneyText.text = GameManager.Instance.money.ToString();
    }
}
