using UnityEngine;

public class MovingPlataform1 : MonoBehaviour
{
    private Vector3 ultimaPosicao;
    private Vector3 deslocamentoPlataforma;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ultimaPosicao = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        deslocamentoPlataforma = transform.position - ultimaPosicao;
        ultimaPosicao = transform.position;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {

            collision.transform.position += deslocamentoPlataforma;
        }
    }
}
