using UnityEngine;

public class ZonaMuerte : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GameManager.Instance.CargarDatos();
            AudioManager.Instance.Play("Golpe");
        }
    }
}
