using UnityEngine;

public class DuckMovement : MonoBehaviour
{
    public float speed = 2f;        // سرعة حركة البطه
    public float lifeTime = 5f;     // وقت الاختفاء

    void Start()
    {
        // تدمر البطه بعد lifeTime ثانية
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        // تتحرك من اليمين لليسار
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }
}
