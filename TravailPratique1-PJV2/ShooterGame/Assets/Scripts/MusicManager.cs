using System.Collections;
using UnityEngine;


[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    private AudioSource musicSource;
    private bool isFadingOut;

    private void Awake()
    {
        musicSource = GetComponent<AudioSource>();
    }

    // Brancher cette methode sur l'evenement stageCleared du SpawnManager.
    public void FadeOut()
    {
        if (isFadingOut || musicSource == null || !musicSource.isPlaying)
            return;

        isFadingOut = true;
        StartCoroutine(FadeOutMusic());
    }

    private IEnumerator FadeOutMusic()
    {
        const float duration = 3f;
        float startVolume = musicSource.volume;
        float timePased = 0f;

        while (timePased < duration)
        {
            timePased += Time.unscaledDeltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0f, timePased / duration);
            yield return null;
        }

        musicSource.volume = 0f;
        musicSource.Stop();
        musicSource.volume = startVolume;
        isFadingOut = false;
    }
}