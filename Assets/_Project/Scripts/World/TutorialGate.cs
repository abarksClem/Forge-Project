using Forge.Enemies;
using Forge.Player;
using Forge.UI;
using UnityEngine;

namespace Forge.World
{
    /// <summary>
    /// One tutorial lesson. Walking into the zone shows the instruction (and puts it in the
    /// objective panel). The gate stays shut until the player actually does the thing.
    /// </summary>
    public class TutorialGate : MonoBehaviour
    {
        public enum Lesson { DefeatEnemies, Parry, Dodge, Heal, Rest }

        [SerializeField] private Lesson lesson;
        [SerializeField] private string instruction = "";
        [SerializeField] private string doneMessage = "Well done.";
        [SerializeField] private GameObject gate;
        [SerializeField] private EnemyBase[] enemies;
        [SerializeField] private Shrine shrine;

        private PlayerHealth health;
        private PlayerCombat combat;
        private PlayerController controller;
        private bool active;
        private bool done;

        public void Configure(Lesson what, string howTo, string onDone, GameObject gateObject, EnemyBase[] targets, Shrine restShrine)
        {
            lesson = what;
            instruction = howTo;
            doneMessage = onDone;
            gate = gateObject;
            enemies = targets;
            shrine = restShrine;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (done) return;
            var h = other.GetComponentInParent<PlayerHealth>();
            if (h == null) return;

            health = h;
            combat = h.GetComponent<PlayerCombat>();
            controller = h.GetComponent<PlayerController>();
            active = true;

            string text = instruction;
            if (lesson == Lesson.Heal && health.Health >= health.MaxHealth)
                text = "You're unhurt. Walk back through the thorns, then press F.";
            GameHUD.ShowMessage(text, 6f);
            if (LevelObjective.Instance != null) LevelObjective.Instance.LessonText = instruction;
        }

        private void Update()
        {
            if (!active || done || health == null) return;
            if (!LessonComplete()) return;

            done = true;
            if (gate != null) gate.SetActive(false);
            GameHUD.ShowMessage(doneMessage, 5f);
            if (LevelObjective.Instance != null) LevelObjective.Instance.LessonText = null;
        }

        private bool LessonComplete()
        {
            switch (lesson)
            {
                case Lesson.DefeatEnemies:
                    foreach (EnemyBase enemy in enemies)
                        if (enemy != null && !enemy.IsDead) return false;
                    return true;
                case Lesson.Parry:
                    return combat != null && combat.RiposteReady;          // only true right after a parry
                case Lesson.Dodge:
                    return controller != null && controller.IsDodging;
                case Lesson.Heal:
                    return health.Flasks < health.MaxFlasks;              // a flask was used
                case Lesson.Rest:
                    return shrine != null && Shrine.Current == shrine;
                default:
                    return true;
            }
        }
    }
}
