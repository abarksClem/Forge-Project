using Forge.Player;
using Forge.UI;
using Forge.Utilities;
using UnityEngine;

namespace Forge.World
{
    /// <summary>
    /// Runs the level's goal: collect the Sigils -> the Great Door opens -> defeat the boss -> ring the Bell.
    /// Shows the current objective in the top-right corner and a results screen at the end.
    /// </summary>
    public class LevelObjective : MonoBehaviour
    {
        public static LevelObjective Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        [SerializeField] private string levelName = "Level 1 - The Ashen Nave";
        [SerializeField] private int sigilsRequired = 3;
        [Tooltip("Shown at the start. Leave empty for the default 'find the Sigils' line.")]
        [SerializeField] private string introMessage = "";
        [Tooltip("Objective shown before any Sigil is found. Leave empty to show the Sigil count.")]
        [SerializeField] private string defaultObjective = "";
        [SerializeField] private GameObject greatDoor;
        [SerializeField] private SpriteRenderer[] sockets;
        [SerializeField] private Color socketLit = new Color(1f, 0.8f, 0.3f);
        [SerializeField] private Color socketUnlit = new Color(0.2f, 0.18f, 0.18f);

        private PlayerHealth player;
        private PlayerCurrency currency;
        private int sigils;
        private int deaths;
        private bool wasDead;
        private bool doorOpen;
        private bool bossDefeated;
        private bool complete;
        private float startTime;
        private float endTime;
        private GUIStyle panelStyle, bigStyle, textStyle, centerStyle;

        public bool BellInRange { get; set; }
        /// <summary>Set by tutorial lessons to replace the objective text while a lesson is active.</summary>
        public string LessonText { get; set; }
        public bool BossDefeated => bossDefeated;
        public bool IsComplete => complete;

        public void Configure(GameObject door, SpriteRenderer[] doorSockets)
        {
            greatDoor = door;
            sockets = doorSockets;
        }

        private void Awake() => Instance = this;

        private void Start()
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null)
            {
                player = p.GetComponent<PlayerHealth>();
                currency = p.GetComponent<PlayerCurrency>();
            }
            startTime = Time.time;
            UpdateSockets();
            string intro = string.IsNullOrEmpty(introMessage)
                ? $"{levelName}: find the {(sigilsRequired == 1 ? "Sigil" : sigilsRequired + " Sigils")} to open the Great Door."
                : introMessage;
            GameHUD.ShowMessage(intro, 6f);
        }

        private void Update()
        {
            if (player == null || complete) return;
            if (player.IsDead && !wasDead) deaths++;
            wasDead = player.IsDead;
        }

        public void CollectSigil(string sigilName)
        {
            sigils++;
            UpdateSockets();
            GameFeel.Shake(0.15f, 0.3f);

            if (sigils >= sigilsRequired && !doorOpen)
            {
                doorOpen = true;
                if (greatDoor != null) greatDoor.SetActive(false);
                GameHUD.ShowMessage("All Sigils gathered. The Great Door has opened!", 6f);
            }
            else
            {
                GameHUD.ShowMessage($"{sigilName} obtained ({sigils}/{sigilsRequired})", 4f);
            }
        }

        public void ShowDoorStatus()
        {
            if (!doorOpen) GameHUD.ShowMessage($"The Great Door is sealed. Sigils: {sigils}/{sigilsRequired}", 3f);
        }

        public void OnBossDefeated()
        {
            bossDefeated = true;
            GameHUD.ShowMessage("The Warden falls. Ring the Bell to end your trial.", 6f);
        }

        public void CompleteLevel()
        {
            if (complete || !bossDefeated) return;
            complete = true;
            endTime = Time.time;
        }

        private void UpdateSockets()
        {
            if (sockets == null) return;
            for (int i = 0; i < sockets.Length; i++)
                if (sockets[i] != null) sockets[i].color = i < sigils ? socketLit : socketUnlit;
        }

        private string ObjectiveText()
        {
            if (!doorOpen)
            {
                if (!string.IsNullOrEmpty(LessonText)) return LessonText;
                if (!string.IsNullOrEmpty(defaultObjective) && sigils == 0) return defaultObjective;
                return $"Find the Sigils  ({sigils}/{sigilsRequired})";
            }
            if (!bossDefeated) return "Pass the Great Door and defeat the guardian";
            return "Ring the Bell";
        }

        private void OnGUI()
        {
            CreateStyles();
            float scale = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;

            if (!complete)
            {
                // Objective panel, top right.
                var box = new Rect(width - 380, 20, 360, 52);
                GUI.DrawTexture(box, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(0f, 0f, 0f, 0.55f), 0f, 0f);
                GUI.Label(new Rect(box.x + 12, box.y + 4, box.width - 24, 20), "OBJECTIVE", panelStyle);
                GUI.Label(new Rect(box.x + 12, box.y + 24, box.width - 24, 24), ObjectiveText(), textStyle);

                if (BellInRange && bossDefeated)
                    GUI.Label(new Rect(0, 520, width, 30), "[E] Ring the Bell", centerStyle);
                return;
            }

            // Results screen.
            GUI.DrawTexture(new Rect(0, 0, width, 720), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(0f, 0f, 0f, 0.75f), 0f, 0f);
            float t = endTime - startTime;
            GUI.Label(new Rect(0, 220, width, 60), "LEVEL COMPLETE", bigStyle);
            GUI.Label(new Rect(0, 290, width, 30), levelName, centerStyle);
            GUI.Label(new Rect(0, 340, width, 30), $"Time  {Mathf.FloorToInt(t / 60f)}:{Mathf.FloorToInt(t % 60f):00}", centerStyle);
            GUI.Label(new Rect(0, 370, width, 30), $"Deaths  {deaths}", centerStyle);
            if (currency != null) GUI.Label(new Rect(0, 400, width, 30), $"Ash  {currency.Ash}", centerStyle);
        }

        private void CreateStyles()
        {
            if (textStyle != null) return;
            panelStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold };
            panelStyle.normal.textColor = new Color(1f, 0.8f, 0.4f);
            textStyle = new GUIStyle(GUI.skin.label) { fontSize = 18 };
            textStyle.normal.textColor = Color.white;
            centerStyle = new GUIStyle(textStyle) { fontSize = 20, alignment = TextAnchor.MiddleCenter };
            bigStyle = new GUIStyle(GUI.skin.label) { fontSize = 40, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            bigStyle.normal.textColor = new Color(1f, 0.82f, 0.35f);
        }
    }
}
