using System;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour {

    [SerializeField] private GameInput gameInput;
    [SerializeField] private Player player;
    [SerializeField] private WeaponCollider weaponCollider;

    private Animator animator;
    private Vector2 currentInput;


    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");

    private void Awake() {
        animator = GetComponent<Animator>();
    }

    private void Update() {
        UpdateParameterAnimator();
    }

    private void UpdateParameterAnimator() {
        currentInput = gameInput.GetMovementVector();
        animator.SetFloat(MoveX, currentInput.x);
        animator.SetFloat(MoveY, currentInput.y);
    }

    public void PlayerAttack(int comboStep) {
        animator.SetInteger("ComboIndex", comboStep);
        animator.SetTrigger("Attack");
        animator.SetLayerWeight(1, 0);
    }

    public void SetLegLayerWeight(float weight) {
        animator.SetLayerWeight(1, weight);
    }

    public void EnableComboBuffer() => player.EnableComboBuffer();
    public void ResetTriggerAttack() => animator.ResetTrigger("Attack");
    public void AttackAnimationFinish() => player.AttackFinished();
    public void EnableWeaponCollider() => weaponCollider.EnableWeaponCollider();
    public void DisableWeaponCollder() => weaponCollider.DisableWeaponCollider();
}