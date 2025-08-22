using UnityEngine;

public class Frame : MonoBehaviour
{
    private void Awake()
    {
        Application.targetFrameRate = 120;
    }
}

public class PlayerMove : MonoBehaviour
{
    private CharacterController controller;

    private float movX;
    private float movZ;

    [SerializeField][Range(0f, 100f)] private float movSpeed = 10f;
    [SerializeField][Range(0f, 100f)] private float jumpSpeed = 10f;
    [SerializeField] private Vector3 velocity;
    [SerializeField] private float gravedad = -9.8f;

    [SerializeField] private bool isGrounded;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float radio = 0.3f;
    [SerializeField] private LayerMask whatIsGround;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (groundCheck == null) groundCheck = transform.GetChild(2);
    }

    private void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, radio, whatIsGround);

        velocity.y += gravedad * Time.deltaTime;

        if (isGrounded && velocity.y <= 0f)
        {
            velocity.y = 0f;
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            AudioManager.Instance.Play("Jump");
            velocity.y = Mathf.Sqrt(jumpSpeed * gravedad * -2f);
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            velocity.y = -Mathf.Sqrt(jumpSpeed * gravedad * -2f);
        }

        controller.Move(velocity * Time.deltaTime);

        movX = Input.GetAxis("Horizontal") * movSpeed * Time.deltaTime;
        movZ = Input.GetAxis("Vertical") * movSpeed * Time.deltaTime;

        Vector3 movimiento = transform.right * movX + transform.forward * movZ;
        controller.Move(movimiento);
    }
}
