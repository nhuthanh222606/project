using System;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBarUI : MonoBehaviour {
    [SerializeField] private Enemy enemy;
    [SerializeField] private Slider redSlider;
    [SerializeField] private Slider whiteSlider;

    [SerializeField] private float smoothSpeed = 2f;
    [SerializeField] private float whiteDelay = 0.5f;

    private float enemyHealthPercent;
    private float ghostTimer;

    private void OnEnable() {
        enemy.OnHealthChanged += Enemy_OnHealthChanged;
    }

    private void OnDisable() {
        enemy.OnHealthChanged -= Enemy_OnHealthChanged;
    }

    private void Start() {
        redSlider.value = 1f;
        whiteSlider.value = 1f;
        enemyHealthPercent = 1f;
    }

    private void Update() {
        if (ghostTimer > 0) {
            ghostTimer -= Time.deltaTime;
        }
        else {
            if (whiteSlider.value != redSlider.value) {
                whiteSlider.value = Mathf.Lerp(whiteSlider.value, redSlider.value, Time.deltaTime * smoothSpeed);
            }
        }
    }

    private void Enemy_OnHealthChanged(int currentHealth, int fullHeath) {
        enemyHealthPercent = (float)currentHealth / fullHeath;
        ghostTimer = whiteDelay;
        redSlider.value = enemyHealthPercent;
    }
}