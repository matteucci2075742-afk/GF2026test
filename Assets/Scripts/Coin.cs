
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int scoreValue = 50;
    [SerializeField] private int healthValue = 1;

    public int GetScoreValue()
    {
        return scoreValue;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        HealthSystem health = other.GetComponentInParent<HealthSystem>();

        if (health == null) return;

        health.AddHealth(healthValue);

        if (healthValue > 0)
        {
            Destroy(gameObject);
        }
    }
}
