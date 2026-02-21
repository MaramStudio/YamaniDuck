using UnityEngine;

public class HeartDamageZone : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damageAmount = 1;

    [Header("Feedback Settings")]
    public float cameraShakeDuration = 0.2f;
    public float cameraShakeMagnitude = 0.3f;
    public float redFlashDuration = 0.2f;

    void OnTriggerEnter2D(Collider2D other)
    {
        Duck duck = other.GetComponent<Duck>();
        if (duck != null)
        {
            // لو القلوب صفر نوقف اللعبه أو نفتح متجر القلوب
            if (GameManager.Instance.currentLives <= 0)
            {
                Debug.Log("No hearts left! Showing Hearts Shop.");
                UIManager.Instance.ShowHeartsShop();
                return;
            }

            duck.Die();
            GameManager.Instance.LoseLife(damageAmount);

            if (CameraShake.Instance != null)
                CameraShake.Instance.Shake(cameraShakeDuration, cameraShakeMagnitude);

            if (RedFlash.Instance != null)
                RedFlash.Instance.Flash(redFlashDuration);

            Debug.Log("Duck hit the danger zone! Heart lost. Current: " + GameManager.Instance.currentLives);
        }
    }
}
