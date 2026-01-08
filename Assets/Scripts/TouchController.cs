using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class TouchController : MonoBehaviour
{
    public RectTransform cursorImage;     // صورة المؤشر على الشاشة
    public Camera mainCamera;             // كاميرا اللعبة

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Update()
    {
        UpdateCursorPosition();

        // ❌ إذا المؤشر فوق UI لا تطلق
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }


    void UpdateCursorPosition()
    {
        // موقع الماوس/اللمس
        Vector3 mousePos = Input.mousePosition;

        // نحرك صورة المؤشر (UI)
        if (cursorImage != null)
            cursorImage.position = mousePos;
    }

    void Shoot()
    {
        // نحول موقع المؤشر للشاشة إلى العالم
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));

        // فحص إذا البطه موجودة في النقطة
        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        if (hit != null && hit.CompareTag("Duck"))
        {
            Debug.Log("Duck hit by Touch!");
            Duck duck = hit.GetComponent<Duck>();
            if (duck != null)
            {
                duck.Die(KillType.Touch); // يزيد الفلوس
            }

        }
    }
}
