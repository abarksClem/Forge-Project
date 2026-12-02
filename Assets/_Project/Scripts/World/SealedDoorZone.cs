using Forge.Player;
using UnityEngine;

namespace Forge.World
{
    /// <summary>Stand in front of the Great Door to see how many Sigils you still need.</summary>
    public class SealedDoorZone : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerHealth>() == null) return;
            if (LevelObjective.Instance != null) LevelObjective.Instance.ShowDoorStatus();
        }
    }
}
