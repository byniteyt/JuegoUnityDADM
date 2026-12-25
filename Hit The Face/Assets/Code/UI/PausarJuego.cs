using UnityEngine;

public class PausarJuego : MonoBehaviour
{
    public GameObject menuPause;
    public bool juegoPausado = false;

    public void Reanudar()
    {
        menuPause.SetActive(false);
        Time.timeScale = 1.0f;
        juegoPausado = false;
    }

    //Pauso el juego por completo
    public void Pausar()
    {
        menuPause.SetActive(true);
        Time.timeScale = 0f;
        juegoPausado = true;
    }
}
