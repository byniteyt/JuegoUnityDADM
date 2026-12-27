using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class EnemyAttack : MonoBehaviour
{
    private int delayAttack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Attack());
    }

    IEnumerator Attack()
    {
        while (true)
        {
            delayAttack = Random.Range(3, 8);
            yield return new WaitForSeconds(delayAttack);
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
        }
    }
}
