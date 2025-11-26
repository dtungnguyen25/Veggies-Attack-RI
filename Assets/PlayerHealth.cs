using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public HeartUIManager heartUI;

    [Header("Health Settings")]
    public int maxHealth = 5;
    public float invulnerabilityTime = 1.0f; // seconds of immunity after being hit

    [Header("Feedback")]
    public Renderer playerRenderer; // optional: assign for visual flash
    public Color hitFlashColor = Color.red;

    public int currentHealth;
    private bool isInvulnerable = false;
    private Color originalColor;

    void Start()
    {
        currentHealth = maxHealth;
        if (playerRenderer != null)
            originalColor = playerRenderer.material.color;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1); // default damage; can be changed per enemy
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isInvulnerable) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        if (heartUI != null)
        heartUI.UpdateHearts(currentHealth, maxHealth);

        Debug.Log($"Player took {amount} damage! Health = {currentHealth}");

        // Trigger feedback
        if (playerRenderer != null)
            StartCoroutine(FlashDamage());

        // Trigger invulnerability period
        StartCoroutine(Invulnerability());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    IEnumerator Invulnerability()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(invulnerabilityTime);
        isInvulnerable = false;
    }

    IEnumerator FlashDamage()
    {
        playerRenderer.material.color = hitFlashColor;
        yield return new WaitForSeconds(0.1f);
        playerRenderer.material.color = originalColor;
    }


    void Die()
    {
        Debug.Log("Player has died!");
        // Here you can disable controls, play death animation, reload scene, etc.
        gameObject.SetActive(false);
        FindFirstObjectByType<GameManager>().LoseGame();
    }
}