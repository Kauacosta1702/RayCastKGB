using UnityEngine;

public class cerca : MonoBehaviour
{
    public GameObject cercaPrefab;
    public float distancia = 3f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            CriarCerca();
        }
    }

    void CriarCerca()
    {
        Vector3 spawnPos = transform.position + transform.forward * distancia;

        GameObject cerca = Instantiate(cercaPrefab, spawnPos, transform.rotation);

        cerca.tag = "Cerca";
    }
}