using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void NuevaPartida()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void ContinuarPartida()
    {
        Debug.LogError("No puedes continuar todavia");
    }

    public void SalirDelJuego()
    {
        Application.Quit();
    }
}
