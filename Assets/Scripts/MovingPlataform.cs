using UnityEngine;

public class MovingPlataform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    public Vector3 targetPosition;

    private Vector3 ultimaPosicao;

    private Rigidbody2D playerRb;
    void Start()
    {
        targetPosition = pointB.position;
        ultimaPosicao = transform.position;
    }


    void FixedUpdate()
    {
        ultimaPosicao = transform.position;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.fixedDeltaTime);

        Vector3 deslocamento = transform.position - ultimaPosicao;

        if(playerRb != null)
        {
            playerRb.position += (Vector2)deslocamento;
        }
        
        if(Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {

            targetPosition = (targetPosition == pointB.position) ? pointA.position : pointB.position;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            playerRb = null;
        }
    }
}
