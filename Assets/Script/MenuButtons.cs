using UnityEngine;

public class MenuButtons : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject levelPanel;

    public void OnMulai()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (levelPanel != null) levelPanel.SetActive(true);
    }

    public void OnKeluar()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
