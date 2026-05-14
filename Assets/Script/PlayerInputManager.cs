using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerInputManager : MonoBehaviour
{
    [Header("Movement")]
    UserControls playerInput;
    private Vector2 movementInput;
    public float verticalInput;
    public float horizontalInput;
    public int moveSpeed;

    [Header("CameraMovement")]
    public int rotationSpeed;
    [SerializeField] GameObject cameraRoot;
    private Vector2 rotateInput;
    public float verticalRotation;
    public float horizontalRotation;

    void OnEnable()
    {
        if(playerInput == null)
        {
            playerInput = new UserControls();

            //Detect for movement Inputs
            playerInput.CylinderMovement.Movement.performed += i => movementInput = i.ReadValue<Vector2>();
            playerInput.CylinderMovement.Movement.canceled += i => movementInput = Vector2.zero;

            //Detect for mouse inputs for rotation
            playerInput.CylinderMovement.CameraRotation.performed += i => rotateInput = i.ReadValue<Vector2>();
            playerInput.CylinderMovement.CameraRotation.canceled += i => rotateInput = Vector2.zero;
        }
        playerInput.Enable();
    }

    void Start()
    {
        cameraRoot = GameObject.Find("CameraRoot");
    }
    
    // Update is called once per frame
    void Update()
    {
        HandleMovementInput();
        HandleRotationInput();
    }

    private void HandleMovementInput()
    {
        verticalInput = movementInput.y * moveSpeed;
        horizontalInput = movementInput.x * moveSpeed;

        Vector3 newPosition = new Vector3 (horizontalInput * Time.deltaTime, 0, verticalInput * Time.deltaTime);

        transform.position += newPosition;
    }

    private void HandleRotationInput()
    {
        verticalRotation = rotateInput.y * rotationSpeed;
        horizontalRotation = rotateInput.x * rotationSpeed;

        Vector3 newRotation = new Vector3 (verticalRotation * Time.deltaTime, horizontalRotation * Time.deltaTime, 0);


        cameraRoot.transform.Rotate(newRotation, Space.World);
    }
}
