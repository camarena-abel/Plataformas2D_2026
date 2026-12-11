using Unity.VisualScripting;
using UnityEngine;

public class Magic : MonoBehaviour
{
    [SerializeField]
    float speed = 3f;

    Rigidbody2D rb;
    Vector2 direccion = Vector2.right;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 5f);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + direccion * speed * Time.fixedDeltaTime);
    }

    public void SetDirection(Vector2 dir)
    {
        direccion = dir;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            Destroy(gameObject);
        }
    }


}
