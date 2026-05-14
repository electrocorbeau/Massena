using UnityEngine;

namespace Massena.Audio
{
    public sealed class ProceduralAudioFactory : MonoBehaviour
    {
        private const int SampleRate = 22050;

        public AudioClip MakeUrbanDrone(string name, float seconds)
        {
            return MakeClip(name, seconds, (t, i) =>
            {
                var traffic = Mathf.PerlinNoise(t * 0.6f, 0.2f) * 0.18f;
                var hum = Mathf.Sin(2f * Mathf.PI * 48f * t) * 0.05f;
                var hiss = Random.Range(-0.035f, 0.035f);
                return Compress(hum + traffic + hiss);
            });
        }

        public AudioClip MakePerformerLoop()
        {
            return MakeClip("original_bassline_danse_rue_non_commerciale", 8f, (t, i) =>
            {
                var beat = Mathf.Repeat(t * 2f, 1f) < 0.12f ? 0.45f * Mathf.Sin(2f * Mathf.PI * 62f * t) : 0f;
                var bassStep = Mathf.FloorToInt(t * 4f) % 8;
                var notes = new[] { 82f, 98f, 82f, 110f, 82f, 123f, 110f, 98f };
                var bass = Mathf.Sin(2f * Mathf.PI * notes[bassStep] * t) * 0.16f;
                var hat = Mathf.Repeat(t * 8f, 1f) < 0.05f ? Random.Range(-0.18f, 0.18f) : 0f;
                return Compress((beat + bass + hat) * 0.8f);
            });
        }

        public AudioClip MakeNpcVocalLoop(string name, int phraseCount)
        {
            return MakeClip(name, 6f, (t, i) =>
            {
                var syllable = Mathf.FloorToInt(t * phraseCount * 2f) % 5;
                var freq = 260f + syllable * 70f + Mathf.Sign(Mathf.Sin(t * 9f)) * 22f;
                var gate = Mathf.Repeat(t * phraseCount, 1f) < 0.36f ? 1f : 0f;
                var voice = Mathf.Sin(2f * Mathf.PI * freq * t) * gate * 0.23f;
                return Compress(BitCrush(voice + Random.Range(-0.045f, 0.045f), 10));
            });
        }

        public AudioSource AttachLoop(GameObject host, AudioClip clip, float volume, float range)
        {
            var source = host.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.volume = volume;
            source.spatialBlend = 1f;
            source.minDistance = 2f;
            source.maxDistance = range;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.Play();
            return source;
        }

        private static AudioClip MakeClip(string name, float seconds, System.Func<float, int, float> sampler)
        {
            var samples = Mathf.CeilToInt(seconds * SampleRate);
            var data = new float[samples];
            for (var i = 0; i < samples; i++)
            {
                data[i] = sampler(i / (float)SampleRate, i);
            }

            var clip = AudioClip.Create(name, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static float BitCrush(float value, int steps)
        {
            return Mathf.Round(value * steps) / steps;
        }

        private static float Compress(float value)
        {
            return Mathf.Clamp(Mathf.Sign(value) * Mathf.Pow(Mathf.Abs(value), 0.72f), -0.82f, 0.82f);
        }
    }
}
