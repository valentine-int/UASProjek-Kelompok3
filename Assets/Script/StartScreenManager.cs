using System.Collections;
using UnityEngine;
using TMPro;

public class StartScreenManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject levelPanel;
    public GameObject introStoryPanel;

    [Header("Intro Story")]
    public TMP_Text synopsisText;
    public CanvasGroup synopsisGroup;       // CanvasGroup di Synopsis_Text
    public TMP_Text continueButtonLabel;    // teks di dalam ContinueButton
    [TextArea(2, 5)]
    public string[] storyLines = new string[]
    {
        "Kamu diundang oleh Lord Julian ke perpustakaan pribadinya tepat tengah malam.",
        "Namun begitu kamu masuk, pintu terkunci dari luar dan sang pemilik lenyap tanpa jejak.",
        "Di ruang kerja dan arsip rahasianya tersembunyi empat Kunci Emas.",
        "Temukan semuanya sebelum fajar tiba, atau kamu akan terjebak selamanya."
    };
    public float fadeDuration = 0.4f;

    [Header("Opsional")]
    public GameObject hudRoot;
    public MonoBehaviour[] disableWhileMenu;
    public static bool skipMenuOnLoad;

    int lineIndex = 0;
    bool isFading = false;

    void Start()
    {
        if (levelPanel) levelPanel.SetActive(false);

        if (skipMenuOnLoad)
        {
            skipMenuOnLoad = false;
            mainMenuPanel.SetActive(false);
            StartGame();
        }
        else
        {
            ShowMainMenu();
        }
    }

    void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        if (levelPanel) levelPanel.SetActive(false);
        introStoryPanel.SetActive(false);
        if (hudRoot) hudRoot.SetActive(false);
        SetPlayerEnabled(false);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Tombol MULAI: buka panel pilih level dulu
    public void OnPlayClicked()
    {
        mainMenuPanel.SetActive(false);

        if (levelPanel)
        {
            levelPanel.SetActive(true);
        }
        else
        {
            MulaiIntro();
        }
    }

    // Tombol Easy / Medium / Hard: 0 = Easy, 1 = Medium, 2 = Hard
    public void PilihLevel(int tingkat)
    {
        GameSettings.Tingkat = tingkat;
        if (levelPanel) levelPanel.SetActive(false);
        MulaiIntro();
    }

    void MulaiIntro()
    {
        introStoryPanel.SetActive(true);

        lineIndex = 0;
        synopsisText.text = storyLines[0];
        if (synopsisGroup) synopsisGroup.alpha = 1f;
        UpdateButtonLabel();
    }

    // Dipakai ContinueButton: lanjut ke teks berikutnya, atau mulai game di teks terakhir
    public void OnContinueClicked()
    {
        if (isFading) return;

        if (lineIndex < storyLines.Length - 1)
        {
            lineIndex++;
            StartCoroutine(ChangeLine(storyLines[lineIndex]));
        }
        else
        {
            StartGame();
        }
    }

    IEnumerator ChangeLine(string newText)
    {
        isFading = true;

        // Fade out (pakai unscaledDeltaTime karena Time.timeScale = 0)
        if (synopsisGroup)
            for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                synopsisGroup.alpha = 1f - t / fadeDuration;
                yield return null;
            }

        synopsisText.text = newText;
        UpdateButtonLabel();

        // Fade in
        if (synopsisGroup)
            for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                synopsisGroup.alpha = t / fadeDuration;
                yield return null;
            }

        if (synopsisGroup) synopsisGroup.alpha = 1f;
        isFading = false;
    }

    void UpdateButtonLabel()
    {
        if (!continueButtonLabel) return;
        bool isLast = lineIndex >= storyLines.Length - 1;
        continueButtonLabel.text = isLast ? "MULAI" : "LANJUTKAN";
    }

    void StartGame()
    {
        introStoryPanel.SetActive(false);
        if (hudRoot) hudRoot.SetActive(true);
        SetPlayerEnabled(true);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void SetPlayerEnabled(bool state)
    {
        foreach (var s in disableWhileMenu)
            if (s) s.enabled = state;
    }
}
