using System;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable {
    public event Action<int, int> OnHealthChanged;
    public event Action<int> OnTakeDamage;

    [SerializeField] private int fullHealth = 100;
    [SerializeField] private int currentHealth;

    private void Awake() {
        currentHealth = fullHealth;
    }

    public void TakeDamage(int damage) {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, fullHealth);

        OnTakeDamage?.Invoke(currentHealth);
        OnHealthChanged?.Invoke(currentHealth, fullHealth);

        Debug.Log("Take Damage");
    }

}