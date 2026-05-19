using UnityEngine;
using System.Collections;
using System;

public class PlayerHealth : MonoBehaviour
{
    public static Action OnLivesChanged;
    public static int StaticLives { get; private set; }

    public int maxLives = 5;
    public int currentLives;

    [Header("Parpadeo")]
    public float blinkDuration = 1.5f;
    public float blinkInterval = 0.1f;
    private SpriteRenderer spriteRenderer;
    private bool isInvincible = false;

    [Header("Game Over")]
    public GameObject gameOverText;

    void Start()
    {
        currentLives = maxLives;
        StaticLives = currentLives;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage()
    {
        if (isInvincible) return;

        currentLives--;
        StaticLives = currentLives;

        if (currentLives <= 0)
        {
            StaticLives = 0;
            OnLivesChanged?.Invoke(); 
            GameOver();
            return;
        }

        OnLivesChanged?.Invoke();
        StartCoroutine(Blink());
    }

    IEnumerator Blink()
    {
        isInvincible = true;
        float elapsed = 0f;

        while (elapsed < blinkDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        spriteRenderer.enabled = true;
        isInvincible = false;
    }

    void GameOver()
    {
        Debug.Log($"gameOverText asignado: {gameOverText != null}");
        if (gameOverText != null)
            gameOverText.SetActive(true);

        Debug.Log("¡Game Over!");
        Time.timeScale = 0f;
    }
}