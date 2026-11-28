using UnityEngine;
using Unity.Cinemachine;

namespace Muryotaisu
{
    public class FirstPersonToggle : MonoBehaviour
    {
        [Header("Referencias")]
        public MuryotaisuController controller;
        public CinemachineCamera fpCamera;

        [Header("Ajustes")]
        public KeyCode toggleKey = KeyCode.V;
        public float sensitivity = 2f;
        public float minPitch = -80f;
        public float maxPitch = 80f;
        public bool hideBodyInFirstPerson = true;

        private bool isFirstPerson;
        private float pitch;
        private Renderer[] renderers;

        void Start()
        {
            if (controller == null) controller = GetComponent<MuryotaisuController>();
            renderers = GetComponentsInChildren<Renderer>();
            SetFirstPerson(false);
        }

        void Update()
        {
            if (Input.GetKeyDown(toggleKey))
                SetFirstPerson(!isFirstPerson);

            if (!isFirstPerson || fpCamera == null) return;

            float mouseX = Input.GetAxis("Mouse X") * sensitivity;
            transform.Rotate(0f, mouseX, 0f);

            float mouseY = Input.GetAxis("Mouse Y") * sensitivity;
            pitch = Mathf.Clamp(pitch - mouseY, minPitch, maxPitch);
            fpCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        void SetFirstPerson(bool value)
        {
            isFirstPerson = value;
            if (controller != null) controller.isFirstPerson = value;
            if (fpCamera != null) fpCamera.gameObject.SetActive(value);
            pitch = 0f;

            if (hideBodyInFirstPerson && renderers != null)
            {
                var mode = value ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly
                                 : UnityEngine.Rendering.ShadowCastingMode.On;
                foreach (var r in renderers)
                {
                    if (r != null) r.shadowCastingMode = mode;
                }
            }
        }
    }
}