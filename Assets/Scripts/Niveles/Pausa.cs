using UnityEngine;
using UnityEngine.SceneManagement;

public class Pausa : MonoBehaviour
{
    public GameObject pauseMenuUI;

    private bool isPaused = false;

    void Start()
    {
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(true);

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
    }

    // Llamar desde el botón "Salir al menú"
    public void ExitToMenu()
    {
        // asegurarse de reanudar el tiempo
        Time.timeScale = 1f;

        // guardar progreso si existe SaveManager
        if (Save.SaveManager.Instance != null)
            Save.SaveManager.Instance.SaveNow();

        SceneManager.LoadScene("MapaNiveles");
    }

    private void OnDisable()
    {
        // asegurar que el juego no quede pausado si el objeto se destruye
        Time.timeScale = 1f;
    }
}
