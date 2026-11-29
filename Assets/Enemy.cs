using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int damage = 1;
    [SerializeField] private Color deadColor = Color.gray;
    [SerializeField] private float deadMass = 3f;

    private bool isDead;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (sr != null) sr.color = deadColor;

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.mass = deadMass;
        rb.freezeRotation = true;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;

        PlayerHealth player = collision.collider.GetComponent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}