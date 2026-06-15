using UnityEngine;

public class PatoIA : MonoBehaviour
{
    public float speed = 2.5f;
    private Transform alvo;
    private bool podeAndar = true;

    void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
         
            col = gameObject.AddComponent<BoxCollider>();
        }
        col.isTrigger = true; 

       
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true; 

        EscolherMilhoMaisProximo();
    }

    void Update()
    {
        if (!podeAndar) return;

        if (alvo == null)
        {
            EscolherMilhoMaisProximo();
            return;
        }

        
        transform.position = Vector3.MoveTowards(
            transform.position,
            alvo.position,
            speed * Time.deltaTime
        );

        
        transform.LookAt(alvo);
        transform.Rotate(270f, 0f, 0f);
    }

    void EscolherMilhoMaisProximo()
    {
        GameObject[] milhos = GameObject.FindGameObjectsWithTag("Milho");

        if (milhos.Length == 0) return;

        float menorDistancia = Mathf.Infinity;
        Transform melhor = null;

        foreach (GameObject milho in milhos)
        {
            if (milho == null) continue;

            float dist = Vector3.Distance(transform.position, milho.transform.position);

            if (dist < menorDistancia)
            {
                menorDistancia = dist;
                melhor = milho.transform;
            }
        }

        alvo = melhor;
    }

    
    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Cerca"))
        {
            podeAndar = false; 
        }
    }
}