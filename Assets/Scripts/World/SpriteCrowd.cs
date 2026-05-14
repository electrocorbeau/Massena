using UnityEngine;

namespace Massena.World
{
    public sealed class SpriteCrowd : MonoBehaviour
    {
        private void Update()
        {
            if (Camera.main == null)
            {
                return;
            }

            transform.LookAt(Camera.main.transform.position, Vector3.up);
            transform.Rotate(0f, 180f, 0f);
            transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 2f + transform.position.x) * 0.04f);
        }
    }
}
