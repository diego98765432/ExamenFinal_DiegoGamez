using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    [SerializeField] private GameObject pantallaDerrota;
    [SerializeField] private GameObject pantallaVictoria;
    [SerializeField] private GameObject player;
     public int llaves;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        pantallaDerrota.SetActive(false);
        pantallaVictoria.SetActive(false);
        AudioManager.Instance.Play("Cancion");
        Time.timeScale = 1;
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
}