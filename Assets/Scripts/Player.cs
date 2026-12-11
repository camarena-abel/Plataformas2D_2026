using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    int vida = 100;

    [SerializeField]
    float jumpForce = 10f;
    [SerializeField]
    float moveForce = 10f;
    [SerializeField]
    float hitForce = 10f;

    [SerializeField]
    Transform groundTest;

    [SerializeField]
    LayerMask groundMask;

    [SerializeField]
    float groundTestRadius;

    [SerializeField]
    LayerMask bulletMask; // contra que layers tropieza el disparo

    [SerializeField]
    Transform magicBall;

    PlayerUI playerUI;
    Rigidbody2D rb;
    Vector2 moveAxis;
    bool doJump;
    InputAction move;
    InputAction jump;    
    InputAction fire1;
    InputAction fire2;
    InputAction fire3;
    int coins = 0;

    Vector2 hitDirection;
    bool hitDetected;

    bool derecha = true;
    SpriteRenderer sprite;
    Transform meleeLeft;
    Transform meleeRight;

    [SerializeField]
    float meleeMaxTime = 1.0f;

    float meleeTime;
    // Esto se ejecuta al crear el objeto
    void Start()
    {
        playerUI = GetComponent<PlayerUI>();
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        move = InputSystem.actions.FindAction("Move");
        jump = InputSystem.actions.FindAction("Jump");
        fire1 = InputSystem.actions.FindAction("Fire1");
        fire2 = InputSystem.actions.FindAction("Fire2");
        fire3 = InputSystem.actions.FindAction("Fire3");
        meleeLeft = transform.Find("MeleeLeft");
        meleeRight = transform.Find("MeleeRight");
    }

    // Esto se ejecuta cada fotograma, lo ideal aqui es recoger el input del usuario
    void Update()
    {
        // input de la direccion
        moveAxis = move.ReadValue<Vector2>();
        if (moveAxis.x > 0f)
        {
            // derecha!
            derecha = true;
            sprite.flipX = false;
            if (meleeLeft.gameObject.activeSelf)
            {
                meleeRight.gameObject.SetActive(true);
                meleeLeft.gameObject.SetActive(false);
            }
        }
        else if (moveAxis.x < 0f)
        {
            // izquierda!
            derecha = false;
            sprite.flipX = true;
            if (meleeRight.gameObject.activeSelf)
            {
                meleeRight.gameObject.SetActive(false);
                meleeLeft.gameObject.SetActive(true);
            }
        }

        // input del salto
        if (jump.WasPressedThisFrame())
        {
            if (Physics2D.OverlapCircle(groundTest.position, groundTestRadius, groundMask))
            {
                doJump = true;
            }            
        }

        // input de ataque #1 (a melee)
        if (fire1.WasPressedThisFrame())
        {
            if (derecha)
            {
                meleeRight.gameObject.SetActive(true);
                meleeTime = meleeMaxTime;
            }
            else
            {
                meleeLeft.gameObject.SetActive(true);
                meleeTime = meleeMaxTime;
            }
        }
        else
        {
            meleeTime = Mathf.Max(meleeTime - Time.deltaTime, 0.0f);
            if (meleeTime == 0f)
            {
                meleeRight.gameObject.SetActive(false);
                meleeLeft.gameObject.SetActive(false);
            }
        }

        // input de ataque #2
        if (fire2.WasPressedThisFrame())
        {
            Transform t;
            if (derecha)
            {
                t = Instantiate(magicBall, meleeRight.position, Quaternion.identity);
            }
            else
            {
                t = Instantiate(magicBall, meleeLeft.position, Quaternion.identity);
            }
            Magic m = t.gameObject.GetComponent<Magic>();

            // indicamos la direccion al disparo
            Vector2 dir = derecha ? Vector2.right : Vector2.left;
            m.SetDirection(dir);            
        }

        // input de ataque #3
        if (fire3.WasPressedThisFrame())
        {
            RaycastHit2D hit;
            if (derecha)
            {
                hit = Physics2D.Raycast(transform.position, Vector2.right, Mathf.Infinity, bulletMask);
            }
            else
            {
                hit = Physics2D.Raycast(transform.position, Vector2.left, Mathf.Infinity, bulletMask);
            }
            if (hit.transform)
            {
                // hemos impactado contra un enemigo?
                if (hit.transform.gameObject.tag == "Enemy")
                {
                    EnemyX enemigo = hit.transform.gameObject.GetComponent<EnemyX>();
                    enemigo.ReceiveDamage(10);
                }
                
            }

                
        }
    }

    // Esto se ejecuta en cada fotograma de fisica
    private void FixedUpdate()
    {
        rb.AddForceX(moveAxis.x * moveForce);
        //rb.linearVelocityX = moveAxis.x * moveForce;

        if (doJump)
        {
            rb.AddForceY(jumpForce, ForceMode2D.Impulse);
            doJump = false;
        }

        if (hitDetected)
        {
            rb.AddForce(hitForce * hitDirection, ForceMode2D.Impulse);
            hitDetected = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(groundTest.position, groundTestRadius);
    }

    private void ReceiveDamage(int cantidad)
    {
        // decrementamos la cantidad de vida
        vida -= cantidad;
        if (vida <= 0)
        {
            vida = 0;
            gameObject.SetActive(false);
            print("Game Over");
        }

        // actualizamos el UI
        playerUI.ActualizarSliderVida(vida);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            // obtenemso el componente del enemigo
            EnemyX enemigo = collision.gameObject.GetComponent<EnemyX>();

            // calculamos la direccion en la que saldra volando
            // el player a partir de las normales de todos
            // los puntos de contacto
            Vector2 n = new Vector2(0.0f, 0.0f);
            foreach (ContactPoint2D c in collision.contacts)
            {
                n += c.normal;
            }
            n.Normalize();

            // marcamos como que se ha detectado una colision
            // y nos guardamos la direccion en la que tiene que 
            // salir el player volando por los aires
            hitDetected = true;
            hitDirection = n;

            // le hemos dado en la cabeza?
            if (n.y >= 0.5f)
            {
                // le hemos dado en la cabeza
                enemigo.ReceiveDamage(10);
            }
            else
            {
                // obtenemos el componente EnemyX del enemigo                
                int cantDanyo = enemigo.GetDamage();
                ReceiveDamage(cantDanyo);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Door")
        {
            Puerta puerta = collision.gameObject.GetComponent<Puerta>();
            puerta.Close();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Door")
        {            
            Puerta puerta = collision.gameObject.GetComponent<Puerta>();
            puerta.Open();
        }

        if (collision.gameObject.tag == "Coin")
        {
            // obtenemos el objeto moneda y los destruimos
            GameObject moneda = collision.gameObject.transform.parent.gameObject;
            Destroy(moneda);
            // aumentamos el contador de monedas
            coins++;
            playerUI.ActualizarContadorDeMonedas(coins);
        }
    }

    //if (jump.WasPressedThisFrame())
    //    print("Salto pulsado");

    //if (jump.WasReleasedThisFrame())
    //    print("Salto soltado");

    //if (jump.IsPressed())
    //    print("Se esta pulsando el botón de salto");
}
