using UnityEngine;

public class PuertaWin : MonoBehaviour
{
    [SerializeField] private bool inside;
    [SerializeField] private float radio;
    [SerializeField] private LayerMask mask;

    private void Update()
    {
        inside = Physics.CheckSphere(transform.position, radio, mask);

        if (Input.GetKeyDown(KeyCode.E) && inside)
        {
            StartCoroutine(GameManager.Instance.Victoria());
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radio);
    }
}
