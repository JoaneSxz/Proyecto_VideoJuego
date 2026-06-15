using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FinishLevel : MonoBehaviour
{
    public int nivelActual = 1;
    public string escenaMenu = "MapaNiveles"; 

    public GameObject textoVictoria;
    public float tiempoEspera = 2f;

    private bool yaActivo = false;

    void Start()
    {
        // Al comenzar el nivel, marcarlo como desbloqueado (el jugador lo está jugando)
        if (Save.SaveManager.Instance != null)
        {
            Save.SaveManager.Instance.SetNivelDesbloqueadoIfHigher(nivelActual);
        }
        else
        {
            int desbloqueado = PlayerPrefs.GetInt("NivelDesbloqueado", 1);
            if (nivelActual > desbloqueado)
            {
                PlayerPrefs.SetInt("NivelDesbloqueado", nivelActual);
                PlayerPrefs.Save();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !yaActivo)
        {
            yaActivo = true;

            // 🪙 Ocultar moneda (NO desactivar el objeto)
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;

            // 🛑 Detener jugador
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }

            StartCoroutine(FinalizarNivel());
        }
    }

    IEnumerator FinalizarNivel()
    {
        // 🟢 Mostrar texto
        if (textoVictoria != null)
            textoVictoria.SetActive(true);

        // 💾 GUARDAR PROGRESO
        // Guardar usando SaveManager
        if (Save.SaveManager.Instance != null)
        {
            Save.SaveManager.Instance.SetNivelDesbloqueadoIfHigher(nivelActual + 1);
            Save.SaveManager.Instance.SetNivelCompletadoIfHigher(nivelActual);
            // Si ya se completaron los 4 niveles, reiniciar progreso para comenzar desde 1
            if (Save.SaveManager.Instance.GetNivelCompletado() >= 4)
            {
                Save.SaveManager.Instance.ResetProgress();
            }
        }
        else
        {
            int desbloqueado = PlayerPrefs.GetInt("NivelDesbloqueado", 1);

            if (nivelActual >= desbloqueado)
            {
                PlayerPrefs.SetInt("NivelDesbloqueado", nivelActual + 1);
            }

            int completado = PlayerPrefs.GetInt("NivelCompletado", 0);

            if (nivelActual > completado)
            {
                PlayerPrefs.SetInt("NivelCompletado", nivelActual);
            }

            PlayerPrefs.Save();
        }

        // ⏳ Esperar antes de salir
        yield return new WaitForSeconds(tiempoEspera);

        // Si el nivel completado es 2, ir directamente al Nivel_3, sino volver al mapa
        if (nivelActual == 2)
        {
            SceneManager.LoadScene("Nivel_3");
        }
        else
        {
            // 🔙 Volver al mapa
            SceneManager.LoadScene(escenaMenu);
        }
    }
}
