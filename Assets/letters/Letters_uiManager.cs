using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Letters_uiManager : MonoBehaviour
{
    [SerializeField] List<Letter> letters;
    [SerializeField] List<Image> images;
    int doneLetters;

    public void OnLetterTrigger(GameObject triggeredLetter)
    {
        int index = 0;
        foreach (Letter L in letters)
        {
            //print(triggeredLetter.tag == L.letter.ToString());
            if(triggeredLetter.tag == L.letter.ToString())
            {
                print(index);
                images[index].sprite = letters[index].letterImage_lighten;
                doneLetters++;
            }
            index++;
        }
        if(doneLetters == images.Count)
        {
            Timer.instance.stopTimer(true);
        }
    }
    private void Awake()
    {
        for (int i = 0; i < images.Count; i++)
        {
            images[i].sprite = letters[i].letterImage_notLighten;
        }
    }
}
