using UnityEngine;

public class Movimentacao : MonoBehaviour
{
    public float velocidade = 10f;

    private CharacterController controller;

    void Start()
    {
        
        controller = GetComponent<CharacterController>();

        if (controller == null)
        {
            Debug.LogError("Por favor, adicione um componente 'Character Controller' no objeto " + gameObject.name);
        }
    }

    void Update()
    {
        
        if (controller == null) return;

        
        float moverHorizontal = Input.GetAxis("Horizontal");
        float moverVertical = Input.GetAxis("Vertical");

        
        Vector3 direcao = new Vector3(moverHorizontal, 0f, moverVertical);

       
        Vector3 movimentoRelativo = transform.TransformDirection(direcao);

        
        controller.Move(movimentoRelativo * velocidade * Time.deltaTime);
    }
}