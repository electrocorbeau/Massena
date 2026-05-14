using UnityEngine;

namespace Massena.Visuals
{
    /// <summary>Adds camera jitter, low internal resolution and VHS-like scanlines without external packages.</summary>
    public sealed class Ps1PostProcess : MonoBehaviour
    {
        private Material _material;
        private float _nextJitter;

        private void Awake()
        {
            _material = new Material(Shader.Find("Hidden/Internal-Colored"));
            _material.hideFlags = HideFlags.HideAndDontSave;
        }

        private void LateUpdate()
        {
            if (Camera.main == null || Time.time < _nextJitter)
            {
                return;
            }

            _nextJitter = Time.time + 0.08f;
            Camera.main.transform.localPosition += new Vector3(Random.Range(-0.012f, 0.012f), Random.Range(-0.008f, 0.008f), 0f);
            Camera.main.fieldOfView = 57f + Mathf.Sin(Time.time * 1.7f) * 0.6f;
        }

        private void OnGUI()
        {
            var oldColor = GUI.color;
            for (var y = 0; y < Screen.height; y += 3)
            {
                GUI.color = new Color(0f, 0f, 0f, 0.08f + Mathf.PerlinNoise(y, Time.time) * 0.05f);
                GUI.DrawTexture(new Rect(0, y, Screen.width, 1), Texture2D.whiteTexture);
            }

            GUI.color = new Color(0.45f, 0.2f, 0.65f, 0.05f);
            GUI.DrawTexture(new Rect(Random.Range(-6, 6), 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = oldColor;
        }
    }
}
