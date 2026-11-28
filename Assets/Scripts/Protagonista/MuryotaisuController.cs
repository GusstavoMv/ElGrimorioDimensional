using UnityEngine;

namespace Muryotaisu
{
    public class MuryotaisuController : MonoBehaviour
    {
        static readonly int SmileHash = Animator.StringToHash("smileFlag");
        static readonly int KocchiHash = Animator.StringToHash("kocchiFlag");
        static readonly int JumpHash = Animator.StringToHash("jumpFlag");
        static readonly int WalkHash = Animator.StringToHash("walkFlag");
        static readonly int IdleHash = Animator.StringToHash("idleFlag");
        static readonly int IdleBHash = Animator.StringToHash("idleBFlag");
        static readonly int RunHash = Animator.StringToHash("runFlag");

        private Animator animator;
        private CharacterController controller;
        private AudioSource audioSource;
        private Camera cam;
        private Transform miTransform;
        private Canvas canvasCaja;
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
        public RectTransform cajaSeleccion;
        public GameObject anilloSeleccion;

        public bool isFirstPerson;

        float second;
        Vector3 destino;
        bool hayDestino;
        Vector2 inicioDrag;
        bool arrastrando;
        float sqrParada;

        bool aJump, aWalk, aIdle, aRun, aSmile;

        void Start()
        {
            miTransform = transform;
            animator = GetComponent<Animator>();
            controller = GetComponent<CharacterController>();
            audioSource = GetComponent<AudioSource>();
            cam = Camera.main;
            sqrParada = distanciaParada * distanciaParada;

            if (cajaSeleccion != null)
                canvasCaja = cajaSeleccion.GetComponentInParent<Canvas>();

            if (animator != null)
                animator.SetBool(KocchiHash, false);
        }

        void Update()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) return;

            bool smile = Input.GetKey(KeyCode.Q);
            if (smile != aSmile)
            {
                aSmile = smile;
                if (animator != null) animator.SetBool(SmileHash, smile);
            }

            ManejarSeleccion();
            ManejarClicDerecho();
            ActualizarVisualSeleccion();

            Vector3 horizontalMove = Vector3.zero;
            bool hasInput = false;
            bool corriendo = Input.GetKey(runKey);

            if (hayDestino)
            {
                Vector3 hacia = destino - miTransform.position;
                hacia.y = 0f;

                if (hacia.sqrMagnitude <= sqrParada)
                {
                    hayDestino = false;
                }
                else
                {
                    hasInput = true;
                    Vector3 dir = hacia.normalized;
                    Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
                    miTransform.rotation = Quaternion.RotateTowards(miTransform.rotation, rot, rotationSpeed * Time.deltaTime);
                    horizontalMove = dir * (corriendo ? runSpeed : speed);
                }
            }

            bool isRunning = hasInput && corriendo;
            bool grounded = controller != null && controller.isGrounded;

            if (grounded)
            {
                if (moveDirection.y < 0f) moveDirection.y = -1f;
                second += Time.deltaTime;

                if (Input.GetKeyDown(KeyCode.Space))
                {
                    SetEstado(true, false, false);
                    moveDirection.y = jumpSpeed;

                    if (audioSource != null && sonidoSalto != null)
                        audioSource.PlayOneShot(sonidoSalto, volumenSalto);
                }
                else if (hasInput)
                {
                    SetEstado(false, true, false);
                    second = 0;
                }
                else if (second >= 15)
                {
                    SetEstado(false, false, false);
                    if (animator != null) animator.SetTrigger(IdleBHash);
                    second = 0;
                }
                else
                {
                    SetEstado(false, false, true);
                }
            }

            if (hasRunAnimation)
            {
                bool run = isRunning && grounded;
                if (run != aRun)
                {
                    aRun = run;
                    if (animator != null) animator.SetBool(RunHash, run);
                }
            }

            moveDirection.y -= gravity * Time.deltaTime;
            Vector3 finalMove = horizontalMove;
            finalMove.y = moveDirection.y;
            if (controller != null) controller.Move(finalMove * Time.deltaTime);
        }

        void SetEstado(bool jump, bool walk, bool idle)
        {
            if (animator == null) return;
            if (jump != aJump) { aJump = jump; animator.SetBool(JumpHash, jump); }
            if (walk != aWalk) { aWalk = walk; animator.SetBool(WalkHash, walk); }
            if (idle != aIdle) { aIdle = idle; animator.SetBool(IdleHash, idle); }
        }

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

                if ((fin - inicioDrag).sqrMagnitude < 64f)
                {
                    Ray r = cam.ScreenPointToRay(fin);
                    seleccionado = Physics.Raycast(r, out RaycastHit h, 500f, ~0, QueryTriggerInteraction.Ignore)
                        && (h.transform == miTransform || h.transform.IsChildOf(miTransform));
                }
                else
                {
                    Vector3 sp = cam.WorldToScreenPoint(miTransform.position + Vector3.up);
                    seleccionado = sp.z > 0
                        && sp.x >= Mathf.Min(inicioDrag.x, fin.x) && sp.x <= Mathf.Max(inicioDrag.x, fin.x)
                        && sp.y >= Mathf.Min(inicioDrag.y, fin.y) && sp.y <= Mathf.Max(inicioDrag.y, fin.y);
                }
            }
        }

        void ManejarClicDerecho()
        {
            if (!seleccionado || !Input.GetMouseButtonDown(1)) return;

            Ray r = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(r, out RaycastHit hit, 500f, ~0, QueryTriggerInteraction.Ignore))
            {
                destino = hit.point;
                hayDestino = true;
            }
        }

        void ActualizarVisualSeleccion()
        {
            if (anilloSeleccion != null && anilloSeleccion.activeSelf != seleccionado)
                anilloSeleccion.SetActive(seleccionado);

            if (cajaSeleccion == null) return;

            if (cajaSeleccion.gameObject.activeSelf != arrastrando)
                cajaSeleccion.gameObject.SetActive(arrastrando);

            if (arrastrando)
            {
                Vector2 a = inicioDrag;
                Vector2 b = Input.mousePosition;
                float escala = canvasCaja != null ? canvasCaja.scaleFactor : 1f;

                cajaSeleccion.position = (a + b) * 0.5f;
                cajaSeleccion.sizeDelta = new Vector2(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y)) / escala;
            }
        }
    }
}