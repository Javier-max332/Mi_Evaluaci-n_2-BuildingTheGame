using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Necesario para usar el componente Image

/// <summary>
/// Controla el movimiento, salto, recolección y estados de victoria/derrota del jugador.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float speed = 10f;
    public float acceleration = 20f;
    public float deceleration = 25f;

    [Header("Salto y Gravedad")]
    public float jumpForce = 12f;      
    public float fallMultiplier = 4f;  // Para una caída rápida y no "flotante"
    public float jumpBufferTime = 0.2f; 
    private float jumpBufferCounter;

    [Header("Detección de Suelo")]
    public LayerMask groundLayer;      // Capa "Ground" configurada en Unity
    public float sphereRadius = 0.45f; 
    public Vector3 groundCheckOffset = new Vector3(0, -0.1f, 0); 
    private bool isGrounded;

    [Header("Interfaz de Usuario (UI)")]
    public TextMeshProUGUI countText;  
    public GameObject winTextObject;   // El objeto padre en el Canvas
    public Sprite YouWinn;           // Arrastra la imagen "You Win!!" aquí
    public Sprite GameOver;          // Arrastra la imagen "GameOver" aquí

    private Rigidbody rb;
    private int count;
    private float movementX;
    private float movementY;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        
        if (winTextObject != null)
            winTextObject.SetActive(false); // Ocultar al iniciar
    }

    // --- ENTRADA (INPUT SYSTEM) ---
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    void OnJump()
    {
        jumpBufferCounter = jumpBufferTime; // Guarda la intención de saltar
    }

    void Update()
    {
        if (jumpBufferCounter > 0)
            jumpBufferCounter -= Time.deltaTime;
    }

    // --- FÍSICAS ---
    private void FixedUpdate()
    {
        CheckGrounded();
        HandleMovement();
        HandleJump();
        ApplyBetterFall();
    }

    private void CheckGrounded()
    {
        // Detecta si la esfera toca la capa Ground
        isGrounded = Physics.CheckSphere(transform.position + groundCheckOffset, sphereRadius, groundLayer);
    }

    private void HandleMovement()
    {
        Vector3 movement = transform.forward * movementY + transform.right * movementX;
        movement = movement.normalized;

        Vector3 targetVelocity = movement * speed;
        Vector3 currentVelocity = rb.linearVelocity;

        Vector3 velocityChange = targetVelocity - new Vector3(currentVelocity.x, 0f, currentVelocity.z);
        float control = movement.magnitude > 0 ? acceleration : deceleration;
        velocityChange = Vector3.ClampMagnitude(velocityChange, control * Time.fixedDeltaTime);

        rb.AddForce(new Vector3(velocityChange.x, 0, velocityChange.z), ForceMode.VelocityChange);
    }

    private void HandleJump()
    {
        if (jumpBufferCounter > 0 && isGrounded)
        {
            // Reset de velocidad Y para un salto limpio
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpBufferCounter = 0;
        }
    }

    private void ApplyBetterFall()
    {
        if (rb.linearVelocity.y < 0) // Si está cayendo
        {
            rb.AddForce(Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime, ForceMode.Acceleration);
        }
    }

    // --- COLISIONES ---
    void OnTriggerEnter(Collider other) 
    {
        // Recoger coleccionables
        if (other.gameObject.CompareTag("PickUp")) 
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
        }

        // Tocar la meta para ganar
        if (other.gameObject.CompareTag("Goal"))
        {
            EndGame(true);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Si toca enemigo o suelo mortal
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("DeathFloor"))
        {
            EndGame(false);
        }
    }

    // --- FINALIZACIÓN ---
    void EndGame(bool didWin)
    {
        gameObject.SetActive(false); 
        winTextObject.SetActive(true); 

        // Cambiar dinámicamente el Sprite del componente Image
        Image displayImage = winTextObject.GetComponentInChildren<Image>();
        if (displayImage != null)
        {
            displayImage.sprite = didWin ? YouWinn : GameOver;
            displayImage.SetNativeSize(); 
        }

        // Desactivar texto sobrante si existe
        TextMeshProUGUI tmpText = winTextObject.GetComponentInChildren<TextMeshProUGUI>();
        if (tmpText != null) tmpText.enabled = false;

        Invoke("RestartScene", 3f);
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
    }

    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + groundCheckOffset, sphereRadius);
    }
}