using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class Shot : MonoBehaviour
{
    public GameObject[] bullet;
    public GameObject[] noBullet;
    public int bullets = 6;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Disparar()
    {
        if (bullets > 0)
        {
            bullets--;
            bullet[bullets].SetActive(false);
            noBullet[bullets].SetActive(true);
            // Implement attack logic here
            Debug.Log("Player attacks!");
            Addressables.InstantiateAsync(
                    "PlayerShot",
                    Camera.main.transform.position,
                    Quaternion.identity
                ).Completed += handle =>
                {
                    if (handle.Status == AsyncOperationStatus.Succeeded)
                    {
                        handle.Result.GetComponent<PlayerBullet>().SetDirection(Camera.main.transform.forward);
                        Debug.Log("Player shot instantiated successfully!");
                    }
                };
        }

    }
}
