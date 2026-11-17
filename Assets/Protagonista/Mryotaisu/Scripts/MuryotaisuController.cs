using UnityEngine;

namespace Muryotaisu
{
    public class MuryotaisuController : MonoBehaviour
    {
        private Animator animator;
        private CharacterController controller;
        private AudioSource audioSource;
        private Camera cam;
        private Vector3 moveDirection = Vector3.zero;

        [Header("Movimiento")]
        public float speed = 3;
        public float runSpeed = 6;
        public KeyCode runKey = KeyCode.LeftShift;
        public bool hasRunAnimation = true;
        public float rotationSpeed = 720f;
        public float distanciaParada = 0.3f;

        [Header("Salto")]
        public float jumpSpeed = 5;
        public float gravity = 12;

        [Header("Sonido")]
        public AudioClip sonidoSalto;
        public float volumenSalto = 1f;

        [Header("Seleccion")]
        public bool seleccionado = true;

        public bool isFirstPerson; // se deja por compatibilidad, ya no se usa

        float second;
        Vector3 destino;
        bool hayDestino;
        Vector2 inicioDrag;
        bool arrastrando;

        void Start()
        {
            animator = GetComponent<Animator>();
            controller = GetComponent<CharacterController>();
            audioSource = GetComponent<AudioSource>();
            cam = Camera.main;
        }

        void Update()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) return;

            animator.SetBool("smileFlag", Input.GetKey("q"));
            animator.SetBool("kocchiFlag", false);

            ManejarSeleccion();
            ManejarClicDerecho();

            // ---------- IR HACIA EL DESTINO ----------
            Vector3 horizontalMove = Vector3.zero;
            bool hasInput = false;

            if (hayDestino)
            {
                Vector3 hacia = destino - transform.position;
                hacia.y = 0f;

                if (hacia.magnitude <= distanciaParada)
                {
                    hayDestino = false;
                }
                else
                {
                    hasInput = true;
                    Vector3 dir = hacia.normalized;
                    Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, rotationSpeed * Time.deltaTime);

                    bool corriendo = Input.GetKey(runKey);
                    horizontalMove = dir * (corriendo ? runSpeed : speed);
                }
            }

            bool isRunning = hasInput && Input.GetKey(runKey);

            // ---------- SUELO / ANIMACIONES / SALTO ----------
            if (controller.isGrounded)
            {
                if (moveDirection.y < 0f) moveDirection.y = -1f;
                second += Time.deltaTime;

                if (Input.GetKeyDown("space"))
                {
                    animator.SetBool("jumpFlag", true);
                    animator.SetBool("walkFlag", false);
                    animator.SetBool("idleFlag", false);
                    moveDirection.y = jumpSpeed;

                    if (audioSource != null && sonidoSalto != null)
                        audioSource.PlayOneShot(sonidoSalto, volumenSalto);
                }
                else if (hasInput)
                {
                    animator.SetBool("jumpFlag", false);
                    animator.SetBool("walkFlag", true);
                    animator.SetBool("idleFlag", false);
                    second = 0;
                }
                else if (second >= 15)
                {
                    animator.SetBool("jumpFlag", false);
                    animator.SetBool("walkFlag", false);
                    animator.SetBool("idleFlag", false);
                    animator.SetTrigger("idleBFlag");
                    second = 0;
                }
                else
                {
                    animator.SetBool("jumpFlag", false);
                    animator.SetBool("walkFlag", false);
                    animator.SetBool("idleFlag", true);
                }
            }

            if (hasRunAnimation)
                animator.SetBool("runFlag", isRunning && controller.isGrounded);

            // ---------- GRAVEDAD + MOVER ----------
            moveDirection.y -= gravity * Time.deltaTime;
            Vector3 finalMove = horizontalMove;
            finalMove.y = moveDirection.y;
            controller.Move(finalMove * Time.deltaTime);
        }

        // Clic izquierdo: seleccionar (clic encima o recuadro)
        void ManejarSeleccion()
        {
            if (Input.GetMouseButtonDown(0))
            {
                inicioDrag = Input.mousePosition;
                arrastrando = true;
            }

            if (Input.GetMouseButtonUp(0) && arrastrando)
            {
                arrastrando = false;
                Vector2 fin = Input.mousePosition;

                if ((fin - inicioDrag).magnitude < 8f)
                {
                    Ray r = cam.ScreenPointToRay(fin);
                    seleccionado = Physics.Raycast(r, out RaycastHit h, 500f)
                        && (h.transform == transform || h.transform.IsChildOf(transform));
                }
                else
                {
                    Rect caja = new Rect(
                        Mathf.Min(inicioDrag.x, fin.x), Mathf.Min(inicioDrag.y, fin.y),
                        Mathf.Abs(inicioDrag.x - fin.x), Mathf.Abs(inicioDrag.y - fin.y));
                    Vector3 sp = cam.WorldToScreenPoint(transform.position + Vector3.up);
                    seleccionado = sp.z > 0 && caja.Contains(new Vector2(sp.x, sp.y));
                }
            }
        }

        // Clic derecho: caminar hasta ahi
        void ManejarClicDerecho()
        {
            if (!seleccionado || !Input.GetMouseButtonDown(1)) return;

            Ray r = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(r, out RaycastHit hit, 500f))
            {
                destino = hit.point;
                hayDestino = true;
            }
        }

        // Recuadro verde y marca de seleccion
        void OnGUI()
        {
            if (arrastrando && Event.current != null)
            {
                Vector2 a = inicioDrag;
                Vector2 b = Input.mousePosition;
                Rect r = new Rect(Mathf.Min(a.x, b.x), Screen.height - Mathf.Max(a.y, b.y),
                                  Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));
                DibujarBorde(r, new Color(0.2f, 1f, 0.2f, 1f), 2f);
            }

            if (seleccionado && cam != null)
            {
                Vector3 sp = cam.WorldToScreenPoint(transform.position);
                if (sp.z > 0)
                {
                    GUI.color = new Color(0.2f, 1f, 0.2f, 1f);
                    GUI.DrawTexture(new Rect(sp.x - 30, Screen.height - sp.y - 3, 60, 6), Texture2D.whiteTexture);
                    GUI.color = Color.white;
                }
            }
        }

        void DibujarBorde(Rect r, Color c, float g)
        {
            GUI.color = c;
            GUI.DrawTexture(new Rect(r.x, r.y, r.width, g), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(r.x, r.yMax - g, r.width, g), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(r.x, r.y, g, r.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(r.xMax - g, r.y, g, r.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
    }
}