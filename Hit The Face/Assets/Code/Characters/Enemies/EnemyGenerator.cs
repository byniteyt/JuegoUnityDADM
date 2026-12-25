using System.Collections;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    int index = 0;
    int delayTime = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    IEnumerator GenerateEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(delayTime);
            transform.GetChild(index).gameObject.SetActive(true);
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
