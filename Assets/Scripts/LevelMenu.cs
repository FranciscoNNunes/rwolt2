using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    public Button[] buttons;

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
        string levelName = "Level " + levelId;
        SceneManager.LoadScene(levelName);
    }
    public void ConcluirFaseAtual(int proximoNivelId)
    {
        int nivelDesbloquadoAtual = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if(proximoNivelId > nivelDesbloquadoAtual)
        {
            PlayerPrefs.SetInt("UnlockedLevel", proximoNivelId);
            PlayerPrefs.Save();
        }

        SceneManager.LoadScene("MenuLevel");
    }
}
