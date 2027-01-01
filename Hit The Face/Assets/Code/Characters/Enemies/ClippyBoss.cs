using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ClippyBoss : Character
{
    [Header("Boss Health")]
    [SerializeField] private Image healthBar;
    [SerializeField] private int maxLife = 500;

    private Animator animator;
    private bool isDead = false;

    void Start()
    {
        life = maxLife;
        animator = GetComponent<Animator>();

        healthBar.fillAmount = 1f;

        // Aquí iniciaremos su ataque.
    }

    public override void TakeDamage(int damage)
    {
        if (isDead) return;

        life -= damage;

        healthBar.fillAmount = (float)life / maxLife;

        if (life <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Damaged");
        }
    }

    protected override void Die()
    {
        if (isDead) return;

        isDead = true;

        Destroy(gameObject);
    }
}
