using UnityEngine;

public class ChestSound : MonoBehaviour
{
    public AudioClip sound;
    public float volume = 1f;
    bool played = false;

    void Update()
    {
        if (!played && InteractableObject.chestOpened)
        {
            played = true;
            AudioSource.PlayClipAtPoint(sound, transform.position, volume);
        }
    }
}