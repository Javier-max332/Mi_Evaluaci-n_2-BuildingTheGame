using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float speed = 10f;
    public float acceleration = 20f;
    public float deceleration = 25f;

    [Header("Salto y Gravedad")]
    public float jumpForce = 12f;
    public float fallMultiplier = 4f;
    public float jumpBufferTime = 0.2f;
    private float jumpBufferCounter;

    [Header("Detección de Suelo")]
    public LayerMask groundLayer;
    public float sphereRadius = 0.45f;
    public Vector3 groundCheckOffset = new Vector3(0, -0.1f, 0);
    private bool isGrounded;

    [Header("Interfaz de Usuario (UI)")]
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    public Sprite YouWinn;
    public Sprite GameOver;

    [Header("Audio y Volumen")]
    public AudioSource audioSource; 
    public AudioClip deathSound;   
    public AudioClip boingSound;
    public AudioClip coinSound;    // <--- NUEVA VARIABLE PARA LA MONEDA
    [Range(0f, 1f)] public float soundVolume = 0.5f;

    private Rigidbody rb;
    private int count;
    private Vector2 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        if (winTextObject != null) winTextObject.SetActive(false);
    }

    void Update()
    {
        isGrounded = Physics.CheckSphere(transform.position + groundCheckOffset, sphereRadius, groundLayer);
        
        if (isGrounded) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpBufferCounter > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            jumpBufferCounter = 0;
        }
    }

    void FixedUpdate()
    {
        // Movimiento relativo al frente del jugador
        Vector3 direction = new Vector3(moveInput.x, 0, moveInput.y);
        Vector3 relativeDirection = transform.TransformDirection(direction);
        
        Vector3 targetVelocity = relativeDirection * speed;
        targetVelocity.y = rb.linearVelocity.y; 

        float accel = (moveInput.sqrMagnitude > 0) ? acceleration : deceleration;
        rb.linearVelocity = Vector3.MoveTowards(rb.linearVelocity, targetVelocity, accel * Time.fixedDeltaTime);
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();

            if (audioSource != null && coinSound != null)
            {
                // Cambiamos el pitch justo antes de sonar
                audioSource.pitch = 2f; // <--- Aumenta este número para más velocidad
                audioSource.PlayOneShot(coinSound, soundVolume);
                
                // Opcional: Resetear el pitch a 1 después de un momento 
                // para que los otros sonidos no se alteren.
                Invoke("ResetPitch", 0.5f); 
            }
        }
        // ... resto del código
    }

    void ResetPitch()
    {
        audioSource.pitch = 1f;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // MUERTE
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("DeathFloor"))
        {
            EndGame(false);
        }

        // BOING (Solo sonido, no muere)
        if (collision.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
        {
            if (audioSource != null && boingSound != null)
            {
                audioSource.PlayOneShot(boingSound, soundVolume);
            }
        }
    }

    void EndGame(bool didWin)
    {
        StopAllSceneSounds();

        if (!didWin && audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound, soundVolume);
        }

        GetComponent<MeshRenderer>().enabled = false;
        rb.isKinematic = true; 

        if (winTextObject != null)
        {
            winTextObject.SetActive(true);
            Image displayImage = winTextObject.GetComponentInChildren<Image>();
            if (displayImage != null)
            {
                displayImage.sprite = didWin ? YouWinn : GameOver;
                displayImage.SetNativeSize();
            }
        }

        Invoke("RestartScene", 3f);
    }

    void StopAllSceneSounds()
    {
        AudioSource[] allAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource source in allAudioSources)
        {
            source.Stop();
        }
    }

    void SetCountText() => countText.text = "Count: " + count.ToString();
    void RestartScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}