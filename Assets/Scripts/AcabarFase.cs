using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AcabarFase : MonoBehaviour
{
    public FinishPoint finishPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        finishPoint = GetComponent<FinishPoint>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            finishPoint.FinalizarFase();
        }
    }
}
