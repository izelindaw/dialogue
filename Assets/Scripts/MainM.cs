using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuUGUI : MonoBehaviour
{
    [Header("Botões")]
    public Button btnPlay;
    public Button btnSettings;
    public Button btnQuit;

    private void Start()
    {
        // Vincula os métodos aos botões
        btnPlay.onClick.AddListener(OnPlayClicked);
        btnSettings.onClick.AddListener(OnSettingsClicked);
        btnQuit.onClick.AddListener(OnQuitClicked);
    }

    private void OnPlayClicked()
    {
        SceneManager.LoadScene("GameScene");
    }

    private void OnSettingsClicked()
    {
        Debug.Log("Abrir configurações");
    }

    private void OnQuitClicked()
    {
        Application.Quit();
        Debug.Log("Saindo...");
    }
}