using UnityEngine;

namespace Massena.Player
{
    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 2.1f, -5.2f);
        [SerializeField] private float sensitivity = 2.1f;
        [SerializeField] private float smooth = 12f;

        private float _yaw;
        private float _pitch = 12f;

        public void Follow(Transform newTarget)
        {
            target = newTarget;
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = Cursor.lockState != CursorLockMode.Locked;
            }

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                _yaw += Input.GetAxis("Mouse X") * sensitivity;
                _pitch = Mathf.Clamp(_pitch - Input.GetAxis("Mouse Y") * sensitivity, -12f, 38f);
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            var rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            var desired = target.position + rotation * offset;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-smooth * Time.deltaTime));
            transform.LookAt(target.position + Vector3.up * 1.35f);
        }
    }
}
