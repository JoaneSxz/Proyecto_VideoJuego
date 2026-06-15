using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public int levelIndex;

    public Button button;
    public Image imagen;

    public Sprite spriteBloqueado;     // gris con candado
    public Sprite spriteDesbloqueado;  // azul
    public Sprite spriteCompletado;    // verde

    void Start()
    {
        int nivelDesbloqueado = 1;
        int nivelCompletado = 0;

        if (Save.SaveManager.Instance != null)
        {
            nivelDesbloqueado = Save.SaveManager.Instance.GetNivelDesbloqueado();
            nivelCompletado = Save.SaveManager.Instance.GetNivelCompletado();
        }
        else
        {
            nivelDesbloqueado = PlayerPrefs.GetInt("NivelDesbloqueado", 1);
            nivelCompletado = PlayerPrefs.GetInt("NivelCompletado", 0);
        }

        // 🟢 COMPLETADO (se puede volver a jugar)
        if (levelIndex <= nivelCompletado)
        {
            button.interactable = true;
            imagen.sprite = spriteCompletado;
        }
        // 🔵 DISPONIBLE
        else if (levelIndex <= nivelDesbloqueado)
        {
            button.interactable = true;
            imagen.sprite = spriteDesbloqueado;
        }
        // 🔒 BLOQUEADO
        else
        {
            button.interactable = false;
            imagen.sprite = spriteBloqueado;
        }
    }
}