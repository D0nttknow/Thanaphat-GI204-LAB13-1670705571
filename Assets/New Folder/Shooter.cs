using UnityEngine;
using UnityEngine.InputSystem;

public class Shooter : MonoBehaviour
{
    public Transform shootPoint;
    public GameObject target;
    public Rigidbody2D bulletPrefab;
    public float timeToTarget = 1f;
    public LayerMask hitMask = ~0; // ชนทุกเลเยอร์ (ปรับได้)

    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void Start()
    {
        Cursor.visible = false;
    }

    void Update()
    {
        if (cam == null) return;
        if (Mouse.current == null) return;

        Vector2 mouseScreen = Mouse.current.position.ReadValue();

        // ScreenToWorldPoint ต้องมี z เป็น "ระยะจากกล้องถึงระนาบที่เราอยากได้"
        float zDistance = -cam.transform.position.z; // ถ้ากล้องอยู่ z = -10 จะได้ 10
        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, zDistance));
        worldPos.z = 0f;

        if (target != null)
            target.transform.position = worldPos;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            RaycastHit2D hit = Physics2D.Raycast(cam.transform.position, (worldPos - cam.transform.position).normalized, Mathf.Infinity, hitMask);

            Debug.DrawLine(cam.transform.position, worldPos, Color.red, 1f);

            if (hit.collider == null)
            {
                Debug.Log("No hit (raycast did not hit any 2D collider).");
                return;
            }

            Debug.Log($"Hit {hit.collider.gameObject.name} at {hit.point}");

            Vector2 v = CalculateProjectileVelocity(shootPoint.position, hit.point, timeToTarget);

            Rigidbody2D bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
            bullet.linearVelocity = v; // ถ้า property นี้ใช้ไม่ได้ ให้เปลี่ยนเป็น bullet.velocity = v;
        }
    }

    Vector2 CalculateProjectileVelocity(Vector2 origin, Vector2 target, float time)
    {
        Vector2 d = target - origin;
        return new Vector2(d.x / time, (d.y / time) + 0.5f * Mathf.Abs(Physics2D.gravity.y) * time);
    }
}