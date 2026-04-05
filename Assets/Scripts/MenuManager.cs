using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField] GameObject top10;
    void Start()
    {
        top10.SetActive(false);
    }
    public void Top10Trigger()
    {
        top10.SetActive(!top10.activeSelf);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
