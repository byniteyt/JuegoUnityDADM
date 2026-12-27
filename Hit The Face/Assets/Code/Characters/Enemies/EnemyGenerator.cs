using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnemyGenerator : MonoBehaviour
{
    int index = 0;
    [SerializeField] int delayTime = 2;
    int enemyMax = 10;

    private void Awake()
    {
        //Addressables.LoadAssetAsync<RawImage>("Clippy");
    }

    void Start()
    {
        enemyMax = 10;
        StartCoroutine(GenerateEnemies());
    }
    private IEnumerator GenerateEnemies()
    {
        while (index<=enemyMax)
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

            Addressables.InstantiateAsync(
                "Clippy"
            ).Completed += handle =>
            {
                if (handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                {
                    Transform rect = handle.Result.GetComponent<Transform>();

                    //rect.anchoredPosition = randomPosition;
                    rect.position = randomPosition;
                    rect.localScale = Vector3.one;
                }
            };
            index++;
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
