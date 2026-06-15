using UnityEngine;
using UnityEngine.SceneManagement;

public class VolverMenu : MonoBehaviour
{
    // Función para volver al menú principal
    public void IrAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}