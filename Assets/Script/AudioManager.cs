using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance { get; private set; }

    [Header("-----------audio source----------")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    [Header("-----------SFX source------------")]
    public AudioClip background;
    public AudioClip move;
    public AudioClip block;
    public AudioClip faded;


    public void Awake()
    {
        instance = this;
    }

    void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PlaySFX(string soundName)
    {
        AudioClip clip = null;

        switch (soundName)
        {
            case "move":
                clip = move;
                break;
            case "block":
                clip = block;
                break;
            case "faded":
                clip = faded;
                break;
        }

        if (clip != null)
        {
            SFXSource.PlayOneShot(clip);
        }
    }

}