using UnityEngine;

public abstract class Character : MonoBehaviour
{
    protected int life = 100;

    public void TakeDamage(int damage)
    {
        life -= damage;
        if (life <= 0)
        {
            Destroy(gameObject);
            //Die();
        }
    }
}
