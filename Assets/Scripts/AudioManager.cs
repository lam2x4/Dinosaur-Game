using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource effectSource;
    [SerializeField]
    private AudioClip jumpClip;

    [SerializeField]
    private AudioClip tapClip;

    [SerializeField]
    private AudioClip hurtClip;

    [SerializeField]
    private AudioClip crackEggClip;

    [SerializeField]
    private AudioClip collectingCoinClip;

    [SerializeField]
    private AudioClip itemPickUpClip;

    [SerializeField]
    private AudioClip duckClip;
    private bool hasPlayEffectSound = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Awake()
    {
        if (instance == null)
            instance = this;
    }

    public bool HasPlayEffectSound()
    {
        return hasPlayEffectSound;
    }
    public void SetHasPlayEffectSound(bool value)
    {
        hasPlayEffectSound = value;
    }
    void Start()
    {
        effectSource.Stop();
        hasPlayEffectSound = true;
    }

    public void PlayJumpClip()
    {
        effectSource.PlayOneShot(jumpClip);
    }

    public void PlayTapClip()
    {
        effectSource.PlayOneShot(tapClip);
    }

    public void PlayHurtClip()
    {
        effectSource.PlayOneShot(hurtClip);
    }

    public void PlayCrackEggClip()
    {
        effectSource.PlayOneShot(crackEggClip);
    }

    public void PlayColletingCoin()
    {
        effectSource.PlayOneShot(collectingCoinClip);
    }

    public void PlayItemPickUp()
    {
        effectSource.PlayOneShot(itemPickUpClip);
    }

    public void PlayDuckClip()
    {
        effectSource.PlayOneShot(duckClip);
    }



}
