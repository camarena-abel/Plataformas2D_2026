using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [SerializeField]
    TMP_Text contadorMonedas;

    [SerializeField]
    Slider sliderVida;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void ActualizarContadorDeMonedas(int monedas)
    {
        contadorMonedas.text = $"Monedas: {monedas}";
    }

    public void ActualizarSliderVida(int cantidad)
    {
        sliderVida.value = cantidad;
    }
}
