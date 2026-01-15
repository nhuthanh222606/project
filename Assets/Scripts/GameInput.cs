using System;
using UnityEngine;

public class GameInput : MonoBehaviour {

    private PlayerInputActions playerInputActions;
    public event Action OnDashAction;
    public event Action OnAttackAction;

    private void Awake() {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();

        playerInputActions.Player.Dash.performed += _ => OnDashAction?.Invoke();
        playerInputActions.Player.Attack.performed += _ => OnAttackAction?.Invoke();
    }

    public Vector2 GetMovementVector() {
        return playerInputActions.Player.Move.ReadValue<Vector2>();
    }
}