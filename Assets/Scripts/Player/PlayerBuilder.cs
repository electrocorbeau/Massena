using UnityEngine;
using Massena.Visuals;

namespace Massena.Player
{
    public static class PlayerBuilder
    {
        public static GameObject CreatePlayer(Vector3 position, Ps1MaterialFactory materials)
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Joueur troisième personne";
            player.transform.position = position;
            player.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            player.GetComponent<Renderer>().sharedMaterial = materials.Make("manteau_joueur_bleu_nuit", new Color(0.07f, 0.08f, 0.16f));
            Object.Destroy(player.GetComponent<CapsuleCollider>());
            var controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.42f;
            player.AddComponent<PlayerController>();
            return player;
        }

        public static GameObject CreateCameraRig(Transform player)
        {
            var camera = new GameObject("Camera PS1 instable");
            var cam = camera.AddComponent<Camera>();
            cam.nearClipPlane = 0.12f;
            cam.farClipPlane = 42f;
            cam.fieldOfView = 57f;
            camera.tag = "MainCamera";
            camera.AddComponent<AudioListener>();
            camera.AddComponent<ThirdPersonCamera>().Follow(player);
            return camera;
        }
    }
}
