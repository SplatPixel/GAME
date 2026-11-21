
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class OxygenUIParticles : MonoBehaviour
{
    // Reference to the oxygen bar where particles will spawn
    public RectTransform oxygenBar;

    // Sprite used for each particle
    public Sprite particleSprite;

    // Number of particles created whenever oxygen increases
    public int particleCount = 5;

    // How long each particle exists
    public float particleLifetime = 0.8f;

    // Base upward movement speed
    public float particleSpeed = 25f;

    // Base particle size
    public float particleSize = 5f;

    // Light blue particle colour with transparency
    public Color particleColor = new Color(0.39f, 0.78f, 1f, 0.5f);

    // Random variation in particle size and speed
    public float sizeVariation = 2f;
    public float speedVariation = 10f;

    // Maximum horizontal drift while particles float upward
    public float horizontalDrift = 12f;

    // Size multiplier for the glow surrounding each particle
    public float glowSizeMultiplier = 3f;

    // Maximum opacity of the particle glow
    public float glowOpacity = 0.15f;

    // Called by BarUI whenever oxygen increases
    public void EmitParticles()
{
    // Do not emit particles when this component is disabled.
    if (!isActiveAndEnabled)
        return;
        // Prevent errors if required references are missing
        if (oxygenBar == null)
        {
            return;
        }

        // Create particles whenever oxygen is gained
        for (int i = 0; i < particleCount; i++)
        {
            // Create a new UI Image to represent a particle
            GameObject particle = new GameObject(
                "OxygenBubble",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image)
            );

            // Parent particles to the oxygen bar
            particle.transform.SetParent(oxygenBar, false);

            RectTransform rect = particle.GetComponent<RectTransform>();

            // Anchor particles to the centre of the oxygen bar
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            // Give each particle a slightly different size using randomizer.
            float randomSize = Random.Range(
                Mathf.Max(0.1f, particleSize - sizeVariation),
                particleSize + sizeVariation
            );

            rect.sizeDelta = new Vector2(randomSize, randomSize);

            // Randomize spawn position across the length of oxygen bar
            float x = Random.Range(
                -oxygenBar.rect.width / 2f,
                oxygenBar.rect.width / 2f
            );

            float y = Random.Range(
                -oxygenBar.rect.height / 4f,
                oxygenBar.rect.height / 4f
            );

            rect.anchoredPosition = new Vector2(x, y);

            Image image = particle.GetComponent<Image>();

            // Assign sprite and initial colour
            image.sprite = particleSprite;
            image.color = particleColor;

            // Prevent particles from blocking mouse interactions
            image.raycastTarget = false;

            // Create an additional UI Image to simulate a glow
            GameObject glow = new GameObject(
                "OxygenGlow",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image)
            );

            // Parent the glow to its particle so both move together
            glow.transform.SetParent(particle.transform, false);

            RectTransform glowRect = glow.GetComponent<RectTransform>();

            // Centre the glow on the particle
            glowRect.anchorMin = new Vector2(0.5f, 0.5f);
            glowRect.anchorMax = new Vector2(0.5f, 0.5f);
            glowRect.pivot = new Vector2(0.5f, 0.5f);
            glowRect.anchoredPosition = Vector2.zero;

            // Make the glow larger than the original particle
            float glowSize = randomSize * glowSizeMultiplier;

            glowRect.sizeDelta = new Vector2(
                glowSize,
                glowSize
            );

            Image glowImage = glow.GetComponent<Image>();

            // Assign the same sprite with a faint blue colour
            glowImage.sprite = particleSprite;
            glowImage.color = new Color(
                0.25f, 0.65f, 1f, 0f
            );

            // Prevent the glow from blocking UI interactions
            glowImage.raycastTarget = false;

            // Randomize how quickly each particle rises
            float randomSpeed = Random.Range(
                particleSpeed - speedVariation,
                particleSpeed + speedVariation
            );

            // Randomize each particle's horizontal movement
            float randomDrift = Random.Range(
                -horizontalDrift,
                horizontalDrift
            );

            // Animate the particle and its glow together
            StartCoroutine(
                AnimateParticle(
                    rect,
                    image,
                    glowImage,
                    randomSpeed,
                    randomDrift
                )
            );
        }
    }

    // Moves a particle upward, drifts sideways, and fades it out
    IEnumerator AnimateParticle(
        RectTransform rect,
        Image image,
        Image glowImage,
        float speed,
        float drift
    )
    {
        // Track how long the particle has existed
        float elapsed = 0f;

        // Remember its starting position
        Vector2 startPosition = rect.anchoredPosition;

        while (elapsed < particleLifetime)
        {
            elapsed += Time.deltaTime;

            // Progress ranges from 0 to 1 over the lifetime
            float progress = Mathf.Clamp01(
                elapsed / particleLifetime
            );

            // Move upward while gently drifting horizontally
            rect.anchoredPosition = startPosition +
                new Vector2(
                    drift * progress,
                    speed * elapsed
                );

            // Fade in quickly, then gradually fade out
            float alpha = Mathf.Sin(progress * Mathf.PI);

            // Update the main particle's transparency
            Color color = particleColor;
            color.a = particleColor.a * alpha;
            image.color = color;

            // Fade the blue glow alongside the particle
            Color glowColor = glowImage.color;
            glowColor.a = glowOpacity * alpha;
            glowImage.color = glowColor;

            // Wait for the next frame
            yield return null;
        }

        // Destroy the particle and its child glow together
        Destroy(rect.gameObject);
    }
    // Immediately remove all oxygen particles when the player dies.
    public void ClearParticles()
    {
        StopAllCoroutines();

        foreach (Transform child in oxygenBar)
        {
            if (child.name == "OxygenBubble")
            {
                Destroy(child.gameObject);
            }
        }
    }
}
