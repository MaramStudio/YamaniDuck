using UnityEngine;

public class DuckMovement : MonoBehaviour
{
    public float lifeTime = 5f;
    private float speed;

    void Start()
    {
        if (GameManager.Instance != null)
            speed = GameManager.Instance.currentDuckSpeed;
        else
            speed = 2f; // احتياطي

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
    }
}
