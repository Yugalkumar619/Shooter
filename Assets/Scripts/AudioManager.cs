using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource foregroundAudioSource;
    [SerializeField] private AudioClip shootSFX, exploeSFX, buttonClick, gameover;

    public static AudioManager instance;

    private void Awake()
    {
        DontDestroyOnLoad(foregroundAudioSource);

        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(foregroundAudioSource);
        }
    }

    public void PlaySFX(string name)
    {
        switch (name)
        {
            case "button":
                foregroundAudioSource.PlayOneShot(buttonClick);
                break;

            case "fire":
                foregroundAudioSource.PlayOneShot(shootSFX);
                break;

            case "explode":
                foregroundAudioSource.PlayOneShot(exploeSFX);
                break;

            case "gameOver":
                foregroundAudioSource.PlayOneShot(gameover);
                break;

            default:
                break;
        }
    }
}
