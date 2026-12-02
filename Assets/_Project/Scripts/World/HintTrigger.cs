using Forge.Player;
using Forge.UI;
using UnityEngine;

namespace Forge.World
{
    /// <summary>Signpost: shows a one-line hint when the player walks past.</summary>
    public class HintTrigger : MonoBehaviour
    {
        [SerializeField, TextArea] private string text = "";
        [SerializeField] private float duration = 4f;
        [SerializeField] private float cooldown = 8f;

        private float lastShown = -999f;

        public void Configure(string hint) => text = hint;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerHealth>() == null) return;
            if (Time.time - lastShown < cooldown) return;
            lastShown = Time.time;
            GameHUD.ShowMessage(text, duration);
        }
    }
}
