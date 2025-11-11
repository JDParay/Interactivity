using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SimpleGeometryController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 90f; // degrees per second
    public float scaleSpeed = 0.5f;
    public float minScale = 0.5f;
    public float maxScale = 2f;
    public float jumpForce = 5f;

    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Move();
        Rotate();
        ScaleCharacter();
        Jump();
    }

    void Move()
    {
        float moveX = Input.GetAxis("Horizontal"); // A (-1) D (+1)
        float moveZ = Input.GetAxis("Vertical");   // W (+1) S (-1)

        Vector3 direction = new Vector3(moveX, 0, moveZ);
        Vector3 move = direction * moveSpeed * Time.deltaTime;

        // Keep movement consistent even while rotating
        transform.Translate(move, Space.World);
    }

    void Rotate()
    {
        if (Input.GetKey(KeyCode.X))
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }

    void ScaleCharacter()
    {
        if (Input.GetKey(KeyCode.Y))
        {
            float scaleAmount = Mathf.PingPong(Time.time * scaleSpeed, maxScale - minScale) + minScale;
            transform.localScale = new Vector3(scaleAmount, scaleAmount, scaleAmount);
        }
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }
}
