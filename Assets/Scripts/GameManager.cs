using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool activo = true;

    public float posX;
    public float posY;
    public float posZ;

    private Transform player;

    public int nivel;

    public string nombreGuardado;

    [SerializeField] private GameObject pantallaDerrota;
    [SerializeField] private GameObject pantallaVictoria;
    public int llaves;

    private PerfilJugador perfilJugador;

    public List<string> itemsDestruidos = new List<string>();

    public TextMeshProUGUI textoLlaves;


    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        pantallaDerrota.SetActive(false);
        pantallaVictoria.SetActive(false);
        AudioManager.Instance.Play("Cancion");
        Time.timeScale = 1;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F5)) 
        {
            GuardarDatos();
        }

        if (Input.GetKeyDown(KeyCode.F9))
        {
            CargarDatos();
            SistemaGuardado.CargarPartida();
        }
    }

    public void CargarDatos()
    {
        perfilJugador = SistemaGuardado.CargarPartida();

        if (perfilJugador != null)
        {
            posX = perfilJugador.posX;
            posY = perfilJugador.posY;
            posZ = perfilJugador.posZ;

            llaves = perfilJugador.llaves;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            player.GetComponent<CharacterController>().enabled = false;
            player.transform.position = new Vector3(posX, posY, posZ);
            player.GetComponent<CharacterController>().enabled = true;
            
            itemsDestruidos = perfilJugador.itemsDestruidos;
            EliminarObjetosEliminados();
            textoLlaves.text = "Llaves encontradas: " + llaves;
        }
    }


    private void EliminarObjetosEliminados()
    {
        for (int i = 0; i < itemsDestruidos.Count; i++)
        {
            GameObject objeto = GameObject.Find(itemsDestruidos[i]);
            Destroy(objeto);
        }
    }
    public IEnumerator Derrota()
    {
        AudioManager.Instance.Stop("Cancion");
        AudioManager.Instance.Play("Derrota");
        pantallaDerrota.SetActive(true);

        yield return new WaitForSecondsRealtime(5);

        SceneManager.LoadScene(0);
        Destroy(gameObject);
        Destroy(AudioManager.Instance.gameObject);
    }

    public IEnumerator Victoria()
    {
        Time.timeScale = 0;
        AudioManager.Instance.Stop("Cancion");
        AudioManager.Instance.Play("Victoria");
        pantallaVictoria.SetActive(true);

        yield return new WaitForSecondsRealtime(3);

        Application.Quit();
    }

    public void GuardarDatos()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        posX = player.position.x;
        posY = player.position.y;
        posZ = player.position.z;
        nivel = SceneManager.GetActiveScene().buildIndex;
        SistemaGuardado.GuardarPartida();
    }

    public void Iniciar()
    {
        StartCoroutine(Mover());
    }

    private IEnumerator Mover()
    {
        yield return new WaitForSeconds(1);
        player = GameObject.FindGameObjectWithTag("Player").transform;
        CharacterController ctrl = player.GetComponent<CharacterController>();
        ctrl.enabled = false;
        player.transform.position = new Vector3(posX, posY,posZ);
        ctrl.enabled = true;
    }
}
