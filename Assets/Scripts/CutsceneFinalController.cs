using UnityEngine;
using UnityEngine.SceneManagement;

public class GerenciadorCutsceneFinal : MonoBehaviour
{
    [SerializeField] private string Menu = "MenuPrincipal";

    void Start()
    {

    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            IrParaMenu();
        }
    }

    public void IrParaMenu()
    {
        SceneManager.LoadScene(Menu);
    }
}
