using UnityEngine;
using TMPro;

public class SafeKeypad : MonoBehaviour
{
    public TextMeshProUGUI codeDisplayText;
    public string correctCode = "4275";
    private string currentInput = "";

    void OnEnable()
    {
        ClearCode();
    }

    public void PressDigit(string digit)
    {
        if (currentInput.Length >= 4) return;
        currentInput += digit;
        UpdateDisplay();
        if (PuzzleManager.Instance != null)
            PuzzleManager.Instance.PlaySFX(PuzzleManager.Instance.sfxKeypadBeep);
    }

    public void ClearCode()
    {
        currentInput = "";
        if (codeDisplayText != null) codeDisplayText.text = "----";
    }

    public void SubmitCode()
    {
        if (currentInput == correctCode)
        {
            PuzzleManager.Instance.UnlockSafe();
        }
        else
        {
            currentInput = "";
            if (codeDisplayText != null) codeDisplayText.text = "SALAH";
            if (PuzzleManager.Instance != null)
                PuzzleManager.Instance.PlaySFX(PuzzleManager.Instance.sfxKeypadError);
        }
    }

    void UpdateDisplay()
    {
        if (codeDisplayText != null)
            codeDisplayText.text = currentInput.PadRight(4, '-');
    }
}