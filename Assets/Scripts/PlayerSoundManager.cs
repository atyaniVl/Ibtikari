using UnityEngine;

public class PlayerSoundManager : MonoBehaviour
{
    [SerializeField] AudioClip walkSound;
    [SerializeField] AudioClip jumpSound;
    [SerializeField] AudioClip collectSound;
    [SerializeField] AudioClip winSound;
    [SerializeField] AudioClip loseSound;
    [SerializeField] AudioClip hover;
    [SerializeField] AudioClip click;
    [SerializeField] AudioClip clear;


    private AudioSource audioSource;
    public static PlayerSoundManager instance;
    private void Awake()
    {
        if (instance != null)
            Destroy(instance);
        else
            instance = this;
        audioSource = GetComponent<AudioSource>();
    }
    public void ClickSFX()
    {
        Debug.Log("btn sound");
        audioSource.PlayOneShot(click);
    }
    public void HoverSFX()
    {
        Debug.Log("btn sound");
        audioSource.PlayOneShot(hover);
    }
    public void ClearSFX()
    {
        Debug.Log("btn sound");
        audioSource.PlayOneShot(clear);
    }

   public void PlayWalkSFX()
    {
        audioSource.PlayOneShot(walkSound);
    }

    public void PlayerCollectSFX()
    {
        audioSource.PlayOneShot(collectSound);
    }
    public void PlayerJumpFX2()
    {
        audioSource.PlayOneShot(jumpSound);
    }
}
