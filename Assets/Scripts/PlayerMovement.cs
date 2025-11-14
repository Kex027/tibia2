using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private PlayerControls controls;
    private Vector2 moveInput;
    private Rigidbody2D rigidbody;
    [SerializeField] private float speed = 5f;

    private void Awake()
    {
        controls = new PlayerControls();
        rigidbody = GetComponent<Rigidbody2D>();
    }
    
    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    private void Update()
    {
        moveInput = controls.Player.WSAD.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        rigidbody.MovePosition(rigidbody.position + moveInput * (speed * Time.fixedDeltaTime));
    }
}