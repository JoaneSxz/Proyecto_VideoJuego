using System.IO;
using UnityEngine;

namespace Save
{
    [System.Serializable]
    public class SaveData
    {
        public int NivelDesbloqueado = 1;
        public int NivelCompletado = 0;
        public int MonedasActuales = 0;
        public int Vidas = 3;
        public bool PremioVidaOtorgado = false;
    }

    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance;

        private string filePath;
        public SaveData data = new SaveData();

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            filePath = Path.Combine(Application.persistentDataPath, "savegame.json");
            Load();
        }

        public void Load()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
                }
                catch
                {
                    data = new SaveData();
                }
            }
            else
            {
                data = new SaveData();
                Save();
            }
        }

        public void Save()
        {
            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(filePath, json);
            }
            catch { }
        }

        public void SaveNow() => Save();

        // Getters
        public int GetNivelDesbloqueado() => data.NivelDesbloqueado;
        public int GetNivelCompletado() => data.NivelCompletado;
        public int GetMonedas() => data.MonedasActuales;
        public int GetVidas() => data.Vidas;
        public bool IsPremioVidaOtorgado() => data.PremioVidaOtorgado;

        // Setters / helpers
        public void SetNivelDesbloqueadoIfHigher(int nivel)
        {
            if (nivel > data.NivelDesbloqueado)
            {
                data.NivelDesbloqueado = nivel;
                Save();
            }
        }

        public void SetNivelCompletadoIfHigher(int nivel)
        {
            if (nivel > data.NivelCompletado)
            {
                data.NivelCompletado = nivel;
                Save();
            }
        }

        public void SetMonedas(int monedas)
        {
            data.MonedasActuales = Mathf.Max(0, monedas);
            Save();
        }

        public void SetVidas(int vidas)
        {
            data.Vidas = Mathf.Max(0, vidas);
            Save();
        }

        public void MarkPremioVidaOtorgado()
        {
            data.PremioVidaOtorgado = true;
            Save();
        }

        // Reiniciar progreso de niveles a estado inicial (desbloqueado = 1, completado = 0)
        public void ResetProgress()
        {
            data.NivelDesbloqueado = 1;
            data.NivelCompletado = 0;
            Save();
        }
    }
}
