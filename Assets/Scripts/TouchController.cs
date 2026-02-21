using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class TouchController : MonoBehaviour
{
    public RectTransform cursorImage;     // صورة القناصة على الشاشة
    public Camera mainCamera;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Update()
    {
        UpdateCursorPosition();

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
        Vector3 mousePos = Input.mousePosition;

        if (cursorImage != null)
            cursorImage.position = mousePos;
    }

    void Shoot()
    {
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f));

        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        if (hit != null && hit.CompareTag("Duck"))
        {
            Debug.Log("Duck hit by Touch!");
            Duck duck = hit.GetComponent<Duck>();
            if (duck != null)
            {
                duck.Die(KillType.Touch);
            }

        }
    }
}
