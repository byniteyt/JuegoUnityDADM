using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

public class PreloadAssets : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;


    private AsyncOperationHandle<IList<Object>> preloadHandle;

    //public event EventHandler LoadGame;

    public static PreloadAssets Instance;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);

        LoadGame();
    }

    async void LoadGame()
    {
        // 1. Cargar todos los assets con etiqueta Preload
        preloadHandle = Addressables.LoadAssetsAsync<Object>(
            "Preload",
            null
        );

        await preloadHandle.Task;

        if (preloadHandle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError("Error cargando los Addressables");
            return;
        }

        Debug.Log($"Todos los assets están cargados.\n" +
            $"Se han cargado {preloadHandle.Result.Count} assets");

        StartCoroutine(StartGame());
    }


    IEnumerator StartGame()
    {
        //text.text = "Iniciando el juego...";

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene("MainMenu");
    }

    public void TextInfo(string t)
    {
        text.text = t;
    }
}
