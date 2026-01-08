using UnityEngine;

public enum KillType
{
    Touch,
    Voice,
    Danger
}

public class Duck : MonoBehaviour
{
    public int coinReward = 10;

    // النوع الافتراضي KillType.Danger
    public void Die(KillType type = KillType.Danger)
    {
        if (type == KillType.Touch || type == KillType.Voice)
        {
            // فقط إذا قتلتها باللمس أو الصوت تزيد الفلوس
            GameManager.Instance.AddMoney(coinReward);
        }

        // موت البطه بصريًا
        Destroy(gameObject);
    }
}
