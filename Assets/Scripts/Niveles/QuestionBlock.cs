using UnityEngine;

public class QuestionBlock : MonoBehaviour
{
    public QuestionManager manager;

    public GameObject textoPresionaE;

    private bool jugadorCerca = false;
    private bool usada = false;

    void Update()
    {
        if (jugadorCerca && !usada)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                usada = true;

                textoPresionaE.SetActive(false);

                manager.MostrarPregunta();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !usada)
        {
            jugadorCerca = true;

            textoPresionaE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;

            textoPresionaE.SetActive(false);
        }
    }
}