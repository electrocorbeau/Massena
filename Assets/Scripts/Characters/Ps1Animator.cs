using UnityEngine;

namespace Massena.Characters
{
    public enum Ps1AnimationMode { Moonwalk, RoboticLoop, MelancholicWalk }

    public sealed class Ps1Animator : MonoBehaviour
    {
        [SerializeField] private Ps1AnimationMode mode;
        [SerializeField] private Transform[] bones;
        [SerializeField] private float stepRate = 7f;

        private Vector3 _origin;

        public void Configure(Ps1AnimationMode animationMode, Transform[] animatedBones)
        {
            mode = animationMode;
            bones = animatedBones;
            _origin = transform.position;
        }

        private void Update()
        {
            var frame = Mathf.Floor(Time.time * stepRate) / stepRate;
            var pulse = Mathf.Sign(Mathf.Sin(frame * Mathf.PI * 2f));
            switch (mode)
            {
                case Ps1AnimationMode.Moonwalk:
                    transform.position = _origin + new Vector3(Mathf.Sin(frame * 1.6f) * 0.45f, 0f, Mathf.Repeat(-frame * 0.7f, 1.5f) - 0.75f);
                    transform.rotation = Quaternion.Euler(0f, 165f + pulse * 7f, 0f);
                    AnimateLimbs(frame, 40f, 8f);
                    break;
                case Ps1AnimationMode.RoboticLoop:
                    transform.position = _origin + Vector3.up * (pulse > 0f ? 0.08f : 0f);
                    transform.rotation = Quaternion.Euler(0f, 210f + Mathf.Sign(Mathf.Sin(frame * 3f)) * 28f, pulse * 4f);
                    AnimateLimbs(frame, 70f, 0f);
                    break;
                case Ps1AnimationMode.MelancholicWalk:
                    transform.position = _origin + new Vector3(Mathf.Sin(frame * 0.5f) * 2.2f, 0f, Mathf.Cos(frame * 0.5f) * 1.1f);
                    transform.rotation = Quaternion.Euler(0f, 90f + Mathf.Sin(frame * 0.5f) * 45f, -5f);
                    AnimateLimbs(frame, 22f, -12f);
                    break;
            }
        }

        private void AnimateLimbs(float frame, float armSwing, float headTilt)
        {
            if (bones == null || bones.Length == 0)
            {
                return;
            }

            for (var i = 0; i < bones.Length; i++)
            {
                var sign = i % 2 == 0 ? 1f : -1f;
                bones[i].localRotation = Quaternion.Euler(Mathf.Sign(Mathf.Sin(frame * Mathf.PI * 2f + i)) * armSwing * sign, 0f, i == 0 ? headTilt : 0f);
            }
        }
    }
}
