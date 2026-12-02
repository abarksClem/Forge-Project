using Forge.Player;
using UnityEngine;

namespace Forge.World
{
    /// <summary>Shakes when you stand on it, collapses shortly after, and comes back a few seconds later.</summary>
    [RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
    public class CrumblingPlatform : MonoBehaviour
    {
        private enum State { Solid, Shaking, Gone }

        [SerializeField] private float crumbleDelay = 0.5f;
        [SerializeField] private float respawnDelay = 3f;
        [SerializeField] private Color warnColor = new Color(0.75f, 0.35f, 0.2f);

        private Collider2D col;
        private SpriteRenderer sr;
        private Color baseColor;
        private Vector3 basePosition;
        private State state;
        private float timer;

        private void Awake()
        {
            col = GetComponent<Collider2D>();
            sr = GetComponent<SpriteRenderer>();
            baseColor = sr.color;
            basePosition = transform.position;
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (state != State.Solid) return;
            if (collision.collider.GetComponentInParent<PlayerHealth>() == null) return;
            if (collision.transform.position.y < transform.position.y) return; // only when stood on

            state = State.Shaking;
            timer = crumbleDelay;
        }

        private void Update()
        {
            switch (state)
            {
                case State.Shaking:
                    timer -= Time.deltaTime;
                    sr.color = Color.Lerp(warnColor, baseColor, Mathf.Clamp01(timer / crumbleDelay));
                    transform.position = basePosition + (Vector3)(Random.insideUnitCircle * 0.04f);
                    if (timer <= 0f)
                    {
                        state = State.Gone;
                        timer = respawnDelay;
                        col.enabled = false;
                        sr.enabled = false;
                        transform.position = basePosition;
                    }
                    break;

                case State.Gone:
                    timer -= Time.deltaTime;
                    if (timer <= 0f)
                    {
                        state = State.Solid;
                        col.enabled = true;
                        sr.enabled = true;
                        sr.color = baseColor;
                    }
                    break;
            }
        }
    }
}
