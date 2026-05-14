using UnityEngine;
using Massena.Audio;
using Massena.Visuals;

namespace Massena.World
{
    public sealed class MassenaWorldBuilder : MonoBehaviour
    {
        public void Build(Ps1MaterialFactory materials, ProceduralAudioFactory audio)
        {
            CreateGround(materials);
            CreateArcades(materials);
            CreateCheckerTiles(materials);
            CreateLampRows(materials);
            CreateTram(materials);
            CreateDistantCrowd(materials);
            CreateSkyAndLights(materials);
        }

        private void CreateGround(Ps1MaterialFactory materials)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "dallage noir et blanc Place Massena";
            ground.transform.SetParent(transform);
            ground.transform.position = new Vector3(0f, -0.08f, 0f);
            ground.transform.localScale = new Vector3(42f, 0.12f, 34f);
            ground.GetComponent<Renderer>().sharedMaterial = materials.Make("dallage_ps1", new Color(0.62f, 0.56f, 0.5f), 16, 0.4f);
        }

        private void CreateCheckerTiles(Ps1MaterialFactory materials)
        {
            var dark = materials.Make("carre_noir_compresse", new Color(0.05f, 0.045f, 0.055f), 8, 0.35f);
            var light = materials.Make("carre_blanc_sale", new Color(0.7f, 0.66f, 0.58f), 8, 0.35f);
            for (var x = -8; x <= 8; x++)
            {
                for (var z = -6; z <= 6; z++)
                {
                    var tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    tile.name = "damier reconnaissable Massena";
                    tile.transform.SetParent(transform);
                    tile.transform.position = new Vector3(x * 2f, 0.01f, z * 2f);
                    tile.transform.localScale = new Vector3(1.88f, 0.04f, 1.88f);
                    tile.GetComponent<Renderer>().sharedMaterial = (x + z) % 2 == 0 ? dark : light;
                }
            }
        }

        private void CreateArcades(Ps1MaterialFactory materials)
        {
            var red = materials.Make("facades_rouge_ocre", new Color(0.62f, 0.18f, 0.08f), 16, 0.32f);
            for (var side = -1; side <= 1; side += 2)
            {
                for (var i = -5; i <= 5; i++)
                {
                    MakeCube("arcade rouge stylisee", new Vector3(i * 3.8f, 2f, side * 15f), new Vector3(2.6f, 4f, 0.7f), red);
                    MakeCube("trou arcade sombre", new Vector3(i * 3.8f, 1.05f, side * 14.55f), new Vector3(1.3f, 1.8f, 0.16f), materials.Make("vide_arcade", Color.black, 4, 0.1f));
                }
            }
        }

        private void CreateLampRows(Ps1MaterialFactory materials)
        {
            for (var i = -4; i <= 4; i++)
            {
                CreateLamp(new Vector3(i * 4f, 0f, -9.5f), Color.Lerp(Color.red, Color.yellow, 0.55f), materials);
                CreateLamp(new Vector3(i * 4f, 0f, 9.5f), new Color(0.55f, 0.12f, 1f), materials);
            }
        }

        private void CreateLamp(Vector3 position, Color color, Ps1MaterialFactory materials)
        {
            MakeCube("lampadaire fin", position + Vector3.up * 1.7f, new Vector3(0.12f, 3.4f, 0.12f), materials.Make("metal_lampadaire", Color.black));
            var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.name = "neon scintillant";
            bulb.transform.SetParent(transform);
            bulb.transform.position = position + Vector3.up * 3.45f;
            bulb.transform.localScale = Vector3.one * 0.35f;
            bulb.GetComponent<Renderer>().sharedMaterial = materials.MakeEmissive("ampoule_" + position.x, color, 1.8f);
            var light = bulb.AddComponent<Light>();
            light.color = color;
            light.range = 8f;
            light.intensity = 2.4f;
            bulb.AddComponent<FlickerLight>().speed = 6f;
        }

        private void CreateTram(Ps1MaterialFactory materials)
        {
            var tram = new GameObject("tram low-poly lointain en boucle");
            tram.transform.SetParent(transform);
            tram.transform.position = new Vector3(-30f, 0.85f, 13f);
            MakeChildCube(tram.transform, "rame blanche", Vector3.zero, new Vector3(4.5f, 1.4f, 1f), materials.Make("tram_blanc_sale", new Color(0.78f, 0.76f, 0.68f)));
            MakeChildCube(tram.transform, "fenetres violettes", new Vector3(0f, 0.18f, -0.52f), new Vector3(3.8f, 0.45f, 0.08f), materials.MakeEmissive("fenetres_tram", new Color(0.35f, 0.16f, 0.8f), 1.2f));
            tram.AddComponent<TramLoop>();
        }

        private void CreateDistantCrowd(Ps1MaterialFactory materials)
        {
            var mat = materials.Make("sprites_foule_flous", new Color(0.06f, 0.04f, 0.08f), 4, 0.6f);
            for (var i = 0; i < 26; i++)
            {
                var sprite = GameObject.CreatePrimitive(PrimitiveType.Quad);
                sprite.name = "silhouette 2D floue lointaine";
                sprite.transform.SetParent(transform);
                sprite.transform.position = new Vector3(Random.Range(-20f, 20f), 0.8f, Random.value > 0.5f ? Random.Range(12f, 16f) : Random.Range(-16f, -12f));
                sprite.transform.localScale = new Vector3(Random.Range(0.35f, 0.7f), Random.Range(1.2f, 1.9f), 1f);
                sprite.GetComponent<Renderer>().sharedMaterial = mat;
                sprite.AddComponent<SpriteCrowd>();
            }
        }

        private void CreateSkyAndLights(Ps1MaterialFactory materials)
        {
            if (Camera.main != null)
            {
                Camera.main.backgroundColor = new Color(0.025f, 0.015f, 0.055f);
            }
            var moon = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            moon.name = "ciel granuleux nocturne violet";
            moon.transform.SetParent(transform);
            moon.transform.position = new Vector3(-12f, 17f, 24f);
            moon.transform.localScale = Vector3.one * 3f;
            moon.GetComponent<Renderer>().sharedMaterial = materials.MakeEmissive("lune_ps1_grain", new Color(0.55f, 0.45f, 0.85f), 0.9f);
        }

        private GameObject MakeCube(string name, Vector3 position, Vector3 scale, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(transform);
            cube.transform.position = position;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            return cube;
        }

        private static void MakeChildCube(Transform parent, string name, Vector3 localPosition, Vector3 scale, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent);
            cube.transform.localPosition = localPosition;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
        }
    }
}
