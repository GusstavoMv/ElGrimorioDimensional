using UnityEngine;

public class ZonaNave : MonoBehaviour
{
    public float radio = 4f;

    Transform jugador;
    float sqrRadio;

    void Start()
    {
        sqrRadio = radio * radio;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) jugador = p.transform;
    }

    void Update()
    {
        if (jugador == null) return;

        Vector3 d = jugador.position - transform.position;
        d.y = 0;

        if (d.sqrMagnitude <= sqrRadio && GameManager.Instance.TodasRecogidas)
            GameManager.Instance.Ganar();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radio);
    }
}