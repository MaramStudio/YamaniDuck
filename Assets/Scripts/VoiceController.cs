using UnityEngine;
using UnityEngine.UI;

public class VoiceController : MonoBehaviour
{
    public string triggerWord = "Moti";       // الكلمة لتصويب البطه
    public RectTransform cursorImage;         // صورة المؤشر على الشاشة
    public Camera mainCamera;                 // كاميرا اللعبة
    public Transform pointTransform;          // النقطة الفعلية للتصويب

    // ======= كود الصوت محفوظ للتفعيل لاحقًا =======
    /*
    public float detectionThreshold = 0.1f;   // شدة الصوت
    private AudioClip micClip;
    private const int sampleSize = 128;
    */

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        // ======= كود الصوت محفوظ للتفعيل لاحقًا =======
        /*
        if (Microphone.devices.Length > 0)
            micClip = Microphone.Start(null, true, 1, 44100);
        else
            Debug.LogWarning("No microphone detected!");
        */
    }

    void Update()
    {
        // ======= كود الصوت للتفعيل لاحقًا =======
        /*
        if (micClip != null)
        {
            float[] samples = new float[sampleSize];
            int pos = Microphone.GetPosition(null) - sampleSize + 1;
            if (pos >= 0)
            {
                micClip.GetData(samples, pos);

                float level = 0f;
                foreach (float s in samples) level += Mathf.Abs(s);
                level /= sampleSize;

                if (level > detectionThreshold && SayTriggerWord())
                {
                    Shoot();
                }
            }
        }
        */

        // مؤقت: نضغط Space للتجربة
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (pointTransform == null) return;

        // البحث عن أقرب Duck للنقطة
        GameObject[] ducks = GameObject.FindGameObjectsWithTag("Duck");
        if (ducks.Length == 0) return;

        GameObject closest = null;
        float minDist = Mathf.Infinity;
        Vector3 currentPos = pointTransform.position;

        foreach (GameObject duck in ducks)
        {
            float dist = Vector3.Distance(currentPos, duck.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = duck;
            }
        }

        if (closest != null)
        {
            Debug.Log("Duck hit!");

            // نقل المؤشر + النقطة لمكان البطه
            Vector3 duckPos = closest.transform.position;
            pointTransform.position = duckPos;

            if (cursorImage != null)
            {
                Vector3 screenPos = mainCamera.WorldToScreenPoint(duckPos);
                cursorImage.position = screenPos;
            }

            // تقتل البطه
            Duck duck = closest.GetComponent<Duck>();
            if (duck != null)
            {
                duck.Die(KillType.Voice); // يزيد الفلوس
            }

        }
    }

    // ======= SayTriggerWord() لو تفعّل الصوت لاحقًا =======
    /*
    bool SayTriggerWord()
    {
        // هنا تضيف كود التعرف على كلمة Moti من المايكروفون
        return false;
    }
    */
}
