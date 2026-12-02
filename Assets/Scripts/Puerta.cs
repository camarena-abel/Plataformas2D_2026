using System;
using UnityEngine;
using UnityEngine.U2D;

public class Puerta : MonoBehaviour
{
    enum DoorStatus { Idle, Opening, Closing };

    DoorStatus estado = DoorStatus.Idle;

    float posicion = 0f; // 0 = cerrada, 1 = abierta

    Vector2 posicionInicialPuerta;
    Vector2 posicionFinalPuerta;

    Transform sprite;
    Rigidbody2D rb;

    [SerializeField]
    float speed = 1f;

    public void Open()
    {
        estado = DoorStatus.Opening;
    }

    public void Close()
    {
        estado = DoorStatus.Closing;
    }
    
    void Start()
    {
        sprite = transform.Find("Sprite");
        rb = sprite.GetComponent<Rigidbody2D>();
        posicionInicialPuerta = rb.position;
        posicionFinalPuerta = new Vector2(posicionInicialPuerta.x, posicionInicialPuerta.y + 3.0f);
    }
    
    void FixedUpdate()
    {
        switch (estado)
        {
            case DoorStatus.Idle:
                return;
            case DoorStatus.Opening:
                posicion = Mathf.Clamp01(posicion + Time.fixedDeltaTime * speed);
                if (posicion > 0.9999f)
                {
                    posicion = 1f;
                    estado = DoorStatus.Idle;
                }
                break;
            case DoorStatus.Closing:
                posicion = Mathf.Clamp01(posicion - Time.fixedDeltaTime * speed);
                if (posicion < 0.0001f)
                {
                    posicion = 0f;
                    estado = DoorStatus.Idle;
                }
                break;
        }

        // se esta moviendo la puerta
        print(rb);
        print(posicionInicialPuerta);
        print(posicionFinalPuerta);
        rb.MovePosition(
            Vector2.Lerp(posicionInicialPuerta, posicionFinalPuerta, posicion)
        );
    }
}
