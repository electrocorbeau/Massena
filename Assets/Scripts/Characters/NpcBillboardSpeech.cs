using UnityEngine;

namespace Massena.Characters
{
    public sealed class NpcBillboardSpeech : MonoBehaviour
    {
        [SerializeField] private string[] lines;
        [SerializeField] private float interval = 1.4f;
        private int _index;

        public void Configure(params string[] textLines)
        {
            lines = textLines;
        }

        private void OnGUI()
        {
            if (Camera.main == null || lines == null || lines.Length == 0)
            {
                return;
            }

            var screen = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2.2f);
            if (screen.z < 0f)
            {
                return;
            }

            _index = Mathf.FloorToInt(Time.time / interval) % lines.Length;
            GUI.color = new Color(1f, 0.78f, 0.95f, 0.78f);
            GUI.Label(new Rect(screen.x - 90f, Screen.height - screen.y, 180f, 24f), lines[_index]);
        }
    }
}
