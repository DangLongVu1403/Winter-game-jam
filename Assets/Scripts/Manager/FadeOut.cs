using UnityEngine;
using System.Collections;

public class FadeOut : MonoBehaviour
{
    public float fadeDuration = 3.5f; 
    private SpriteRenderer spriteRenderer;
    private float fadeTimer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        fadeTimer = fadeDuration;
    }

    void Update()
    {
        fadeTimer -= Time.deltaTime;
        float alpha = Mathf.Clamp01(fadeTimer / fadeDuration);

        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = alpha;
            spriteRenderer.color = c;
        }

        if (fadeTimer <= 0f)
        {
            Destroy(gameObject); // xóa object sau khi mờ hết
        }
    }
}
