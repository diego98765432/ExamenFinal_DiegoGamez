using UnityEngine;

public class Llave : MonoBehaviour
{
    [SerializeField] private bool inside;
    [SerializeField] private float radio;
    [SerializeField] private LayerMask mask;
    [SerializeField] private GameObject puerta;

    private void Update()
    {
        inside = Physics.CheckSphere(transform.position, radio, mask);

        if (Input.GetKeyDown(KeyCode.E) && inside)
        {
            AudioManager.Instance.Play("Llave");
            GameManager.Instance.llaves++;
            Destroy(puerta);
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radio);
    }
}
