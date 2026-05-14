using UnityEngine;
using Massena.Audio;
using Massena.Characters;
using Massena.Player;
using Massena.Visuals;
using Massena.World;

namespace Massena.Core
{
    /// <summary>
    /// Builds the whole playable prototype at runtime so the repository stays light and asset-free.
    /// Drop this component in any empty Unity scene, or let the runtime initializer create it automatically.
    /// </summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrapExists()
        {
            if (FindObjectOfType<GameBootstrap>() != null)
            {
                return;
            }

            var bootstrap = new GameObject("MASSENA_CD_R_2000_BOOTSTRAP");
            bootstrap.AddComponent<GameBootstrap>();
        }

        private void Awake()
        {
            Application.targetFrameRate = 30;
            QualitySettings.vSyncCount = 0;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.055f;
            RenderSettings.ambientLight = new Color(0.18f, 0.08f, 0.2f);

            var factory = gameObject.AddComponent<Ps1MaterialFactory>();
            var audioFactory = gameObject.AddComponent<ProceduralAudioFactory>();

            var player = PlayerBuilder.CreatePlayer(new Vector3(0f, 1.2f, -17f), factory);
            PlayerBuilder.CreateCameraRig(player.transform);

            var world = new GameObject("Place Massena - reproduction stylisee");
            world.AddComponent<MassenaWorldBuilder>().Build(factory, audioFactory);

            var npcRoot = new GameObject("Trois personnages uniquement");
            NpcFactory.CreateStreetPerformer(npcRoot.transform, new Vector3(-7f, 0f, 1f), factory, audioFactory);
            NpcFactory.CreateTiktokNpc(npcRoot.transform, new Vector3(8f, 0f, -2f), factory, audioFactory);
            NpcFactory.CreateMelancholicSinger(npcRoot.transform, new Vector3(0f, 0f, 8f), factory, audioFactory);

            gameObject.AddComponent<Ps1PostProcess>();
            gameObject.AddComponent<RetroHud>();
            gameObject.AddComponent<UrbanAmbience>().Play(audioFactory);
        }
    }
}
