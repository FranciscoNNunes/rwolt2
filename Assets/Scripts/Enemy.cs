using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public playerLogic player;

    public bool persegueJogador = false;
    public bool inimigoVoador = true;
    public float velocidadeDoInimigo = 3f;
    public float distanciaDaVisao = 5f;
    public float distanciaDeAtaque = 1.5f;
    public float distanciaVerticalAtaque = 2f;

    public float vidaMaximaDoInimigo;

    public float vidaAtualDoInimigo;

    public int danoParaDar;

    public int chanceParaDropar;

    public GameObject itemParaDropar;

    private Animator anim;

    private SpriteRenderer spriteRenderer;
    [SerializeField] private bool eMago = false;

    private float tempoUltimoAtaque;
    public float cooldownAtaque = 1.5f;
    void Start()
    {
        vidaAtualDoInimigo = vidaMaximaDoInimigo;
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if(player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if(playerObj != null)
            {
            player = playerObj.GetComponent<playerLogic>();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(!persegueJogador || player == null)
        {
            DefinirAnimacaoAndar(false);
            return;
        }

            float distanciaX = Mathf.Abs(player.transform.position.x - transform.position.x);
            float distanciaY = Mathf.Abs(player.transform.position.y - transform.position.y);

            VisitarPlayer();

            if(distanciaX <= distanciaDeAtaque && distanciaY <= distanciaVerticalAtaque)
            {
               DefinirAnimacaoAndar(false);
               TentarAtacar();
            }
            else if (distanciaX <= distanciaDaVisao)
            {
                SeguirJogadorHorizontal();
            }
            else
            {
                DefinirAnimacaoAndar(false);
            }
    }

    private void SeguirJogadorHorizontal()
    {
        DefinirAnimacaoAndar(true);

        float novoX = Mathf.MoveTowards(transform.position.x, player.transform.position.x, velocidadeDoInimigo * Time.deltaTime);

        float alturaY = transform.position.y;
        if(inimigoVoador)
        {
            alturaY += Mathf.Sin(Time.time * 5f) * 0.01f;
        }
        transform.position = new Vector3(novoX, alturaY, transform.position.z);
    }
    private void VisitarPlayer()
    {
        if(spriteRenderer != null && player != null)
        {
            float diferencaX = player.transform.position.x - transform.position.x;

            if(Mathf.Abs(diferencaX) > 0.3f)
            {   
                if(diferencaX > 0)
                {
                spriteRenderer.flipX = false;
                }   
                else
                {
                spriteRenderer.flipX = true;
                }
            }
        }
    }
    private void TentarAtacar()
    {
        if(Time.time >= tempoUltimoAtaque + cooldownAtaque)
        {
            tempoUltimoAtaque = Time.time;

            DefinirAnimacaoAndar(false);

            if(anim != null && TemParametro("Attack"))
            {
                anim.SetTrigger("Attack");
            }
            if(player != null)
            {
            player.KBCount = player.KBTime;

            if(player.transform.position.x <= transform.position.x)
            {
            player.isKnockRight = true;
            }
            else
            {
            player.isKnockRight = false;
            }
            player.TakeDamage(danoParaDar);
            }
        }
        
    }
    private void DefinirAnimacaoAndar(bool andando)
    {
        if(anim != null && TemParametro("IsWalking"))
        {
            anim.SetBool("IsWalking", andando);
        }
    }
    private bool TemParametro(string nomeParametro)
    {
        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if(param.name == nomeParametro)
            {
                return true;
            }
        }
        return false;
    }
    public void MachucarInimigo(int danoParaReceber)
    {
        vidaAtualDoInimigo -= danoParaReceber;

        if(vidaAtualDoInimigo <= 0)
        {
            enabled = false;
            Collider2D col = GetComponent<Collider2D>();
            if(col != null) col.enabled = false;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if(rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.simulated = false;
            }

            if(anim != null && TemParametro("Death"))
            {
                anim.SetTrigger("Death");

                Invoke("DestruirInimigo", 0.6f);
            }
            else
            {
                DestruirInimigo();
            }

            int numeroAleatorio = Random.Range(0, 100);

            if(numeroAleatorio <= chanceParaDropar && itemParaDropar != null)
            { 
                Instantiate(itemParaDropar,transform.position,Quaternion.identity);

            }
        }
        else
        {
            if(anim != null && TemParametro("Hit"))
            {
                anim.SetTrigger("Hit");
            }
        }
    }
    public void DestruirInimigo()
    {
        Destroy(gameObject);
    }
}