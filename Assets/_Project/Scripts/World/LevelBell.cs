using Forge.Player;
using Forge.Utilities;
using UnityEngine;

namespace Forge.World
{
    /// <summary>The level's finish line. Appears after the boss dies; press Interact next to it to complete the level.</summary>
    public class LevelBell : MonoBehaviour
    {
        private PlayerHealth player;
        private PlayerInputReader input;

        private void Update()
        {
            if (player == null || player.IsDead || LevelObjective.Instance == null) return;
            if (!input.Interact.WasPressedThisFrame()) return;

            LevelObjective.Instance.CompleteLevel();
            GameFeel.Shake(0.3f, 0.8f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var health = other.GetComponentInParent<PlayerHealth>();
            if (health == null) return;
            player = health;
            input = health.GetComponent<PlayerInputReader>();
            if (LevelObjective.Instance != null) LevelObjective.Instance.BellInRange = true;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (player == null || other.GetComponentInParent<PlayerHealth>() != player) return;
            player = null;
            input = null;
            if (LevelObjective.Instance != null) LevelObjective.Instance.BellInRange = false;
        }
    }
}
