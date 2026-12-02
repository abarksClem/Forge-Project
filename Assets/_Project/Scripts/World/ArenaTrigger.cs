using Forge.Enemies;
using Forge.Player;
using Forge.UI;
using UnityEngine;

namespace Forge.World
{
    /// <summary>
    /// Ambush room. Walking in closes the gates and wakes the enemies.
    /// Kill them all: the gates open, the reward appears, and the arena stays cleared.
    /// Die inside: everything resets so you can try again.
    /// </summary>
    public class ArenaTrigger : MonoBehaviour
    {
        private enum State { Idle, Active, Cleared }

        [SerializeField] private EnemyBase[] enemies;
        [SerializeField] private GameObject[] gates;
        [SerializeField] private GameObject reward;
        [SerializeField] private bool bossArena;
        [SerializeField] private string startMessage = "The doors slam shut!";
        [SerializeField] private string clearMessage = "The way is open.";

        private State state;
        private PlayerHealth player;

        public void Configure(EnemyBase[] arenaEnemies, GameObject[] arenaGates, GameObject arenaReward,
                              bool isBoss, string onStart, string onClear)
        {
            enemies = arenaEnemies;
            gates = arenaGates;
            reward = arenaReward;
            bossArena = isBoss;
            startMessage = onStart;
            clearMessage = onClear;
        }

        private void Start()
        {
            SetGates(false);
            foreach (EnemyBase enemy in enemies)
                if (enemy != null) enemy.gameObject.SetActive(false);
            if (reward != null) reward.SetActive(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (state != State.Idle) return;
            var health = other.GetComponentInParent<PlayerHealth>();
            if (health == null || health.IsDead) return;

            player = health;
            state = State.Active;
            SetGates(true);
            foreach (EnemyBase enemy in enemies)
            {
                if (enemy == null) continue;
                enemy.gameObject.SetActive(true);
                enemy.Respawn();
            }
            if (!string.IsNullOrEmpty(startMessage)) GameHUD.ShowMessage(startMessage, 3f);
        }

        private void Update()
        {
            if (state != State.Active) return;

            if (player != null && player.IsDead)
            {
                // Reset so the fight starts fresh next time.
                state = State.Idle;
                SetGates(false);
                foreach (EnemyBase enemy in enemies)
                    if (enemy != null) enemy.gameObject.SetActive(false);
                return;
            }

            foreach (EnemyBase enemy in enemies)
                if (enemy != null && !enemy.IsDead) return;

            state = State.Cleared;
            SetGates(false);
            foreach (EnemyBase enemy in enemies)
                if (enemy != null) Destroy(enemy.gameObject); // cleared arenas stay cleared
            if (reward != null) reward.SetActive(true);

            if (bossArena && LevelObjective.Instance != null) LevelObjective.Instance.OnBossDefeated();
            else if (!string.IsNullOrEmpty(clearMessage)) GameHUD.ShowMessage(clearMessage, 4f);
        }

        private void SetGates(bool closed)
        {
            foreach (GameObject gate in gates)
                if (gate != null) gate.SetActive(closed);
        }
    }
}
