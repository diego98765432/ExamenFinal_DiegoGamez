using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    private Transform padre;

    private float mox;
    private float moy;
    private float rotX = 0f;

    [SerializeField] private float mouseSenseX = 100f;
    [SerializeField] private float mouseSenseY = 100f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        padre = transform.parent;
    }

    private void Update()
    {
        mox = Input.GetAxis("Mouse X") * mouseSenseX * Time.deltaTime;
        padre.Rotate(0f, mox, 0f);

        moy = Input.GetAxis("Mouse Y") * mouseSenseY * Time.deltaTime;
        rotX -= moy;
        rotX = Mathf.Clamp(rotX, -90f, 90f);

        transform.localRotation = Quaternion.Euler(rotX, 0f, 0f);
    }
}
