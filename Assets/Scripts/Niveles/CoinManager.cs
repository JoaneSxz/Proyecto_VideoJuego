using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    public TextMeshProUGUI coinText;

    public int monedasActuales = 0;
    public int monedasMaximas = 8;
    private bool premioVidaOtorgado = false;

    private void Awake()
    {
        Instance = this;
        // sincronizar desde guardado
        if (Save.SaveManager.Instance != null)
        {
            monedasActuales = Save.SaveManager.Instance.GetMonedas();
            premioVidaOtorgado = Save.SaveManager.Instance.IsPremioVidaOtorgado();
        }
    }

    private void Start()
    {
        ActualizarUI();
    }

    public void AgregarMoneda()
    {
        monedasActuales++;

        if (monedasActuales > monedasMaximas)
            monedasActuales = monedasMaximas;

        // si recoge todas las monedas y aún no se otorgó la vida extra
        if (!premioVidaOtorgado && monedasActuales >= monedasMaximas)
        {
            premioVidaOtorgado = true;
            if (LifeManager.Instance != null && !LifeManager.Instance.IsGameOver)
            {
                LifeManager.Instance.AgregarVida();
            }

            if (Save.SaveManager.Instance != null)
            {
                Save.SaveManager.Instance.MarkPremioVidaOtorgado();
            }
        }

        // guardar progreso de monedas
        if (Save.SaveManager.Instance != null)
            Save.SaveManager.Instance.SetMonedas(monedasActuales);

        ActualizarUI();
    }

    void ActualizarUI()
    {
        coinText.text = monedasActuales + "/" + monedasMaximas;
    }

}
