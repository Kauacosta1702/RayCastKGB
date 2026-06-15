using System.Collections;
using System.IO;
using UnityEngine;

public class RayCat2 : MonoBehaviour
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
            float x = Random.Range(-7f, 11.186f);
            float y = Random.Range(0.495f, 10.0f);
            float z = Random.Range(-6.0f, 12.361f);

            Vector3 position = new Vector3(x, y, z);

            GameObject prefab = Resources.Load<GameObject>("Pato");

            GameObject pato = Instantiate(prefab, position, Quaternion.Euler(260, 0, 180));

            pato.AddComponent<PatoIA>();

            yield return new WaitForSeconds(4);
        }
    }
}
