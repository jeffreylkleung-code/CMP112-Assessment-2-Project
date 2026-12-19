using Unity.VisualScripting;
using UnityEngine;

public class BGMPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip audio;

    private void Start()
    {
        audioSource.clip = audio;
        audioSource.Play();
    }
}
