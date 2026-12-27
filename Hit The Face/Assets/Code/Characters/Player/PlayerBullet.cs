using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    Vector3 direction;
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 4f;
    private void Awake()
    {
        Destroy(gameObject, lifetime); // Destroy the bullet after its lifetime to prevent memory leaks
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<Rigidbody>().linearVelocity = direction * speed;
    }
    public void SetDirection(Vector3 dir)
    {
        direction = dir;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Implement logic for when the bullet hits an enemy
            Debug.Log("Bullet hit an enemy!");
            Destroy(other.gameObject); // Destroy the enemy on impact
            Destroy(this.gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            // Implement logic for when the bullet hits an enemy
            Debug.Log("Bullet hit an enemy!");
            Destroy(collision.gameObject); // Destroy the enemy on impact
            Destroy(this.gameObject);
        }
    }
}
