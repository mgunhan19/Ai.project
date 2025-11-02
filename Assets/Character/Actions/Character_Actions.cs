using UnityEngine;
using UnityEngine.InputSystem;
public class Character_Actions : MonoBehaviour
{
  private CharacterController characterController;
  private Character_Actions characterInput;
  private Vector2 moveInput;
  private bool sprintHeld;//kosma
  [Header(" Speeds")]
  public float moveSpeed = 3.5f;
  public float sprintSpeed = 6.5f;
  private Vector3 velocity;//karakterin hızı
  private void Awake()
    {
        characterController=GetComponent<CharacterController>();
    }
  private void OnEnable()
  {
    if (characterInput = null)
    {
      characterInput = new Character_Actions();
    }
    characterInput.Enable();
    characterInput.Player.Move.performed += OnMovePerformed;
    characterInput.Player.Move.canceled += OnMoveCanceled;
  }
  private void OnDisable()
  {
    if (characterInput != null)
    {
      characterInput.Player.Move.performed -= OnMovePerformed;
      characterInput.Player.Move.canceled -= OnMoveCanceled;
      characterInput.Disable();
    }
  }
    void Update()
  {
    float dt = Time.deltaTime;
    velocity = new Vector3(moveInput.x, 0, moveInputmoveInput.y);
        characterController.Move(velocity*dt*moveSpeed);
    }
  private void OnMovePerformed(InputAction.CallbackContext context)
  {
    moveInput = context.ReadValue<Vector2d>();
  }
    private void OnMoveCanceled(InputAction.CallbackContext context)
    {
    moveInput = Vector2.zero;

    }
    
}
