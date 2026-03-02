using UnityEngine;

public class PhysicsRotatorY : MonoBehaviour
{
    public float speed = 100f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        // Configuraciones obligatorias por código para evitar errores
        rb.isKinematic = true; 
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        // Calculamos la rotación deseada en este frame
        Quaternion deltaRotation = Quaternion.Euler(0f, speed * Time.fixedDeltaTime, 0f);
        
        // MoveRotation le dice a Unity: "Mueve este objeto físicamente hasta aquí"
        // Esto permite que el motor de física empuje al Player correctamente
        rb.MoveRotation(rb.rotation * deltaRotation);
    }
    private void OnCollisionEnter(Collision collision)
{
    if (collision.gameObject.CompareTag("Player"))
    {
        collision.transform.SetParent(transform);
    }
}

private void OnCollisionExit(Collision collision)
{
    if (collision.gameObject.CompareTag("Player"))
    {
        collision.transform.SetParent(null);
    }
}
}