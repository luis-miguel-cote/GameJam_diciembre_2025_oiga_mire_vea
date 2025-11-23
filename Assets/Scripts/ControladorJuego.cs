using UnityEngine;
using UnityEngine.UI;
public class ControladorJuego : MonoBehaviour
{
    [SerializeField] private float tiempoMaximo;
    [SerializeField] private Slider slider;
    private float tiempoActual;

    private bool tiempoActivo = false;

    private void Start()
    {
        ActivarTemportizador();
    }
    private void Update()
    {
        if (tiempoActivo)
        {
            CambiarContador();
        }
    }
    private void CambiarContador()
    {
        tiempoActual -= Time.deltaTime;

        if(tiempoActual >= 0)
        {
            slider.value = tiempoActual;
            slider.maxValue = tiempoMaximo;
        }
        if(tiempoActual <=0)
        {
            Debug.Log("Derrota");
            tiempoActivo = false;
            CambiarTemporizador(false);
        }
    }

private void CambiarTemporizador(bool estado)
    {
        tiempoActivo = estado;
    }

    public void ActivarTemportizador() 
    {
        tiempoActual = tiempoMaximo;
        CambiarTemporizador(true);
    }

    public void DesactivarTemporizador()
    {
        CambiarTemporizador(false);
    }

}
