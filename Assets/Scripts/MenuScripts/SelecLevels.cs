using UnityEngine;
using UnityEngine.SceneManagement;

public class SelecLevels : MonoBehaviour
{
    public void CambiarEscena(string nombre)
    {
        // antes de cambiar, guardar estado actual
        if (Save.SaveManager.Instance != null)
            Save.SaveManager.Instance.SaveNow();

        SceneManager.LoadScene(nombre);
    }
}
