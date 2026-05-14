using UnityEngine;

namespace Massena.World
{
    public sealed class FlickerLight : MonoBehaviour
    {
        public float speed = 4f;
        private Light _light;
        private float _baseIntensity;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _baseIntensity = _light != null ? _light.intensity : 1f;
        }

        private void Update()
        {
            if (_light == null)
            {
                return;
            }

            var glitch = Mathf.PerlinNoise(Time.time * speed, transform.position.x) > 0.62f ? 1f : 0.18f;
            _light.intensity = _baseIntensity * glitch * Random.Range(0.75f, 1.25f);
        }
    }
}
