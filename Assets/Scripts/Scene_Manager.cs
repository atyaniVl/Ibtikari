using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Scene_Manager : MonoBehaviour
{
    public static Scene_Manager instance;
    [SerializeField] Animator blackPanelAnim;
    private void Awake()
    {
        if (instance != null)
            Destroy(this);
        else
            instance = this;
    }
    void Start()
    {
        blackPanelAnim.SetTrigger("Fade out");
    }
    public void LoadStartScene()
    {
        LoadScenes("Start");
    }
    public void LoadGameScene()
    {
        LoadScenes("Game");
    }
    public void LoadWinScene()
    {
        Debug.Log("you win");
        StartCoroutine(Delayer("Win"));
    }
    public void LoadLoseScene()
    {
        Debug.Log("you lose");
        StartCoroutine(Delayer("Lose"));
    }
    public void LoadMainMenuScene()
    {
        LoadScenes("MainMenu");
    }
    void LoadScenes(string scene_name)
    {
        Debug.Log("load scene");
        StartCoroutine(fadeTimer(scene_name));
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    IEnumerator fadeTimer(string scene_name)
    {
        Debug.Log("fade coroutine");
        blackPanelAnim.SetTrigger("Fade in");
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(scene_name);
    }
    IEnumerator Delayer(string scene_name)
    {
        Debug.Log("start delay for 2 sec");
        yield return new WaitForSeconds(2);
        StartCoroutine(fadeTimer(scene_name));
    }

}
