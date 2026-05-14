using UnityEngine;

namespace Massena.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 4.2f;
        [SerializeField] private float runSpeed = 7.4f;
        [SerializeField] private float jumpSpeed = 6.5f;
        [SerializeField] private float gravity = 18f;

        private CharacterController _controller;
        private Vector3 _velocity;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            var z = Input.GetKey(KeyCode.Z) ? 1f : Input.GetKey(KeyCode.S) ? -1f : Input.GetAxisRaw("Vertical");
            var x = Input.GetKey(KeyCode.D) ? 1f : Input.GetKey(KeyCode.Q) ? -1f : Input.GetAxisRaw("Horizontal");
            var input = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);

            var cameraForward = Camera.main != null ? Camera.main.transform.forward : transform.forward;
            cameraForward.y = 0f;
            cameraForward.Normalize();
            var cameraRight = Camera.main != null ? Camera.main.transform.right : transform.right;
            cameraRight.y = 0f;
            cameraRight.Normalize();

            var desired = cameraForward * input.z + cameraRight * input.x;
            var speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
            if (desired.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(desired), 540f * Time.deltaTime);
            }

            if (_controller.isGrounded)
            {
                _velocity.y = -1f;
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    _velocity.y = jumpSpeed;
                }
            }
            else
            {
                _velocity.y -= gravity * Time.deltaTime;
            }

            var move = desired * speed;
            move.y = _velocity.y;
            _controller.Move(move * Time.deltaTime);
        }
    }
}
