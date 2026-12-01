using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Shoot SFX")]
    [SerializeField] AudioClip shootClip;
    [SerializeField] [Range(0, 1)] float shootVolume = 1f;

    [Header("Damage SFX")]
    [SerializeField] AudioClip damageClip;
    [SerializeField] [Range(0, 1)] float damageVolume = 1f;

    static AudioManager instance;

    void Awake()
    {
        ManageSingleton();
    }

    void ManageSingleton()
    {
        // // int instanteCount = FindObjectsByType<AudioManager>(FindObjectsSortMode.None).Length;
        // // if (instanteCount > 1)
        if (instance != null)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

    }

    public void PlayShootSFX()
    {
        PlayAudio(shootClip, shootVolume);
    }

    public void PlayDamageSFX()
    {
        PlayAudio(damageClip, damageVolume);
    }

    void PlayAudio(AudioClip clip, float volume)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        }
    }
}
