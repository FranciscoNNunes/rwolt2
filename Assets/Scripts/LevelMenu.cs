using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    public Button[] buttons;

    [SerializeField] private int totalDeFases = 6; 
    [SerializeField] private string Cutscene1 = "CutsceneFinal";

    private void Awake()
    {
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = false;
        }
        for (int i = 0; i < unlockedLevel; i++)
        {
            buttons[i].interactable = true;
        }
    }

    public void OpenLevel(int levelId)
    {
        if (levelId == 1)
        {
            SceneManager.LoadScene("Cutscene");
        }
        else
        {
            string levelName = "Level " + levelId;
            SceneManager.LoadScene(levelName);
        }
    }

    public void ConcluirFaseAtual(int proximoNivelId)
    {
        int nivelDesbloquadoAtual = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if(proximoNivelId > nivelDesbloquadoAtual)
        {
            PlayerPrefs.SetInt("UnlockedLevel", proximoNivelId);
            PlayerPrefs.Save();
        }

        if (proximoNivelId > totalDeFases)
        {
            SceneManager.LoadScene(Cutscene1);
        }
        else
        {
            SceneManager.LoadScene("MenuLevel");
        }
    }
}
