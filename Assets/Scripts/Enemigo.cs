using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemigo : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private int daño = 10;
    [SerializeField] private float radio = 5f;
    [SerializeField] private LayerMask mask;
    [SerializeField] private Transform[] posiciones;


    private NavMeshAgent agent;
    private Transform player;
    private PlayerMove playerScript;

    private int puntoActual = 0;
    private bool cooldown = false;
    private bool playerEncontrado = false;
    private bool persiguiendoPlayer = false;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        player = GameObject.FindWithTag("Player").transform;
        playerScript = player.GetComponent<PlayerMove>();
    }

    private void Update()
    {
        DetectarPlayer();
        ComportamientoIA();
        AtacarPlayer();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radio);
    }

    private void DetectarPlayer()
    {
        playerEncontrado = Physics.CheckSphere(transform.position, radio, mask);

        if (playerEncontrado && !persiguiendoPlayer)
        {
            persiguiendoPlayer = true;
            AudioManager.Instance.Stop("Cancion");
            AudioManager.Instance.Play("Persiguiendo");
        }
        else if (!playerEncontrado && persiguiendoPlayer)
        {
            persiguiendoPlayer = false;
            AudioManager.Instance.Play("Cancion");
            AudioManager.Instance.Stop("Persiguiendo");
        }
    }


    private void ComportamientoIA()
    {
        if (!agent.isOnNavMesh) return;

        if (playerEncontrado)
        {
            agent.SetDestination(player.position);
            agent.stoppingDistance = 1f;
        }
        else if (posiciones.Length > 0 && posiciones[0] != null)
        {
            agent.SetDestination(posiciones[puntoActual].position);
            agent.stoppingDistance = 0f;

            if (Vector3.Distance(transform.position, posiciones[puntoActual].position) < 0.4f)
            {
                puntoActual = (puntoActual + 1) % posiciones.Length;
            }
        }
    }


    private void AtacarPlayer()
    {
        if (Vector3.Distance(transform.position, player.position) < 5f && !cooldown)
        {
            Debug.Log("Golpeo al player");
            StartCoroutine(Cooldown());
            DañarPlayer();
        }
    }


    private void DañarPlayer()
    {

        player.position = new Vector3(999, 999, 999);
        StartCoroutine(GameManager.Instance.Derrota());
    }


    private IEnumerator Cooldown()
    {
        cooldown = true;
        yield return new WaitForSeconds(1f);
        cooldown = false;
    }
}

