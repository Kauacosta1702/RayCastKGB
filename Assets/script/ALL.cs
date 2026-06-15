using UnityEngine;

public class ALL : MonoBehaviour
{
    void Update()
    {
        // Raycast normal - botão esquerdo
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 500f))
            {
                if (hit.collider.transform.root.CompareTag("Pato"))
                {
                    Destroy(hit.collider.transform.root.gameObject);
                }
            }
        }

        // RaycastAll - tecla E
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = new Ray(
                Camera.main.transform.position,
                Camera.main.transform.forward
            );

            RaycastHit[] hits = Physics.RaycastAll(ray, 1000f);

            Debug.Log("Objetos encontrados: " + hits.Length);

            int quantidade = 0;

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.transform.root.CompareTag("Pato"))
                {
                    quantidade++;

                    Renderer rend = hit.collider.GetComponentInChildren<Renderer>();

                    if (rend != null)
                    {
                        rend.material = new Material(rend.material);
                        rend.material.color = Color.red;
                    }
                }
            }

            Debug.Log("Patos detectados: " + quantidade);
        }
    }
}