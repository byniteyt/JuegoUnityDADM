using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnemyGenerator : MonoBehaviour
{
    int spawnedEnemies = 0;
    int requestedEnemies = 0;

    [SerializeField] int delayTime = 2;
    [SerializeField] int enemyMax = 10;

    [Header("Boss")]
    [SerializeField] private string bossAddress = "ClippyBoss";
    [SerializeField] private Vector3 bossPosition;
    [SerializeField] private TextMeshProUGUI bossMessage;

    bool bossStarted = false;

    void Start()
    {
        //enemyMax = 10;
        StartCoroutine(GenerateEnemies());
    }
    private IEnumerator GenerateEnemies()
    {
        while (spawnedEnemies<enemyMax)
        {
            yield return new WaitForSeconds(delayTime);

            /*Vector3 randomPosition = new Vector3(
                 Random.Range(-500f, 500f),
                 Random.Range(-300f, 300f),
                 Random.Range(-300f, 300f)
             );*/

            Vector3 randomPosition = new Vector3(
                Random.Range(-6f, 6f),
                Random.Range(-3f, 3f),
                Random.Range(0f, 10f)
            );

            requestedEnemies++;

            Addressables.InstantiateAsync(
                "Clippy"
            ).Completed += handle =>
            {
                if (handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                {
                    spawnedEnemies++;
                    Transform rect = handle.Result.GetComponent<Transform>();

                    if (spawnedEnemies == enemyMax && !bossStarted)
                    {
                        bossStarted = true;
                        StartCoroutine(ShowBossMessage());
                    }

                    //rect.anchoredPosition = randomPosition;
                    /*rect.position = randomPosition;
                    rect.localScale = Vector3.one;*/
                }
            };
            spawnedEnemies++;
        }

        IEnumerator ShowBossMessage()
        {
            bossMessage.gameObject.SetActive(true);
            bossMessage.text = "¡VIENE EL JEFE!";

            yield return new WaitForSeconds(3f);

            bossMessage.gameObject.SetActive(false);

            Addressables.InstantiateAsync(
                bossAddress,
                bossPosition,
                Quaternion.identity
            ).Completed += handle =>
            {
                if (handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                {
                    Debug.Log("¡CLIPPY BOSS HA APARECIDO!");
                }
            };
        }
    }

    void Update()
    {
        
    }
}
