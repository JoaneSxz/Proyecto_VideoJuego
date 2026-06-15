using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject interfazJuego;
    public GameObject interfazPregunta;

    public GameObject personaje;
    public GameObject monedas;
    public GameObject escenario;

    public void MostrarPregunta()
    {
        // mantener la interfaz de juego activa para que elementos como las vidas
        // (corazones) sigan visibles mientras se muestra la pregunta
        interfazPregunta.SetActive(true);

        personaje.SetActive(false);
        monedas.SetActive(false);
        escenario.SetActive(false);

        Time.timeScale = 0f;
    }

    public void CerrarPregunta()
    {
        interfazPregunta.SetActive(false);

        personaje.SetActive(true);
        monedas.SetActive(true);
        escenario.SetActive(true);

        Time.timeScale = 1f;
    }
}