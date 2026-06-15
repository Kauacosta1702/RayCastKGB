using UnityEngine;
using System.Collections;

public class RayCat : MonoBehaviour
{
    public Vector3 posicao;
    public RaycastHit hitData;
    public Transform Milho;

    void Start()
    {
        StartCoroutine(GerarTarget());
    }

    void Update()
    {

        // 2. SISTEMA DE CLIQUE (TIRO/DESTRUIR PATO)
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 300f))
            {
                if (hit.collider.transform.root.CompareTag("Pato"))
                {
                    Destroy(hit.collider.transform.root.gameObject);
                }
            }
        }
    }


    private IEnumerator GerarTarget()
    {
        while (true)
        {
            float x = Random.Range(-60f, 60f);
            float y = 0.5f;
            float z = Random.Range(-60f, 60f);

            Vector3 position = new Vector3(x, y, z);

            GameObject prefab = Resources.Load<GameObject>("Pato");

            GameObject pato = Instantiate(prefab, position, Quaternion.identity);

            pato.AddComponent<PatoIA>();

            yield return new WaitForSeconds(2);
        }
    }
}