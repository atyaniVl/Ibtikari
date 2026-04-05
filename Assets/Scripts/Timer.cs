using System.Collections;
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    float timeRemaining, startTime;
    bool isTimerRunning = false;
    public static Timer instance;
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] Color normalCol;
    [SerializeField] Color final_15sec_Col;
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(instance);
    }

    void Start()
    {
        timeText.color = normalCol;
        startTimer(60);
    }
    public void startTimer(int sec)
    {
        isTimerRunning = true;
        startTime = sec;
        timeRemaining = sec;
        StartCoroutine(timer());
        //SoundManager.instance.timerSound();
    }
    public void stopTimer(bool isWin)
    {
        StopCoroutine(timer());
        PlayerMovement.instance.canMove = false;
        isTimerRunning = false;
        if (string.IsNullOrEmpty(SavedData.instance.currentPlayerName))
        {
            Debug.LogError("Player name is not set!");
            return;
        }
        if (isWin)
        {
            //float minutes = Mathf.FloorToInt(timeRemaining / 60), second = Mathf.FloorToInt(timeRemaining % 60);
            Debug.Log("player score saved");
            SavedData.instance.AddPlayer((int)(startTime-timeRemaining));
            PlayerPrefs.Save();
            Scene_Manager.instance.LoadWinScene();
        }
        else
        {
            SavedData.instance.AddPlayer((int)startTime+1);
            PlayerPrefs.Save();
            Scene_Manager.instance.LoadLoseScene();
        }
        //SoundManager.instance.timerSoundEnd();
    }

    IEnumerator timer()
    {
        while (isTimerRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= 1;
                if (timeRemaining < 15)
                {
                    timeText.color = final_15sec_Col;
                }
                else
                {
                    timeText.color = normalCol;
                }
                displayTime(timeRemaining);
            }
            else
            {
                print("time out");
                timeText.color = final_15sec_Col;
                displayTime(timeRemaining);
                stopTimer(false);
                //SoundManager.instance.timeoutSound();
            }
            yield return new WaitForSeconds(1);
        }
        yield return 0;
    }
    void displayTime(float timeToDisplay)
    {
        float minutes = Mathf.FloorToInt(timeToDisplay / 60), second = Mathf.FloorToInt(timeToDisplay % 60);
        timeText.text = string.Format("{0:00}:{1:00}", minutes, second);
    }
}
