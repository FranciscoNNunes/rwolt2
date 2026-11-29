using UnityEngine;
using UnityEngine.SceneManagement;

public class GerenciadorCutscene : MonoBehaviour
{
    
    [SerializeField] private string leve1 = "Level 1";

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            AvancarParaFase();
        }
    }
    public void AvancarParaFase()
    {
        SceneManager.LoadScene(leve1);
    }
}
