using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI listText;
    public void DisplayTop10Players()
    {
        if(SavedData.instance.playerNames.Count > 0)
        {
            listText.text = "";
            var topPlayers = SavedData.instance.playerNames
                .Select((name, index) => new { Name = name, Score = SavedData.instance.playerScores[index] })
                .Where(player => player.Score <=60)
                .OrderBy(player => player.Score) // Sort by score in descending order
                .Take(10); // Get top 10 players
            Debug.Log("top 10");
            foreach (var player in topPlayers)
            {
                listText.text += string.Format("{0} \t {1:00}:{2:00} \n", player.Name,Mathf.FloorToInt(player.Score / 60), Mathf.FloorToInt(player.Score % 60));
                Debug.Log($"Player: {player.Name}, Score: {player.Score}");
            }
        }
        else
        {
            Debug.Log("no list exists");
            listText.text = "no list exists";
        }
    }
}
