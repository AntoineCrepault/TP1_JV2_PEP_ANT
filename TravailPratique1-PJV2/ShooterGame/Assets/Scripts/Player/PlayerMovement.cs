using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.TextCore.Text;
using static UnityEngine.InputSystem.HID.HID;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private CharacterController characterController;
    private InputAction moveAction;
    private InputAction jumpAction;
    private Vector2 moveValue;
    private Vector3 direction;
    private float rotationTime = 0.1f;
    private float rotationSpeed;
    private float gravity = 30f;
    [SerializeField] private float jumpSpeed = 12f;
    private float vecticalMovement = 0f;
    [SerializeField] private Transform mainCamera;

    [SerializeField] private int MAX_JUMPS = 1;
    private int jumps = 0;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        characterController.enabled = true;
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    void Update()
    {
        moveValue = moveAction.ReadValue<Vector2>();
        BuildSurfaceMovement();
        BuildVerticalMovement();
        if(characterController.enabled == true)
            characterController.Move(direction);
    }

    private void BuildSurfaceMovement()
    {
        //Provient directement de l'Exercice 3: exercices divers. 

        direction = new Vector3(moveValue.x, 0f, moveValue.y);

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + mainCamera.eulerAngles.y;

            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationSpeed, rotationTime);

            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            float tempSpeed = speed;
            if (!characterController.isGrounded) tempSpeed /= 2;

            Vector3 directionWithCamera = (Quaternion.Euler(0f, angle, 0f) * Vector3.forward).normalized;
            float originalMovementMagnitude = direction.magnitude;
            direction.x = directionWithCamera.x * tempSpeed * originalMovementMagnitude * Time.deltaTime;
            direction.z = directionWithCamera.z * tempSpeed * originalMovementMagnitude * Time.deltaTime;
        }
        else
        {
            direction = Vector3.zero;
        }
    }

    private void BuildVerticalMovement()
    {
        if (characterController.isGrounded)
        {
            jumps = 0;
        }


        if (jumpAction.WasPerformedThisFrame() && jumps < MAX_JUMPS)
        {
            vecticalMovement = jumpSpeed;
            jumps++;
        }

        // Simulation de la physique(character controller n'y est pas soumis)
        vecticalMovement -= gravity * Time.deltaTime;
        direction.y = vecticalMovement * Time.deltaTime;
    }

    public void addJumps(int _jumps)
    {
        if (_jumps > MAX_JUMPS)
        {
            jumps = MAX_JUMPS;
        }
        else
        {
            jumps = _jumps; 
        }
    }

    public void PlayerDied()
    {
        characterController.enabled = false;
        Debug.Log("died");
    }
}
