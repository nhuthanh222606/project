using System;
using UnityEngine;

public class Player : MonoBehaviour {
    [SerializeField] private GameInput gameInput;
    [SerializeField] private PlayerAnimator playerAnimator;
    [SerializeField] private float walkSpeed = 7f;
    [SerializeField] private float comboResetTime = 1.5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private Transform enemy;

    private bool canCombo = false;
    private bool isAttacking = false;
    private bool isAttackPressedBuffer = false;
    private int comboStep = 0;
    private float lastAttackTime;

    private void Start() {
        gameInput.OnAttackAction += GameInput_OnAttackAction;
    }

    private void Update() {
        AttackComboBuffer();
        ResetCombo();

        if (isAttacking == false) {
            PlayerMove();
        }

        PlayerLookAtEnemy();
    }

    private void AttackComboBuffer() {
        if (isAttackPressedBuffer && canCombo) {
            PlayerAttack();
        }
    }

    private void ResetCombo() {
        if (Time.time - lastAttackTime > comboResetTime) {
            isAttacking = false;
            comboStep = 0;
            playerAnimator.ResetTriggerAttack();
        }
    }

    private void GameInput_OnAttackAction() {
        if (isAttacking == false) {
            PlayerAttack();
        }
        else {
            isAttackPressedBuffer = true;
        }
    }

    private void PlayerAttack() {
        isAttacking = true;
        canCombo = false;
        isAttackPressedBuffer = false;
        lastAttackTime = Time.time;

        if (isAttackPressedBuffer) {
            return;
        }

        comboStep++;

        if (comboStep > 3) comboStep = 1;

        playerAnimator.PlayerAttack(comboStep);
    }

    private void PlayerMove() {
        Vector2 inputVector = gameInput.GetMovementVector();
        Vector3 moveDirection = new Vector3(inputVector.x, 0, inputVector.y);

        transform.Translate(moveDirection * walkSpeed * Time.deltaTime);
    }

    private void PlayerLookAtEnemy() {
        Vector3 direction = enemy.position - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.01f) {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    public void EnableComboBuffer() {
        canCombo = true;
    }

    public void AttackFinished() {
        isAttacking = false;
        canCombo = false;
        isAttackPressedBuffer = false;
        lastAttackTime = Time.time;
        playerAnimator.SetLegLayerWeight(1);
    }
}