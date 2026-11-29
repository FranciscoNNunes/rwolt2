using UnityEngine;
using System.Collections;
public class EntradaDoCastelo : MonoBehaviour
{
    private Animator animCastle;
    private bool portaAberta = false;

    [SerializeField] private float tempoDaAnimacao = 1.0f;
    private FinishPoint finishPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animCastle = GetComponent<Animator>();
        finishPoint = GetComponent<FinishPoint>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !portaAberta) 
        {
            portaAberta = true;

            if(animCastle != null)
            {
                animCastle.SetTrigger("Aberto");
            }

            StartCoroutine(EsperarAnimacaoEConcluir());
        }
    }
    IEnumerator EsperarAnimacaoEConcluir()
    {
        yield return new WaitForSeconds(tempoDaAnimacao);

        if(finishPoint != null)
        {
            finishPoint.FinalizarFase();
        }
    }
}
