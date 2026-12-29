using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class EnemyAttack : MonoBehaviour
{
    private int delayAttack;

    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        StartCoroutine(Attack());
    }

    IEnumerator Attack()
    {
        while (true)
        {
            delayAttack = Random.Range(3, 8);
            yield return new WaitForSeconds(delayAttack);
            animator.SetBool("isAttacking", true);
            yield return new WaitForSeconds(1.0f);

            Debug.Log("Enemy attacks!");
            Addressables.InstantiateAsync(
                "EnemyBullet",
                transform.position,
                Quaternion.identity
                ).Completed += handle =>
                {
                    if (handle.Status == AsyncOperationStatus.Succeeded)
                    {
                        handle.Result.GetComponent<EnemyBullet>().SetDirection(Camera.main.transform.position - transform.position);
                        Debug.Log("Enemy shot instantiated successfully!");
                    }
                };
            animator.SetBool("isAttacking", false);
        }
    }
}
