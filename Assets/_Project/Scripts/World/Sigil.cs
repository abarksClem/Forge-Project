using Forge.Player;
using UnityEngine;

namespace Forge.World
{
    /// <summary>Key item. Touch it to collect; LevelObjective counts it toward opening the Great Door.</summary>
    public class Sigil : MonoBehaviour
    {
        [SerializeField] private string sigilName = "Sigil";

        private Vector3 basePosition;
        private bool taken;

        public void Configure(string displayName) => sigilName = displayName;

        private void Start() => basePosition = transform.position;

        private void Update()
        {
            transform.position = basePosition + Vector3.up * (Mathf.Sin(Time.time * 2.5f) * 0.2f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (taken) return;
            var health = other.GetComponentInParent<PlayerHealth>();
            if (health == null || health.IsDead) return;

            taken = true;
            if (LevelObjective.Instance != null) LevelObjective.Instance.CollectSigil(sigilName);
            gameObject.SetActive(false);
        }
    }
}
