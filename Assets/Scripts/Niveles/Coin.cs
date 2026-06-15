using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool recogida = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (recogida)
            return;

        if (other.CompareTag("Player"))
        {
            recogida = true;

            CoinManager.Instance.AgregarMoneda();

            // guardar estado de escena (las monedas se guardan en CoinManager)
            if (Save.SaveManager.Instance != null)
                Save.SaveManager.Instance.SaveNow();

            Destroy(gameObject);
        }
    }
}