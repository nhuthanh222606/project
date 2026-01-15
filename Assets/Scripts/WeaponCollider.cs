using System;
using UnityEngine;

public class WeaponCollider : MonoBehaviour {
    [SerializeField] private int damageAmount = 20;
    private Collider weaponCollider;

    private void Awake() {
        weaponCollider = GetComponent<Collider>();
        weaponCollider.enabled = false;
    }

    public void EnableWeaponCollider() {
        weaponCollider.enabled = true;
    }

    public void DisableWeaponCollider() {
        weaponCollider.enabled = false;
    }

    private void OnTriggerEnter(Collider other) {
        if (other.TryGetComponent<IDamageable>(out IDamageable enemy)) {
            enemy.TakeDamage(damageAmount);
        }
    }
}