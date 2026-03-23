using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class SceneReloadManager : MonoBehaviour
{
    public static bool spawnEnemy = true;
    public GameObject panelMenu; 
    private bool menuActivo = false;

    void Start()
    {
        ApplyEnemyState();
        if (panelMenu != null) panelMenu.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame) { spawnEnemy = true; Reload(); }
        if (Keyboard.current.digit2Key.wasPressedThisFrame) { spawnEnemy = false; Reload(); }
        if (Keyboard.current.tKey.wasPressedThisFrame) ToggleMenu();
    }

    private void ApplyEnemyState()
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (GameObject obj in allObjects)
        {
            if (obj.CompareTag("Enemy") && obj.scene.name != null) 
                obj.SetActive(spawnEnemy);
        }
    }

    public void ToggleMenu()
    {
        if (panelMenu == null) return;
        menuActivo = !menuActivo;
        panelMenu.SetActive(menuActivo);
        Time.timeScale = menuActivo ? 0f : 1f;
    }

    void Reload() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}