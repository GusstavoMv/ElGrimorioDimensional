using UnityEngine;

public class RTSCamera : MonoBehaviour
{
    public Transform jugador;
    public float velocidad = 20f;
    public bool movimientoPorBorde = true;
    public float borde = 15f;
    public float zoomVelocidad = 15f;
    public float alturaMin = 8f;
    public float alturaMax = 40f;
    public float inclinacion = 55f;

    void Start()
    {
        if (jugador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jugador = p.transform;
        }
        transform.rotation = Quaternion.Euler(inclinacion, 0f, 0f);
        Centrar(20f);
    }

    void Update()
    {
        Vector3 mov = Vector3.zero;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) mov.z += 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) mov.z -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) mov.x += 1;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) mov.x -= 1;

        if (movimientoPorBorde)
        {
            Vector3 m = Input.mousePosition;
            if (m.y >= Screen.height - borde) mov.z += 1;
            if (m.y <= borde) mov.z -= 1;
            if (m.x >= Screen.width - borde) mov.x += 1;
            if (m.x <= borde) mov.x -= 1;
        }

        Vector3 pos = transform.position;
        pos += mov.normalized * velocidad * Time.deltaTime;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        pos.y = Mathf.Clamp(pos.y - scroll * zoomVelocidad, alturaMin, alturaMax);

        transform.position = pos;

        if (Input.GetKeyDown(KeyCode.C)) Centrar(transform.position.y);
    }

    void Centrar(float altura)
    {
        if (jugador == null) return;
        float atras = altura / Mathf.Tan(inclinacion * Mathf.Deg2Rad);
        transform.position = jugador.position + new Vector3(0f, altura, -atras);
    }
}