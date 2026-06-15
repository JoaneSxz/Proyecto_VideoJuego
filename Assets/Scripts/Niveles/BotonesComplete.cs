using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonesComplete : MonoBehaviour
{
    // Llamar desde el botón "Continuar" en el canvas de Nivel Completado
    public void ContinuarANivel2()
    {
        // asegurarse de reanudar el tiempo en caso de que el juego estuviera pausado
        Time.timeScale = 1f;

        // determinar siguiente nivel desbloqueado
        int siguiente = 2;
        if (Save.SaveManager.Instance != null)
        {
            siguiente = Save.SaveManager.Instance.GetNivelDesbloqueado();
        }
        else
        {
            siguiente = PlayerPrefs.GetInt("NivelDesbloqueado", 1);
        }

        // asegurar guardar antes de cambiar
        if (Save.SaveManager.Instance != null)
            Save.SaveManager.Instance.SaveNow();

        // si el siguiente nivel está fuera del rango esperado, volver al mapa
        if (siguiente <= 0)
        {
            SceneManager.LoadScene("MapaNiveles");
            return;
        }

        string nombreEscena = "Nivel_" + siguiente;
        SceneManager.LoadScene(nombreEscena);
    }

    // Llamar desde el botón "Volver al mapa" en el canvas de Nivel Completado
    public void VolverAMapaNiveles()
    {
        Time.timeScale = 1f;
        if (Save.SaveManager.Instance != null)
            Save.SaveManager.Instance.SaveNow();

        SceneManager.LoadScene("MapaNiveles");
    }
}
