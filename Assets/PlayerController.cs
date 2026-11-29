using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Проверка земли")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Стрельба")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletForce = 15f;
    [SerializeField] private float fireCooldown = 0.3f;

    private Rigidbody2D rb;
    private Collider2D col;
    private float moveInput;
    private bool isGrounded;
    private float nextFireTime;
    private int facing = 1; // 1 - вправо, -1 - влево

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    private void Update()
    {
        moveInput = Input.GetAxis("Horizontal");

        if (moveInput > 0.01f) facing = 1;
        else if (moveInput < -0.01f) facing = -1;
        transform.localScale = new Vector3(facing, 1, 1);

Bounds b = col.bounds;
Vector2 boxCenter = new Vector2(b.center.x, b.min.y - 0.05f);
Vector2 boxSize = new Vector2(b.size.x * 0.9f, 0.1f);
Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f);
isGrounded = false;
foreach (var h in hits)
{
    if (h != col && !h.isTrigger && h.GetComponent<Bullet>() == null)
    {
        isGrounded = true;
        break;
    }
}

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    private void FixedUpdate()
    {
        Vector2 v = rb.linearVelocity;
        v.x = moveInput * moveSpeed;
        rb.linearVelocity = v;
    }

    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Physics2D.IgnoreCollision(bullet.GetComponent<Collider2D>(), col);

        bullet.GetComponent<Rigidbody2D>()
              .AddForce(Vector2.right * facing * bulletForce, ForceMode2D.Impulse);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}