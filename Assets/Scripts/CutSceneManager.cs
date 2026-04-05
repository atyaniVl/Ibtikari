using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
public class CutSceneManager : MonoBehaviour
{
    [SerializeField] int cutSceneID;
    PlayableDirector playableDirector;
    [SerializeField] GameObject UI;
    [SerializeField] Animator Panel;
    void Start()
    {
        playableDirector = GetComponent<PlayableDirector>();
        if (playableDirector != null)
        {
            playableDirector.stopped += OnCutsceneEnd;
        }
        if(UI is not null)
        {
            UI.SetActive(false);
        }
    }

    void OnCutsceneEnd(PlayableDirector director)
    {
        if (director == playableDirector)
        {
            Debug.Log("Cutscene finished!");
            switch (cutSceneID)
            {
                case 1: //load game
                    {
                        Scene_Manager.instance.LoadGameScene();
                        break;
                    }
                case 2://show score
                    {
                        UI.SetActive(true);
                        Panel.SetTrigger("half fade in");
                        break;
                    }
            }
        }
    }

    void OnDestroy()
    {
        if (playableDirector != null)
        {
            playableDirector.stopped -= OnCutsceneEnd;
        }
    }
}
