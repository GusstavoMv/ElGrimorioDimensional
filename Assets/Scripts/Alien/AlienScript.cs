using UnityEngine;

public class AlienScript : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public Animator animator;

    [Header("Velocidades")]
    public float velocidadPatrulla = 1.5f;
    public float velocidadPersecucion = 3.5f;
    public float velocidadGiro = 5f;

    [Header("Deteccion y ataque")]
    public float radioDeteccion = 10f;
    public float distanciaAtaque = 2f;
    public float tiempoEntreAtaques = 1.5f;

    [Header("Patrulla")]
    public float radioPatrulla = 15f;
    public float tiempoEspera = 2f;

    [Header("Optimizacion")]
    public float distanciaActivacion = 60f;   // mas lejos que esto, el alien "duerme"
    public float intervaloRevision = 0.25f;   // cada cuanto revisa la distancia (seg)

    [Header("Vida")]
    public int vida = 3;

    static readonly int AttackHash = Animator.StringToHash("Attack");
    static readonly int DieHash = Animator.StringToHash("Die");

    Transform miTransform;
    GameManager gm;
    Vector3 puntoInicial, destino;
    float esperaActual, proximoAtaque, proximaRevision;
    float sqrDeteccion, sqrAtaque, sqrActivacion;
    bool muerto, dormido;

    void Start()
    {
        miTransform = transform;
        gm = GameManager.Instance;
        puntoInicial = miTransform.position;

        sqrDeteccion = radioDeteccion * radioDeteccion;
        sqrAtaque = distanciaAtaque * distanciaAtaque;
        sqrActivacion = distanciaActivacion * distanciaActivacion;

        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (jugador == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) jugador = p.transform;
        }

        // Reparte las revisiones para que no coincidan todos en el mismo frame
        proximaRevision = Time.time + Random.value * intervaloRevision;
        ElegirDestino();
    }

    void Update()
    {
        if (muerto || jugador == null) return;

        Vector3 d = jugador.position - miTransform.position;
        d.y = 0;
        float sqr = d.sqrMagnitude;

        // Revisa cada cierto tiempo si esta demasiado lejos
        if (Time.time >= proximaRevision)
        {
            proximaRevision = Time.time + intervaloRevision;
            bool lejos = sqr > sqrActivacion;
            if (lejos != dormido)
            {
                dormido = lejos;
                animator.enabled = !dormido;   // apaga la animacion lejos
            }
        }

        if (dormido) return;

        if (sqr <= sqrAtaque) Atacar(d);
        else if (sqr <= sqrDeteccion) Mover(jugador.position, velocidadPersecucion);
        else Patrullar();
    }

    void Patrullar()
    {
        Vector3 d = destino - miTransform.position;
        d.y = 0;
        if (d.sqrMagnitude < 1f)
        {
            esperaActual += Time.deltaTime;
            if (esperaActual >= tiempoEspera) { ElegirDestino(); esperaActual = 0; }
        }
        else Mover(destino, velocidadPatrulla);
    }

    void ElegirDestino()
    {
        Vector2 r = Random.insideUnitCircle * radioPatrulla;
        destino = new Vector3(puntoInicial.x + r.x, miTransform.position.y, puntoInicial.z + r.y);
    }

    void Mover(Vector3 objetivo, float velocidad)
    {
        Vector3 dir = objetivo - miTransform.position;
        dir.y = 0;
        if (dir.sqrMagnitude < 0.01f) return;
        miTransform.rotation = Quaternion.Slerp(miTransform.rotation, Quaternion.LookRotation(dir), velocidadGiro * Time.deltaTime);
        miTransform.position += miTransform.forward * velocidad * Time.deltaTime;
    }

    void Atacar(Vector3 dir)
    {
        if (dir.sqrMagnitude > 0.01f)
            miTransform.rotation = Quaternion.Slerp(miTransform.rotation, Quaternion.LookRotation(dir), velocidadGiro * Time.deltaTime);

        if (Time.time >= proximoAtaque)
        {
            proximoAtaque = Time.time + tiempoEntreAtaques;
            animator.SetTrigger(AttackHash);
            gm.PerderVida();
        }
    }

    public void RecibirDano(int cantidad)
    {
        if (muerto) return;
        vida -= cantidad;
        if (vida <= 0) Morir();
    }

    void Morir()
    {
        muerto = true;
        animator.enabled = true;
        animator.SetTrigger(DieHash);
        Destroy(gameObject, 5f);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaAtaque);
    }
#endif
}