using UnityEngine;
using Massena.Audio;
using Massena.Visuals;
using Massena.World;

namespace Massena.Characters
{
    public static class NpcFactory
    {
        public static GameObject CreateStreetPerformer(Transform parent, Vector3 position, Ps1MaterialFactory materials, ProceduralAudioFactory audio)
        {
            var npc = MakeHumanoid("Imitateur de rue Nice - caricature originale", parent, position, 1.78f, materials.Make("costume_noir_brillant", new Color(0.02f, 0.02f, 0.025f), 8, 0.28f), materials);
            AddHat(npc.transform, materials.Make("chapeau_noir", Color.black));
            AddSocks(npc.transform, materials.Make("chaussettes_blanches_pixel", Color.white));
            npc.AddComponent<Ps1Animator>().Configure(Ps1AnimationMode.Moonwalk, GetAnimatedParts(npc.transform));
            npc.AddComponent<NpcBillboardSpeech>().Configure("♪ danse de rue originale ♪", "moonwalk cassé", "CD-R NICE 2001");

            var speaker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            speaker.name = "enceinte low-poly - boucle originale";
            speaker.transform.SetParent(parent);
            speaker.transform.position = position + new Vector3(1.25f, 0.35f, -0.7f);
            speaker.transform.localScale = new Vector3(0.8f, 0.7f, 0.45f);
            speaker.GetComponent<Renderer>().sharedMaterial = materials.Make("plastique_enceinte", new Color(0.03f, 0.025f, 0.035f));
            audio.AttachLoop(speaker, audio.MakePerformerLoop(), 0.85f, 18f);
            AddBlinkLight(speaker.transform, Color.magenta, 3.5f);
            return npc;
        }

        public static GameObject CreateTiktokNpc(Transform parent, Vector3 position, Ps1MaterialFactory materials, ProceduralAudioFactory audio)
        {
            var npc = MakeHumanoid("PNJ live vertical generique", parent, position, 1.68f, materials.Make("survetement_flash_violet", new Color(0.45f, 0.08f, 0.8f), 8, 0.32f), materials);
            npc.AddComponent<Ps1Animator>().Configure(Ps1AnimationMode.RoboticLoop, GetAnimatedParts(npc.transform));
            npc.AddComponent<NpcBillboardSpeech>().Configure("Thank you very much", "Ice cream so good", "Gang gang", "Yes yes yes", "Mmm popcorn");
            audio.AttachLoop(npc, audio.MakeNpcVocalLoop("voix_live_verticale_compressee", 5), 0.7f, 12f);

            var tripod = new GameObject("telephone sur trepied");
            tripod.transform.SetParent(parent);
            tripod.transform.position = position + new Vector3(0f, 0f, 1.2f);
            MakeCube("telephone_vertical", tripod.transform, Vector3.up * 1.55f, new Vector3(0.35f, 0.65f, 0.05f), materials.MakeEmissive("ecran_live_bleu", Color.cyan, 1.4f));
            MakeCube("pied_trepied", tripod.transform, Vector3.up * 0.75f, new Vector3(0.08f, 1.5f, 0.08f), materials.Make("metal_trepied", Color.gray));
            return npc;
        }

        public static GameObject CreateMelancholicSinger(Transform parent, Vector3 position, Ps1MaterialFactory materials, ProceduralAudioFactory audio)
        {
            var npc = MakeHumanoid("Chanteuse melancolique generique", parent, position, 1.45f, materials.Make("robe_rouge_sombre", new Color(0.45f, 0.04f, 0.08f), 8, 0.3f), materials);
            npc.AddComponent<Ps1Animator>().Configure(Ps1AnimationMode.MelancholicWalk, GetAnimatedParts(npc.transform));
            npc.AddComponent<NpcBillboardSpeech>().Configure("Elodie aime sourire à la vie", "cassette saturée", "...");
            audio.AttachLoop(npc, audio.MakeNpcVocalLoop("chant_cassette_original_sourire_a_la_vie", 3), 0.58f, 14f);
            MakeCube("micro_filaire", npc.transform, new Vector3(0.33f, 1.28f, 0.45f), new Vector3(0.08f, 0.18f, 0.08f), materials.Make("micro_gris", Color.gray));
            return npc;
        }

        private static GameObject MakeHumanoid(string name, Transform parent, Vector3 position, float height, Material clothes, Ps1MaterialFactory materials)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.position = position;
            MakeCube("torse", root.transform, Vector3.up * height * 0.52f, new Vector3(0.65f, height * 0.45f, 0.34f), clothes);
            MakeCube("tete", root.transform, Vector3.up * height * 0.88f, new Vector3(0.38f, 0.34f, 0.34f), materials.Make("peau_ps1_" + name, new Color(0.78f, 0.56f, 0.42f), 8, 0.25f));
            MakeCube("bras_gauche", root.transform, new Vector3(-0.48f, height * 0.55f, 0f), new Vector3(0.18f, height * 0.42f, 0.18f), clothes);
            MakeCube("bras_droit", root.transform, new Vector3(0.48f, height * 0.55f, 0f), new Vector3(0.18f, height * 0.42f, 0.18f), clothes);
            MakeCube("jambe_gauche", root.transform, new Vector3(-0.18f, height * 0.2f, 0f), new Vector3(0.2f, height * 0.42f, 0.2f), clothes);
            MakeCube("jambe_droite", root.transform, new Vector3(0.18f, height * 0.2f, 0f), new Vector3(0.2f, height * 0.42f, 0.2f), clothes);
            return root;
        }

        private static Transform[] GetAnimatedParts(Transform root)
        {
            var parts = new Transform[Mathf.Max(0, root.childCount - 1)];
            for (var i = 1; i < root.childCount; i++) parts[i - 1] = root.GetChild(i);
            return parts;
        }

        private static void AddHat(Transform root, Material material) => MakeCube("chapeau noir", root, new Vector3(0f, 1.72f, 0f), new Vector3(0.62f, 0.12f, 0.62f), material);
        private static void AddSocks(Transform root, Material material)
        {
            MakeCube("chaussette_gauche", root, new Vector3(-0.18f, 0.18f, -0.02f), new Vector3(0.23f, 0.12f, 0.23f), material);
            MakeCube("chaussette_droite", root, new Vector3(0.18f, 0.18f, -0.02f), new Vector3(0.23f, 0.12f, 0.23f), material);
        }

        private static GameObject MakeCube(string name, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent);
            cube.transform.localPosition = localPosition;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            Object.Destroy(cube.GetComponent<BoxCollider>());
            return cube;
        }

        private static void AddBlinkLight(Transform parent, Color color, float speed)
        {
            var lightObject = new GameObject("lumiere clignotante");
            lightObject.transform.SetParent(parent);
            lightObject.transform.localPosition = Vector3.up;
            var light = lightObject.AddComponent<Light>();
            light.color = color;
            light.range = 7f;
            light.intensity = 2f;
            lightObject.AddComponent<FlickerLight>().speed = speed;
        }
    }
}
