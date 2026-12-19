using UnityEngine;

public class SfxPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] sfx;
    public float lowPitchRange;
    public float highPitchRange; 

    public void useWeapon()
    {// play a random audio from array and play at random pitch
        audioSource.PlayOneShot(sfx[Random.Range(0, sfx.Length)], Random.Range(lowPitchRange, highPitchRange));
    }

    
}
