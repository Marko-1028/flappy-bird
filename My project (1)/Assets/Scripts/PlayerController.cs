using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D playerRb;
    [SerializeField] float jumpForce;
    public float speed = 3f;

    private void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Jump();
        }
    }
    void Jump()
    {
        playerRb.linearVelocityY = 0;
        playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    void Update()
    {
        //transform.position += Vector3.right * speed * Time.deltaTime;
    }
}