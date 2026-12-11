using UnityEngine;

public class EnemyX : MonoBehaviour
{
    Animator animator;

    int vida = 30;
    int danyo = 10;

    protected void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void ReceiveDamage(int cantidad)
    {
        // animacion de impacto
        animator.SetTrigger("Hit");

        // quitar vida y destruir
        vida -= cantidad;
        if (vida <= 0)
        {
            Destroy(gameObject, 0.25f);
        }
    }

    public int GetDamage()
    {
        return danyo;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "PlayerMelee")
        {
            ReceiveDamage(10);
        }

        if (collision.gameObject.tag == "PlayerMagic")
        {
            ReceiveDamage(10);
            Destroy(collision.gameObject.transform.parent.gameObject);
        }
    }
}
