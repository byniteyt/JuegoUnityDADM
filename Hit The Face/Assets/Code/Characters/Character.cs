using UnityEngine;

public abstract class Character : MonoBehaviour
{
    protected int life = 100;

    public virtual void TakeDamage(int damage)
    {
        life -= damage;

        if (life <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}
