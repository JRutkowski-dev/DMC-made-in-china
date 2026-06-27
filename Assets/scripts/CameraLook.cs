using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    public InputActionAsset inputActions;
    private InputAction lookAction;
    private Vector2 lookInput;

    [Range(0.01f, 7f)] 
    public float sensitivity = 0.1f; 

    void Awake()
    {
        var actionMap = inputActions.FindActionMap("Player");
        lookAction = actionMap.FindAction("Look");

        lookAction.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        lookAction.canceled += ctx => lookInput = Vector2.zero;
    }

    void OnEnable() => lookAction.Enable();
    void OnDisable() => lookAction.Disable();

    void Update()
    {
        float mouseX = lookInput.x * sensitivity;
        float mouseY = lookInput.y * sensitivity;
    }
}