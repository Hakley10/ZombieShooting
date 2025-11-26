using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    public float maxHealth = 10;
    float currentHealth;

    public Image mask;   // Drag your Fill image here

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void UpdateHealthBar()
    {
        float fill = currentHealth / maxHealth;
        mask.fillAmount = fill;

        if (currentHealth <= 0)
        {
            mask.fillAmount = 0;
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }

    public void Heal(float healAmount)
    {
        currentHealth += healAmount;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        UpdateHealthBar();
    }

    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }
}
