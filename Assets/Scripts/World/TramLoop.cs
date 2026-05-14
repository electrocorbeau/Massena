using UnityEngine;

namespace Massena.World
{
    public sealed class TramLoop : MonoBehaviour
    {
        [SerializeField] private float speed = 4f;
        [SerializeField] private float limit = 34f;

        private void Update()
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
            if (transform.position.x > limit)
            {
                transform.position = new Vector3(-limit, transform.position.y, transform.position.z);
            }
        }
    }
}
