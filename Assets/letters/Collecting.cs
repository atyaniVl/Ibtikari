using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collecting : MonoBehaviour
{
    [SerializeField] Letters_uiManager letterUI;
    void Start()
    {
        if (letterUI is null)
            Debug.LogError("letterUI in collecting is null");
    }

    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        letterUI.OnLetterTrigger(other.gameObject);
        //implement sound
        PlayerSoundManager.instance.PlayerCollectSFX();
        Destroy(other.gameObject);
    }
}
