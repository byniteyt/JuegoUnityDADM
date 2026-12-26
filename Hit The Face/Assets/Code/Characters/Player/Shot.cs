using UnityEngine;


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
        }

    }
}
