using UnityEngine;
using UnityEngine.UI;

public class VoiceController : MonoBehaviour
{
    [Header("Voice Settings")]
    public float detectionThreshold = 0.12f; // حساسية الصوت
    public float silenceTime = 0.15f;        // زمن السكون بين المقاطع
    public float maxInterval = 0.6f;          // أقصى زمن للكلمة

    [Header("Aim Settings")]
    public RectTransform cursorImage;
    public Camera mainCamera;
    public Transform pointTransform;

    private AudioClip micClip;
    private const int sampleSize = 128;

    // متغيرات النمط الصوتي
    private float lastSoundTime;
    private int soundCount;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (Microphone.devices.Length > 0)
            micClip = Microphone.Start(null, true, 1, 44100);
        else
            Debug.LogWarning("No microphone detected!");
    }

    void Update()
    {
        if (micClip != null)
        {
            float[] samples = new float[sampleSize];
            int pos = Microphone.GetPosition(null) - sampleSize;
            if (pos >= 0)
            {
                micClip.GetData(samples, pos);

                float level = 0f;
                foreach (float s in samples)
                    level += Mathf.Abs(s);
                level /= sampleSize;

                Debug.Log("Mic Level: " + level);


                if (level > detectionThreshold)
                {
                    if (Time.time - lastSoundTime > silenceTime)
                        soundCount++;

                    lastSoundTime = Time.time;
                }

                if (SayTriggerWord())
                {
                    Shoot();
                }
            }
        }

        // زر تجريبي
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    bool SayTriggerWord()
    {
        // نمط صوتي قريب من "mo-ti"
        if (soundCount >= 2 && Time.time - lastSoundTime < maxInterval)
        {
            soundCount = 0;
            return true;
        }

        // إعادة التصفير إذا طال الوقت
        if (Time.time - lastSoundTime > maxInterval)
            soundCount = 0;

        return false;
    }

    void Shoot()
    {
        if (pointTransform == null) return;

        GameObject[] ducks = GameObject.FindGameObjectsWithTag("Duck");
        if (ducks.Length == 0) return;

        GameObject closest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject duck in ducks)
        {
            float dist = Vector3.Distance(pointTransform.position, duck.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = duck;
            }
        }

        if (closest != null)
        {
            Vector3 duckPos = closest.transform.position;
            pointTransform.position = duckPos;

            if (cursorImage != null)
                cursorImage.position = mainCamera.WorldToScreenPoint(duckPos);

            Duck duck = closest.GetComponent<Duck>();
            if (duck != null)
                duck.Die(KillType.Voice);
        }
    }
}
