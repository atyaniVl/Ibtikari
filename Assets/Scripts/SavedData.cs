using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SavedData : MonoBehaviour
{
    [SerializeField] TMP_InputField playerNameInput;
    [SerializeField] TextMeshProUGUI playerData;
    [SerializeField] bool playerWin;
    public List<string> playerNames = new List<string>();
    public List<int> playerScores = new List<int>();
    public string currentPlayerName { get; private set;}
    int currentPlayerScore;
    public static SavedData instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
            Destroy(instance);
    }
    public void SaveNewName()
    {
        currentPlayerName = playerNameInput.text;
            if (string.IsNullOrEmpty(currentPlayerName))
            {
                currentPlayerName = "#no name#";
            }
        // Save just the current name (we'll add it to the list at the end with the score)
        PlayerPrefs.SetString("CurrName", currentPlayerName);
        PlayerPrefs.Save();
        Debug.Log("Saved Current Player Name: " + currentPlayerName);  // Debug log
    }
    public void AddPlayer(int score)
    {
            playerNames.Add(currentPlayerName);
            currentPlayerScore = score;
            playerScores.Add(score);
            PlayerPrefs.SetString("PlayerNames", string.Join(",", playerNames));
            PlayerPrefs.SetString("CurrScore", currentPlayerScore.ToString());
            PlayerPrefs.SetString("PlayerScores", string.Join(",", playerScores));
            PlayerPrefs.Save();
    }
    public int GetPlayerScore(int index)
    {
        if (index >= 0 && index < playerScores.Count)
        {
            return playerScores[index];
        }
        return -1;
    }

    public void LoadPlayerData()
    {
        if (PlayerPrefs.HasKey("PlayerNames"))
        {
            string currName = PlayerPrefs.GetString("CurrName");
            currentPlayerName = currName;
            string savedNames = PlayerPrefs.GetString("PlayerNames");
            playerNames = new List<string>(savedNames.Split(','));
        }

        if (PlayerPrefs.HasKey("PlayerScores"))
        {
            int currScore = int.Parse(PlayerPrefs.GetString("CurrScore"));
            currentPlayerScore = currScore;
            string savedScores = PlayerPrefs.GetString("PlayerScores");
            playerScores = new List<int>(System.Array.ConvertAll(savedScores.Split(','), int.Parse));

        }
    }
    public void ShowLastPlayerData()
    {
        if (playerData is null) return;
        if (playerWin)
        {
            string statement =string.Format("congrats {0} you win! and your score is \n {1:00}:{2:00}", currentPlayerName, Mathf.FloorToInt(currentPlayerScore / 60), Mathf.FloorToInt(currentPlayerScore % 60));
            playerData.text = statement;
        }
        else
        {
            string statement = string.Format("unfortunately {0} you lose, but you can win next time", currentPlayerName);
            playerData.text = statement;
        }
    }
    public void DeleteData()
    {
        // Clear the lists in memory
        playerNames.Clear();
        playerScores.Clear();

        // Delete PlayerPrefs data
        PlayerPrefs.DeleteKey("PlayerNames");
        PlayerPrefs.DeleteKey("PlayerScores");
        PlayerPrefs.DeleteKey("CurrName");
        PlayerPrefs.DeleteKey("CurrScore");
        PlayerPrefs.Save();

        Debug.Log("All player data deleted.");

        // Optionally, you can also call LoadPlayerData to reset the lists from PlayerPrefs
        LoadPlayerData(); // This will reload any remaining data (should be empty now)
        GetComponent<ScoreManager>().DisplayTop10Players();
    }
    void Start()
    {
        string currName = PlayerPrefs.GetString("CurrName");
        currentPlayerName = currName;
        Debug.Log("player data will loaded now");
        LoadPlayerData();
        print(currentPlayerName);
        ShowLastPlayerData();
    }
}
