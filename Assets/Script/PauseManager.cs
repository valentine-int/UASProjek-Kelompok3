using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject pausePanel;

    [Header("Panel yang memblokir pause (ESC dipakai panel itu)")]
    public GameObject[] blockingPanels;   // MainMenu, IntroStory, Inspect, Keypad

    [Header("Script player yang dimatikan saat pause")]
    public MonoBehaviour[] disableWhilePaused;

    bool isPaused;
    bool blockedLastFrame;

    void Start()
    {
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !blockedLastFrame)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    // Dicek di akhir frame supaya ESC yang baru saja menutup Inspect/Keypad
    // tidak langsung memunculkan pause di frame yang sama.
    void LateUpdate()
    {
        blockedLastFrame = AnyBlockingPanelOpen();
    }

    bool AnyBlockingPanelOpen()
    {
        foreach (var p in blockingPanels)
            if (p && p.activeSelf) return true;
        return false;
    }

    public void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        SetPlayerEnabled(false);

        Time.timeScale = 0f;
        AudioListener.pause = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        SetPlayerEnabled(true);

        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Restart()
    {
        // Ulang langsung ke gameplay, tanpa melewati menu utama
        StartScreenManager.skipMenuOnLoad = true;
        ReloadScene();
    }

    public void BackToMainMenu()
    {
        StartScreenManager.skipMenuOnLoad = false;
        ReloadScene();
    }

    void ReloadScene()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void SetPlayerEnabled(bool state)
    {
        foreach (var s in disableWhilePaused)
            if (s) s.enabled = state;
    }
}