using UnityEngine;

public class EasterEgg : MonoBehaviour
{
    public AudioSource backgroundMusic;

    private void OnMouseDown()
    {
        AudioSource audio = GetComponent<AudioSource>();

        if (audio.isPlaying)
        {
            audio.Stop();
            backgroundMusic.Play();
        }
        else
        {
            backgroundMusic.Stop();
            audio.Play();
        }
    }

    void Start()
    {

    }
}