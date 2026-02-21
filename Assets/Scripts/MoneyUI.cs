using UnityEngine;
using TMPro;

public class MoneyUI : MonoBehaviour
{
    public TMP_Text moneyText;

    void Awake()
    {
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

    public void RefreshMoney()
    {
        if (moneyText != null && GameManager.Instance != null)
            moneyText.text = GameManager.Instance.money.ToString();
    }
}
