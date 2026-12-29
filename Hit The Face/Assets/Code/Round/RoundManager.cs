using UnityEngine;

public class RoundManager : MonoBehaviour
{
    public static RoundManager instance;
    public static RoundManager GetInstance()
    {
        if (instance == null)
        {
            instance = FindFirstObjectByType<RoundManager>();
            if (instance == null)
            {
                GameObject obj = new GameObject("RoundManager");
                instance = obj.AddComponent<RoundManager>();
            }
        }
        return instance;
    } 
    int currentRound = 0;
    [SerializeField] int totalRounds = 5;
    public void StartNextRound()
    {
        if (currentRound < totalRounds)
        {
            currentRound++;
            Debug.Log("Starting round " + currentRound);
            // Implement logic to start the next round
        }
        else
        {
            Debug.Log("All rounds completed!");
            // Implement logic for when all rounds are completed
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

}
