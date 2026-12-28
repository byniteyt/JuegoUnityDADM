using UnityEngine;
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
        health.fillAmount = vidaActual / vidaMax;
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Player lose healt!");
        vidaActual -= 10.0f;
    }
}
