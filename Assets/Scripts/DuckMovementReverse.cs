using UnityEngine;

public class DuckMovementReverse : MonoBehaviour
{
    public float lifeTime = 5f; // المدة قبل أن تختفي البطه
    private float speed;        // السرعة مربوطة بـ GameManager
    private Vector3 direction = Vector3.right; // اتجاه الحركة (يمين)

    void Start()
    {
        // جلب السرعة من GameManager
        if (GameManager.Instance != null)
            speed = GameManager.Instance.currentDuckSpeed;
        else
            speed = 2f; // احتياطي

        Destroy(gameObject, lifeTime); // تموت بعد lifeTime ثانية
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    // إذا أردت تغيير الاتجاه لاحقًا
    public void SetDirection(Vector3 newDirection)
    {
        direction = newDirection.normalized;
    }
}
