using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EnemyGenerator : MonoBehaviour
{
    int index = 0;
    int delayTime = 2;

    private void Awake()
    {
        Addressables.LoadAssetAsync<RawImage>("Clippy");
    }

    void Start()
    {
        StartCoroutine(GenerateEnemies());
    }
    IEnumerator GenerateEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(delayTime);
            Addressables.InstantiateAsync("Clippy", transform.position, Quaternion.identity);
            //transform.GetChild(index).gameObject.SetActive(true);
            index++;
            while (index >= transform.childCount)
            {
                yield return new WaitForEndOfFrame();
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
