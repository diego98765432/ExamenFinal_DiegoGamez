using UnityEngine;
using UnityEngine.InputSystem;

public class PantallaInicio : MonoBehaviour
{
    public GameObject pantallaInicio;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
    }
    public void Comenzar()
    {
        pantallaInicio.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }
}
