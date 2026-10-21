using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;
using System;

public class PlayerInput : NetworkBehaviour
{
    [SerializeField]
    private InputActionReference m_movementRef;
    public Vector2 MovementInput{get;private set;}
    public event Action OnPickUpPressed;
    public event Action OnInteractPressed;

    private Vector2 m_rawInput;
    [SerializeField]
    private float m_smoothTime = 0.1f;

    void Update()
    {
        if (IsOwner == false)
        {
            return;
        }
        m_rawInput = m_movementRef.action.ReadValue<Vector2>();
        MovementInput = Vector2.MoveTowards(MovementInput,m_rawInput,Time.deltaTime/m_smoothTime);
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            OnPickUpPressed.Invoke();
        }
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            OnInteractPressed.Invoke();
        }
    }
}
