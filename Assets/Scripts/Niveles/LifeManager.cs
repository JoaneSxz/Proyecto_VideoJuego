using UnityEngine;
using UnityEngine.UI;

public class LifeManager : MonoBehaviour
{
    public static LifeManager Instance;

    public Image[] corazones;

    public Sprite corazonLleno;
    public Sprite corazonVacio;

    public GameObject panelGameOver;

    private int vidas = 3;
    public bool IsGameOver { get; private set; } = false;

    void Awake()
    {
        Instance = this;
        // asegurar que las vidas no excedan el número de corazones disponibles
        if (corazones != null && corazones.Length > 0)
        {
            // sincronizar vidas desde guardado
            if (Save.SaveManager.Instance != null)
            {
                vidas = Save.SaveManager.Instance.GetVidas();
            }

            vidas = Mathf.Clamp(vidas, 0, corazones.Length);
            UpdateHearts();
        }

        if (panelGameOver != null)
            panelGameOver.SetActive(false);
    }

    public void PerderVida()
    {
        if (IsGameOver) return;

        vidas = Mathf.Max(vidas - 1, 0);

        UpdateHearts();

        if (vidas <= 0)
        {
            Debug.Log("GAME OVER");
            if (panelGameOver != null)
            {
                panelGameOver.SetActive(true);
            }

            // pausar el juego y mostrar game over
            Time.timeScale = 0f;
            IsGameOver = true;
            // guardar estado
            if (Save.SaveManager.Instance != null)
                Save.SaveManager.Instance.SetVidas(vidas);
        }
    }

    public void GameOverImmediate()
    {
        if (IsGameOver) return;

        // For immediate game over (e.g., wrong answer), set vidas to 0 and show panel
        vidas = 0;
        UpdateHearts();

        if (panelGameOver != null)
            panelGameOver.SetActive(true);

        Time.timeScale = 0f;
        IsGameOver = true;
        Debug.Log("GAME OVER (immediate)");
        if (Save.SaveManager.Instance != null)
            Save.SaveManager.Instance.SetVidas(vidas);
    }

    public void AgregarVida()
    {
        if (IsGameOver) return;

        if (corazones == null || corazones.Length == 0) return;

        vidas = Mathf.Min(vidas + 1, corazones.Length);
        UpdateHearts();
        if (Save.SaveManager.Instance != null)
            Save.SaveManager.Instance.SetVidas(vidas);
    }

    private void UpdateHearts()
    {
        if (corazones == null) return;

        for (int i = 0; i < corazones.Length; i++)
        {
            corazones[i].sprite = (i < vidas) ? corazonLleno : corazonVacio;
        }
    }
}