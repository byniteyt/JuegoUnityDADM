using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public Image health;
    public float vidaActual;
    public float vidaMax;

    public void Start()
    {
        vidaMax = 100.0f;
        vidaActual = vidaMax;
    }
    public void Update()
    {
        if (vidaActual <= 0)
        {
            SceneManager.LoadScene(3);
        }
        health.fillAmount = vidaActual / vidaMax;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            Debug.Log("Player lose health!");
            vidaActual -= 10.0f;
        }
        
    }
}
