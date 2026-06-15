using UnityEngine;

public class PuertaFinal : MonoBehaviour
{
    public QuestionManager questionManager;

    public GameObject textoPresionaE;

    public GameObject canvasNivelCompletado;

    public int nivelActual = 1;

    private bool jugadorCerca = false;

    void Start()
    {
        if (textoPresionaE != null)
            textoPresionaE.SetActive(false);

        if (canvasNivelCompletado != null)
            canvasNivelCompletado.SetActive(false);
    }

    void Update()
    {
        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            if (questionManager != null && questionManager.IsLevelComplete)
            {
                // Guardar progreso del nivel cuando se completa mediante la puerta
                if (Save.SaveManager.Instance != null)
                {
                    Save.SaveManager.Instance.SetNivelCompletadoIfHigher(nivelActual);
                    Save.SaveManager.Instance.SetNivelDesbloqueadoIfHigher(nivelActual + 1);
                    Save.SaveManager.Instance.SaveNow();

                    // si ya completó los 4 niveles, reiniciar progreso
                    if (Save.SaveManager.Instance.GetNivelCompletado() >= 4)
                    {
                        Save.SaveManager.Instance.ResetProgress();
                    }
                }
                else
                {
                    int desbloqueado = PlayerPrefs.GetInt("NivelDesbloqueado", 1);
                    if (nivelActual + 1 > desbloqueado)
                        PlayerPrefs.SetInt("NivelDesbloqueado", nivelActual + 1);

                    int completado = PlayerPrefs.GetInt("NivelCompletado", 0);
                    if (nivelActual > completado)
                        PlayerPrefs.SetInt("NivelCompletado", nivelActual);

                    PlayerPrefs.Save();
                }

                if (canvasNivelCompletado != null)
                    canvasNivelCompletado.SetActive(true);

                Time.timeScale = 0f;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;
            if (textoPresionaE != null)
                textoPresionaE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (textoPresionaE != null)
                textoPresionaE.SetActive(false);
        }
    }
}
