using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class Combat : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Attack()
    {
        // Implement attack logic here
        Debug.Log("Player attacks!");
        Addressables.InstantiateAsync(
                "PlayerShot"
            ).Completed += handle =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    handle.Result.GetComponent<PlayerBullet>().SetDirection(transform.forward);
                    Debug.Log("Player shot instantiated successfully!");
                }
            };
    }
}
