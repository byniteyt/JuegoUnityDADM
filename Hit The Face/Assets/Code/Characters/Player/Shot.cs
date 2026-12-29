using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class Shot : MonoBehaviour
{
    public GameObject[] bullet;
    public GameObject[] noBullet;
    public int bullets = 6;

    [SerializeField] float delayCheck = 0.2f;
    float sensibilidad = 0.5f;
    float ultimoMovimiento = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ultimoMovimiento = Input.acceleration.z;
        StartCoroutine(OnShake());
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

    IEnumerator OnShake()
    {
        yield return new WaitForSeconds(delayCheck);
        float diferencia = Input.acceleration.z - ultimoMovimiento;
        if (diferencia > sensibilidad)
        {
            Reload();
        }
        /*
        else if (diferencia < -sensibilidad)
        {
            Dash();
            ultimoMovimiento = Time.time;
        }*/
        ultimoMovimiento = Input.acceleration.z;
        StartCoroutine(OnShake());
    }

    void Reload()
    {
        bullets = 6;
        for (int i = 0; i < bullets; i++)
        {
            bullet[i].SetActive(true);
            noBullet[i].SetActive(false);
        }
    }
}
