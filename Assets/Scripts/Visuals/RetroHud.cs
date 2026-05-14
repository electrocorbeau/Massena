using UnityEngine;

namespace Massena.Visuals
{
    public sealed class RetroHud : MonoBehaviour
    {
        private GUIStyle _title;
        private GUIStyle _small;
        private float _bootEnd;

        private void Awake()
        {
            _bootEnd = Time.time + 4.5f;
        }

        private void OnGUI()
        {
            _title ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                normal = { textColor = new Color(1f, 0.55f, 0.2f) },
                alignment = TextAnchor.MiddleCenter
            };
            _small ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                normal = { textColor = new Color(0.8f, 0.68f, 1f) },
                alignment = TextAnchor.MiddleLeft
            };

            if (Time.time < _bootEnd)
            {
                GUI.color = Color.black;
                GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
                GUI.Label(new Rect(0, Screen.height * 0.34f, Screen.width, 40f), "MASSENA.EXE", _title);
                GUI.Label(new Rect(0, Screen.height * 0.42f, Screen.width, 40f), "CD-ROM multimedia francais 1999 - lecture du disque...", _title);
                GUI.Label(new Rect(30f, Screen.height - 60f, 500f, 30f), "ZQSD + souris / Shift courir / Espace sauter", _small);
                return;
            }

            GUI.Label(new Rect(18f, 18f, 520f, 24f), "PLACE MASSENA // nuit // signal faible // trois personnages detectes", _small);
        }
    }
}
