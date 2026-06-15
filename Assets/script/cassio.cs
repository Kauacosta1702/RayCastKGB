using UnityEngine;

public class cassio : MonoBehaviour
{
    public GameObject prefab;
    public Vector3 posicao;
    public int quantidades = 20;
    public string Tag = "cassio";

    void Start()
    {
        Spawnar();
    }

    void Spawnar()
    {
        for (int i = 0; i < quantidades; i++)
        {

            float x = Random.Range(-7.35f, 11.35f);
            float y = Random.Range(0.5f, 11.45f);
            float z = Random.Range(-4.0f, 12.25f);
            posicao = new Vector3(x, y, z);
            GameObject clone = Instantiate(prefab, posicao, Quaternion.identity);
         
            clone.tag = "Cassio";
        }
    }
}