using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionManager : MonoBehaviour
{
    public GameObject panelPregunta;

    public TMP_Text textoPregunta;


    public Button boton1;
    public Button boton2;
    public Button boton3;

    public TMP_Text textoBoton1;
    public TMP_Text textoBoton2;
    public TMP_Text textoBoton3;

    public TMP_Text numPreguntas;

    private int respuestasCorrectas = 0;
    private int totalPreguntas;

    // Indica si ya se respondieron todas las preguntas requeridas
    public bool IsLevelComplete { get { return respuestasCorrectas >= totalPreguntas; } }

    private Pregunta preguntaActual;

    public Pregunta[] preguntas;

    // preguntas seleccionadas aleatoriamente para este nivel (solo 3)
    private System.Collections.Generic.List<Pregunta> preguntasSeleccionadas;
    private System.Collections.Generic.List<Pregunta> preguntasDisponibles;

    public UIManager uiManager;

    void Start()
    {
        // Preguntas ampliadas
        preguntas = new Pregunta[]
        {
            new Pregunta() { enunciado = "3 + 2 = ?", respuesta1 = "4", respuesta2 = "5", respuesta3 = "6", respuestaCorrecta = 2 },
            new Pregunta() { enunciado = "7 - 3 = ?", respuesta1 = "4", respuesta2 = "5", respuesta3 = "3", respuestaCorrecta = 1 },
            new Pregunta() { enunciado = "4 + 4 = ?", respuesta1 = "8", respuesta2 = "9", respuesta3 = "7", respuestaCorrecta = 1 },

            new Pregunta() { enunciado = "5 + 5 = ?", respuesta1 = "9", respuesta2 = "10", respuesta3 = "11", respuestaCorrecta = 2 },
            new Pregunta() { enunciado = "6 - 2 = ?", respuesta1 = "3", respuesta2 = "4", respuesta3 = "2", respuestaCorrecta = 2 },
            new Pregunta() { enunciado = "2 * 3 = ?", respuesta1 = "5", respuesta2 = "6", respuesta3 = "4", respuestaCorrecta = 2 },
            new Pregunta() { enunciado = "9 - 4 = ?", respuesta1 = "5", respuesta2 = "6", respuesta3 = "4", respuestaCorrecta = 1 },
            new Pregunta() { enunciado = "3 * 3 = ?", respuesta1 = "6", respuesta2 = "8", respuesta3 = "9", respuestaCorrecta = 3 },
            new Pregunta() { enunciado = "10 - 7 = ?", respuesta1 = "2", respuesta2 = "3", respuesta3 = "4", respuestaCorrecta = 2 },
            new Pregunta() { enunciado = "7 + 2 = ?", respuesta1 = "9", respuesta2 = "8", respuesta3 = "10", respuestaCorrecta = 1 },

            new Pregunta() { enunciado = "8 / 2 = ?", respuesta1 = "2", respuesta2 = "4", respuesta3 = "6", respuestaCorrecta = 2 },
            new Pregunta() { enunciado = "1 + 7 = ?", respuesta1 = "8", respuesta2 = "7", respuesta3 = "9", respuestaCorrecta = 1 },
            new Pregunta() { enunciado = "12 - 5 = ?", respuesta1 = "6", respuesta2 = "7", respuesta3 = "5", respuestaCorrecta = 2 },
            new Pregunta() { enunciado = "4 * 2 = ?", respuesta1 = "6", respuesta2 = "8", respuesta3 = "10", respuestaCorrecta = 2 },
            new Pregunta() { enunciado = "14 / 7 = ?", respuesta1 = "1", respuesta2 = "2", respuesta3 = "3", respuestaCorrecta = 2 },

            new Pregunta() { enunciado = "9 + 1 = ?", respuesta1 = "10", respuesta2 = "9", respuesta3 = "11", respuestaCorrecta = 1 },
            new Pregunta() { enunciado = "11 - 6 = ?", respuesta1 = "4", respuesta2 = "5", respuesta3 = "6", respuestaCorrecta = 2 },
            new Pregunta() { enunciado = "3 * 4 = ?", respuesta1 = "12", respuesta2 = "11", respuesta3 = "9", respuestaCorrecta = 1 },
            new Pregunta() { enunciado = "15 - 5 = ?", respuesta1 = "8", respuesta2 = "9", respuesta3 = "10", respuestaCorrecta = 3 },
            new Pregunta() { enunciado = "2 + 9 = ?", respuesta1 = "11", respuesta2 = "10", respuesta3 = "12", respuestaCorrecta = 1 },

            new Pregunta() { enunciado = "6 * 2 = ?", respuesta1 = "12", respuesta2 = "14", respuesta3 = "10", respuestaCorrecta = 1 },
            new Pregunta() { enunciado = "20 / 5 = ?", respuesta1 = "2", respuesta2 = "4", respuesta3 = "5", respuestaCorrecta = 3 }
        };

        // seleccionar 3 preguntas aleatorias sin repetición para este nivel
        preguntasSeleccionadas = new System.Collections.Generic.List<Pregunta>();
        var indices = new System.Collections.Generic.List<int>();
        for (int i = 0; i < preguntas.Length; i++) indices.Add(i);

        int seleccionar = Mathf.Min(3, preguntas.Length);
        for (int i = 0; i < seleccionar; i++)
        {
            int r = Random.Range(0, indices.Count);
            int idx = indices[r];
            indices.RemoveAt(r);
            preguntasSeleccionadas.Add(preguntas[idx]);
        }

        // crear lista de disponibles (las que faltan por responder correctamente)
        preguntasDisponibles = new System.Collections.Generic.List<Pregunta>(preguntasSeleccionadas);

        totalPreguntas = preguntasSeleccionadas.Count;
        numPreguntas.text = respuestasCorrectas + "/" + totalPreguntas;
    }

    public void MostrarPregunta()
    {
        Debug.Log("MOSTRAR PREGUNTA");

        int indice = Random.Range(0, preguntas.Length);

        preguntaActual = preguntas[indice];

        textoPregunta.text = preguntaActual.enunciado;

        textoBoton1.text = preguntaActual.respuesta1;
        textoBoton2.text = preguntaActual.respuesta2;
        textoBoton3.text = preguntaActual.respuesta3;

        uiManager.MostrarPregunta();



    }
    public void Responder(int opcion)
    {
        if (opcion == preguntaActual.respuestaCorrecta)
        {
            Debug.Log("Correcta");

            respuestasCorrectas++;

            numPreguntas.text = respuestasCorrectas + "/" + totalPreguntas;

            // solo cerrar el panel cuando la respuesta sea correcta
            uiManager.CerrarPregunta();
        }
        else
        {
            // si es incorrecta, quitar una vida (y si llega a 0 el LifeManager finalizará el juego)
            if (LifeManager.Instance != null)
                LifeManager.Instance.PerderVida();
        }
    }


}

