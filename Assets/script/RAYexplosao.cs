using UnityEngine;

public class RAYexplosao : MonoBehaviour
{
    public Transform cameraTransform;

    private int explosoesRestantes = 2;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (explosoesRestantes > 0)
            {
                explosoesRestantes--;

                Ray ray = new Ray(
                    cameraTransform.position,
                    cameraTransform.forward
                );

                RaycastHit[] hits = Physics.SphereCastAll(ray, 3f, 50f);

                Debug.Log("Explosão usada! Restam: " + explosoesRestantes);

                foreach (RaycastHit hit in hits)
                {
                    if (hit.collider.transform.root.CompareTag("Pato"))
                    {
                        Destroy(hit.collider.transform.root.gameObject);
                    }
                }
            }
            else
            {
                Debug.Log("Sem explosões restantes!");
            }
        }
    }
}