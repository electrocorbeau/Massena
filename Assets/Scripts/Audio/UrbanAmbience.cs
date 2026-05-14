using UnityEngine;

namespace Massena.Audio
{
    public sealed class UrbanAmbience : MonoBehaviour
    {
        public void Play(ProceduralAudioFactory factory)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.clip = factory.MakeUrbanDrone("ambiance_urbaine_nuit_cassette", 12f);
            source.loop = true;
            source.volume = 0.38f;
            source.spatialBlend = 0f;
            source.Play();
        }
    }
}
