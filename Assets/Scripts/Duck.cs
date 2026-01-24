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

    public void Die(KillType type = KillType.Danger)
    {
        if (type == KillType.Touch || type == KillType.Voice)
        {
            GameManager.Instance.AddMoney(coinReward);
        }

        GameManager.Instance.DuckKilled(type);
        Destroy(gameObject);
    }
}
