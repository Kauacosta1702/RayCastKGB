using UnityEngine;

public class Milho : MonoBehaviour
{
    public static Transform[] todosMilhos;

    void Start()
    {
        Invoke("AtualizarMilhos", 0.1f);
    }

    void AtualizarMilhos()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Milho");

        todosMilhos = new Transform[objs.Length];

        for (int i = 0; i < objs.Length; i++)
        {
            todosMilhos[i] = objs[i].transform;
        }
    }
}