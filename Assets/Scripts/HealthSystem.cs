
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;

    private GameUI gameUI;
    private AudioSource audioSource;

    [SerializeField] private AudioClip damageSound;
    [SerializeField] private AudioClip gameOverSound;

    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        gameUI = FindAnyObjectByType<GameUI>();

        if (gameUI != null)
        {
            gameUI.UpdateHearts(currentHealth);
        }

        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage()
    {
        if (currentHealth <= 0 || isDead) return;

        currentHealth--;

        if (gameUI != null)
        {
            gameUI.UpdateHearts(currentHealth);
        }

        Debug.Log("Health: " + currentHealth);

        if (currentHealth == 0)
        {
            isDead = true;

            Debug.Log("Player has no health left!");

            if (audioSource != null && gameOverSound != null)
            {
                audioSource.PlayOneShot(gameOverSound);
                StartCoroutine(ReturnToMainMenu(gameOverSound.length));
            }
            else
            {
                StartCoroutine(ReturnToMainMenu(0f));
            }
        }
        else if (audioSource != null && damageSound != null)
        {
            audioSource.PlayOneShot(damageSound);
        }
    }

    public void AddHealth(int amount)
    {
        if (currentHealth >= maxHealth || isDead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        if (gameUI != null)
        {
            gameUI.UpdateHearts(currentHealth);
        }

        Debug.Log("Health restored: " + currentHealth);
    }

    private IEnumerator ReturnToMainMenu(float delay)
    {
        yield return new WaitForSeconds(delay);

        SceneManager.LoadScene("MainMenu");
    }
}
