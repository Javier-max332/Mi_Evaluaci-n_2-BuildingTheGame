using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class SceneReloadManager : MonoBehaviour
{
    // Variable estática que persiste entre cargas de escena
    public static bool spawnEnemy = true;

    [Header("Configuración de UI")]
    public GameObject panelMenu; // Arrastra el panel de info aquí
    private bool menuActivo = false;

    void Start()
    {
        // Buscamos a todos los enemigos, incluyendo los desactivados
        // Para esto, buscamos por tipo o usamos un pequeño truco de búsqueda profunda
        ApplyEnemyState();
        
        if (panelMenu != null) panelMenu.SetActive(false);
    }

    void Update()
    {
        // --- RECARGA DE ESCENA ---
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            spawnEnemy = true;
            Reload();
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            spawnEnemy = false;
            Reload();
        }

        // --- CONTROL DEL MENÚ ---
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            ToggleMenu();
        }
    }

    private void ApplyEnemyState()
    {
        // Buscamos todos los objetos que tengan el Tag "Enemy" 
        // Nota: FindGameObjectsWithTag solo encuentra objetos ACTIVOS.
        // Si el enemigo empieza desactivado, lo buscamos por jerarquía.
        
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.CompareTag("Enemy"))
            {
                // Solo modificamos objetos que están en la escena actual (no en los archivos)
                if (obj.scene.name != null) 
                {
                    obj.SetActive(spawnEnemy);
                }
            }
        }
    }

    public void ToggleMenu()
    {
        if (panelMenu == null) return;

        menuActivo = !menuActivo;
        panelMenu.SetActive(menuActivo);

        // Pausar el juego si el menú está abierto
        Time.timeScale = menuActivo ? 0f : 1f;
    }

    void Reload()
    {
        // Aseguramos que el tiempo vuelva a la normalidad antes de recargar
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}