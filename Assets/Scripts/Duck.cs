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
    public AudioClip deathClip;
    public float deathVolume = 1f;

    public void Die(KillType type = KillType.Danger)
    {
        if (type == KillType.Touch || type == KillType.Voice)
        {
            GameManager.Instance.AddMoney(coinReward);
        }

        GameManager.Instance.DuckKilled(type);

        if (deathClip != null)
        {
            AudioSource.PlayClipAtPoint(deathClip, transform.position, deathVolume);
        }

        Destroy(gameObject);
    }
}
