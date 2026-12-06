using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuLevel : MonoBehaviour
{
    public string namaSceneGame = "";

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void PilihEasy() { Mulai(0); }
    public void PilihMedium() { Mulai(1); }
    public void PilihHard() { Mulai(2); }

    void Mulai(int tingkat)
    {
        GameSettings.Tingkat = tingkat;
        SceneManager.LoadScene(namaSceneGame);
    }
}