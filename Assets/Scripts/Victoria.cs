using UnityEngine;

public class Victoria : MonoBehaviour
{
    public GameObject pantallaVicotria;

    public void SalirJuego()
    {
        Application.Quit(0); 
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Cursor.lockState = CursorLockMode.None;
            pantallaVicotria.SetActive(true);
            other.GetComponent<PlayerMove>().controller.enabled = false;
        }
    }
}
