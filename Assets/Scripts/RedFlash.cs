using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RedFlash : MonoBehaviour
{
    public static RedFlash Instance;
    private Image panel;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        panel = GetComponent<Image>();
        panel.color = new Color(1, 0, 0, 0); // شفاف بالافتراضي
    }

    public void Flash(float duration)
    {
        StartCoroutine(FlashRoutine(duration));
    }

    private IEnumerator FlashRoutine(float duration)
    {
        panel.color = new Color(1, 0, 0, 0.5f); // نصف شفافية
        yield return new WaitForSeconds(duration);
        panel.color = new Color(1, 0, 0, 0);
    }
}
