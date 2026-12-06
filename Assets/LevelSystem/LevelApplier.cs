using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelApplier : MonoBehaviour
{
    public TMP_Text teksTimer;
    public TMP_Text teksHint;
    public GameObject panelWaktuHabis;

    public float waktuMedium = 600f; // 10 menit
    public float waktuHard = 300f;   // 5 menit

    public float durasiHint = 60f;  // hint hilang setelah 1 menit

    float sisaWaktu;
    float waktuHint;
    bool hintAktif;
    bool pakaiTimer;
    bool waktuHabis;
    bool sudahDiterapkan;

    void Start()
    {
        // Sembunyikan semua dulu, baru dipasang setelah game mulai
        teksHint.gameObject.SetActive(false);
        teksTimer.gameObject.SetActive(false);
        if (panelWaktuHabis != null) panelWaktuHabis.SetActive(false);
    }

    void Update()
    {
        // Tunggu sampai game benar-benar jalan (menu dan cerita sudah lewat)
        if (!sudahDiterapkan)
        {
            if (Time.timeScale > 0f) Terapkan();
            return;
        }

        if (hintAktif)
        {
            waktuHint -= Time.deltaTime;
            if (waktuHint <= 0f)
            {
                hintAktif = false;
                teksHint.gameObject.SetActive(false);
            }
        }

        if (!pakaiTimer || waktuHabis) return;

        sisaWaktu -= Time.deltaTime;
        if (sisaWaktu < 0f) sisaWaktu = 0f;

        int menit = Mathf.FloorToInt(sisaWaktu / 60f);
        int detik = Mathf.FloorToInt(sisaWaktu % 60f);
        teksTimer.text = menit.ToString("00") + ":" + detik.ToString("00");

        if (sisaWaktu <= 0f)
        {
            waktuHabis = true;
            if (panelWaktuHabis != null) panelWaktuHabis.SetActive(true);
            Invoke(nameof(KembaliKeMenu), 3f);
        }
    }

    void Terapkan()
    {
        sudahDiterapkan = true;
        int t = GameSettings.Tingkat;

        hintAktif = (t == 0);
        waktuHint = durasiHint;
        teksHint.gameObject.SetActive(hintAktif);

        pakaiTimer = t > 0;
        sisaWaktu = (t == 1) ? waktuMedium : waktuHard;
        teksTimer.gameObject.SetActive(pakaiTimer);
    }

    void KembaliKeMenu()
    {
        // Muat ulang scene game, balik ke menu utama
        StartScreenManager.skipMenuOnLoad = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
