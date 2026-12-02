using UnityEngine;

public class Camera : MonoBehaviour
{
    [SerializeField]
    float cameraSpeed = 1f;

    [SerializeField]
    float LimiteIzquierdo = 0f;

    [SerializeField]
    float LimiteDerecho = 20f;

    [SerializeField]
    float LimiteInferior = 0f;

    [SerializeField]
    float LimiteSuperior = 1f;

    [SerializeField]
    Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 posicionDeseada = new Vector3(
            Mathf.Clamp(player.position.x, LimiteIzquierdo, LimiteDerecho),
            Mathf.Clamp(player.position.y, LimiteInferior, LimiteSuperior),
            transform.position.z);

        transform.position = 
            Vector3.Lerp(
                transform.position, 
                posicionDeseada, 
                Mathf.Clamp01(cameraSpeed * Time.fixedDeltaTime)
            );
    }
}
