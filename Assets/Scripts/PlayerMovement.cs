using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float clampX=5f;
    [SerializeField] float clampZ=5f;
    Rigidbody rigidbody;
    Vector2 movement;

    void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }
    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
    }

    void HandleMovement()
    {
        Vector3 currentPos = rigidbody.position;
        Vector3 moveDirection = new Vector3(movement.x, 0f, movement.y);
        Vector3 newPos = currentPos + moveDirection * (moveSpeed * Time.fixedDeltaTime);
        newPos.x=Mathf.Clamp(newPos.x, -clampX, clampX);
        newPos.z=Mathf.Clamp(newPos.z, -clampZ, clampZ);

        rigidbody.MovePosition(newPos);

    }

}
