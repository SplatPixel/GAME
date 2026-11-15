using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BlackScreenSequence : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private CanvasGroup blackScreen;
    [SerializeField] private float fadeInTime = 1f;
    [SerializeField] private float fadeOutTime = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clip;

    [Header("Player")]
    [SerializeField] private Transform player;
    [SerializeField] private MonoBehaviour[] disableDuringSequence; // movement, InteractionDetector, etc.

    private bool running;

    public void Play(Vector2 respawnPosition)
    {
        if (running) return;
        StartCoroutine(Sequence(respawnPosition));
    }

    private IEnumerator Sequence(Vector2 respawnPosition)
    {
        running = true;
        blackScreen.blocksRaycasts = true;
        foreach (var s in disableDuringSequence) s.enabled = false;

        // Fade to black
        yield return Fade(0f, 1f, fadeInTime);

        // Screen is fully black: move the player now
        if (player.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.velocity = Vector2.zero; // use rb.velocity on older Unity versions
            rb.position = respawnPosition;
        }
        player.position = new Vector3(respawnPosition.x, respawnPosition.y, player.position.z);

        // Play audio while black
        if (clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
            yield return new WaitForSecondsRealtime(clip.length);
        }

        // Fade back to gameplay
        yield return Fade(1f, 0f, fadeOutTime);

        foreach (var s in disableDuringSequence) s.enabled = true;
        blackScreen.blocksRaycasts = false;
        running = false;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            blackScreen.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        blackScreen.alpha = to;
    }
}

