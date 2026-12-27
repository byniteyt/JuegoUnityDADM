using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    Vector3 direction;
    [SerializeField] private float speed = 20f;

    void Start()
    {

    }
    public void SetDirection(Vector3 dir)
    {
        GetComponent<Rigidbody>().linearVelocity = dir.normalized * speed;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MainCamera"))
        {
            // Implement logic for when the bullet hits an enemy
            Debug.Log("Enemy hit Player!");
            Destroy(this.gameObject);
        }
    }
}
