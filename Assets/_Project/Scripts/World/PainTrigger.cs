using Forge.Core;
using Forge.Player;
using Forge.UI;
using UnityEngine;

namespace Forge.World
{
    /// <summary>Thorns: hurts the player (not lethal on its own) so the tutorial can teach healing.</summary>
    public class PainTrigger : MonoBehaviour
    {
        [SerializeField] private int damage = 35;
        [SerializeField] private float cooldown = 2f;
        [SerializeField] private string message = "The thorns cut you! Press F to drink a flask.";

        private float lastHit = -999f;

        public void Configure(int amount, string hint)
        {
            damage = amount;
            message = hint;
        }

        // Stay (not Enter) so dodging into the thorns only delays the hit.
        private void OnTriggerStay2D(Collider2D other)
        {
            var health = other.GetComponentInParent<PlayerHealth>();
            if (health == null || health.IsDead || Time.time - lastHit < cooldown) return;
            if (health.Health <= damage) return; // never kills: this is a lesson, not a trap

            lastHit = Time.time;
            // Source just behind the player, so the knockback pushes them forward through the thorns.
            Vector2 source = (Vector2)health.transform.position + Vector2.left;
            if (health.TakeDamage(new DamageInfo(damage, source, gameObject)))
                GameHUD.ShowMessage(message, 5f);
        }
    }
}
