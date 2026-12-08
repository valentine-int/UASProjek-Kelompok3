using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;

    [Header("Key Progress")]
    public int keysCollected = 0;
    public int totalKeysRequired = 3;
    public TextMeshProUGUI keyCounterText;

    [Header("Safe Objects (Old_Safe)")]
    public GameObject safeDoorClosed; // Drag group_0 ke sini
    public GameObject safeDoorOpen;   // Drag group_7 ke sini
    public bool isSafeUnlocked = false;

    [Header("Keypad")]
    public SafeKeypad keypad; // Drag objek yang punya SafeKeypad ke sini
    private InteractableObject currentSafe;
    private bool kotakOpened = false;

    [Header("UI Panels")]
    public GameObject inspectPanel;
    public TextMeshProUGUI inspectBodyText;
    public GameObject keypadPanel;
    public GameObject winPanel;

    [Header("Audio SFX")]
    public AudioSource sfxSource;
    public AudioClip sfxKeyPickup;
    public AudioClip sfxPaperRustle;
    public AudioClip sfxWoodOpen;
    public AudioClip sfxDoorLocked;
    public AudioClip sfxDoorHeavyOpen;
    public AudioClip sfxKeypadBeep;
    public AudioClip sfxKeypadError;
    public AudioClip sfxSafeUnlock;
    public AudioClip sfxWin;

    public static bool closedThisFrame = false;
    private float openedTime = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateKeyUI();
        if (safeDoorClosed != null) safeDoorClosed.SetActive(true);
        if (safeDoorOpen != null) safeDoorOpen.SetActive(false);
    }

    void Update()
    {
        closedThisFrame = false;

        if (inspectPanel != null && inspectPanel.activeSelf)
        {
            if (Time.time - openedTime > 0.15f && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E)))
            {
                CloseInspect();
                closedThisFrame = true;
            }
        }
        else if (keypadPanel != null && keypadPanel.activeSelf)
        {
            if (Time.time - openedTime > 0.15f && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E)))
            {
                CloseKeypad();
                closedThisFrame = true;
            }
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }

    public void AddKey()
    {
        keysCollected++;
        UpdateKeyUI();
        PlaySFX(sfxKeyPickup);
    }

    void UpdateKeyUI()
    {
        if (keyCounterText != null)
            keyCounterText.text = $"Kunci Emas: {keysCollected} / {totalKeysRequired}";
    }

    public void ShowInspect(string content)
    {
        if (inspectBodyText != null) inspectBodyText.text = content;
        if (inspectPanel != null) inspectPanel.SetActive(true);
        openedTime = Time.time;
        PlayerMovement.SetCursorState(false);
    }

    public void CloseInspect()
    {
        if (inspectPanel != null) inspectPanel.SetActive(false);
        PlayerMovement.SetCursorState(true);
    }

    bool IsKotak(InteractableObject s)
    {
        return s != null && s.keypadCode != "4275";
    }

    public void OpenKeypad(InteractableObject src = null)
    {
        currentSafe = src;
        bool already = IsKotak(src) ? kotakOpened : isSafeUnlocked;
        if (already) return;
        if (keypad != null) keypad.correctCode = (src != null) ? src.keypadCode : "4275";
        if (keypadPanel != null) keypadPanel.SetActive(true);
        openedTime = Time.time;
        PlayerMovement.SetCursorState(false);
    }

    public void CloseKeypad()
    {
        if (keypadPanel != null) keypadPanel.SetActive(false);
        PlayerMovement.SetCursorState(true);
    }

    public void UnlockSafe()
    {
        if (IsKotak(currentSafe))
        {
            kotakOpened = true;
            if (currentSafe.closedVisual != null) currentSafe.closedVisual.SetActive(false);
            if (currentSafe.openVisual != null) currentSafe.openVisual.SetActive(true);
            CloseKeypad();
            PlaySFX(sfxSafeUnlock);
            if (currentSafe.triggersWin)
            {
                TriggerWin();
            }
            else
            {
                ShowInspect(string.IsNullOrEmpty(currentSafe.unlockMessage) ? "Kotak terbuka!" : currentSafe.unlockMessage);
            }
            return;
        }

        isSafeUnlocked = true;
        if (safeDoorClosed != null) safeDoorClosed.SetActive(false);
        if (safeDoorOpen != null) safeDoorOpen.SetActive(true);
        CloseKeypad();
        PlaySFX(sfxSafeUnlock);
        ShowInspect("Brankas terbuka! Kunci Emas terakhir ada di dalamnya.");
    }

    public void TriggerWin()
    {
        if (winPanel != null) winPanel.SetActive(true);
        PlaySFX(sfxWin);
        PlayerMovement.SetCursorState(false);
    }

    public void RestartGame()
    {
        PlayerMovement.SetCursorState(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
