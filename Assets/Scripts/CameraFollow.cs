using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform objetivo;

    public float distancia = 6f;
    public float altura = 2f;

    public float sensibilidadX = 3f;
    public float sensibilidadY = 2f;
    public float minY = -20f;
    public float maxY = 60f;

    public float suavizado = 10f;

    public LayerMask capasColision;
    public float distanciaMinima = 1.5f;

    private float rotX;
    private float rotY = 20f;

    public float RotX => rotX;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        rotX += Input.GetAxis("Mouse X") * sensibilidadX;
        rotY -= Input.GetAxis("Mouse Y") * sensibilidadY;
        rotY = Mathf.Clamp(rotY, minY, maxY);

        if (objetivo == null)
        {
            var jugadores = FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None);

            foreach (var j in jugadores)
            {
                if (j.Object != null && j.Object.HasInputAuthority)
                {
                    objetivo = j.transform;
                    break;
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void LateUpdate()
    {
        if (objetivo == null) return;

        Quaternion rotacion = Quaternion.Euler(rotY, rotX, 0);

        Vector3 targetPos = objetivo.position + Vector3.up * altura;
        Vector3 direccion = rotacion * new Vector3(0, 0, -distancia);

        Vector3 posicionDeseada = targetPos + direccion;

        if (Physics.Linecast(targetPos, posicionDeseada, out RaycastHit hit, capasColision))
        {
            posicionDeseada = hit.point + hit.normal * 0.2f;

            float distActual = Vector3.Distance(targetPos, posicionDeseada);
            if (distActual < distanciaMinima)
            {
                posicionDeseada = targetPos + direccion.normalized * distanciaMinima;
            }
        }

        transform.position = Vector3.Lerp(
            transform.position,
            posicionDeseada,
            suavizado * Time.deltaTime
        );

        transform.LookAt(targetPos);
    }

    public void SetSensibilidad(float x, float y)
    {
        sensibilidadX = x;
        sensibilidadY = y;
    }
}