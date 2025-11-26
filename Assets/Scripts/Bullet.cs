using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float damage = 2f;

    Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.velocity = transform.up * speed;

        Destroy(gameObject, 3f); // auto destroy after 3 sec
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if hit enemy with HealthSystem
        HealthSystem health = collision.GetComponent<HealthSystem>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }

        Destroy(gameObject); // destroy bullet
    }
}
