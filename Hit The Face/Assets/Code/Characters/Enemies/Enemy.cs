using System.Collections;
using UnityEngine;

public class Enemy : Character
{
    [Header("Attack")]
    [SerializeField] protected float delayAttack;

    [Header("Movement")]
    [SerializeField] protected float moveRadius = 5f;
    [SerializeField] protected float moveInterval = 3f;
    [SerializeField] protected float moveSpeed = 2f;

    Player target;
    Vector3 moveTarget;
    bool isMoving = false;

    private Animator animator;
    private bool isDead = false;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        target = Player.Instance;

        StartCoroutine(Attack());
        StartCoroutine(RandomMovement());

        
    }

    IEnumerator Attack()
    {
        while (true)
        {
            yield return new WaitForSeconds(delayAttack);
            Debug.Log("Enemy attacks!");
        }
    }

    IEnumerator RandomMovement()
    {
        while (true)
        {
            // Generar punto aleatorio alrededor de su posición actual
            Vector2 randomPoint = Random.insideUnitCircle * moveRadius;

            moveTarget = transform.position + new Vector3(
                randomPoint.x,
                0,
                randomPoint.y
            );

            isMoving = true;

            // Esperar X segundos antes de elegir otro punto
            yield return new WaitForSeconds(moveInterval);

        }
    }

    protected override void Die()
    {
        if (isDead) return;

        isDead = true;

        StopAllCoroutines();

        Debug.Log("EL ENEMIGO HA MUERTO");

        animator.SetTrigger("Die");
    }

    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    void Update()
    {
        if (isDead) return;
        // Mirar al jugador
        if (target != null)
        {
            transform.LookAt(target.transform);
        }

        // Moverse hacia el punto aleatorio
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                moveTarget,
                moveSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, moveTarget) < 0.1f)
            {
                isMoving = false;
            }
        }
    }
}