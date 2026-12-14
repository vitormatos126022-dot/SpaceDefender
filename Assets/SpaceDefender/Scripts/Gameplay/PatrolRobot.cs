using UnityEngine;

namespace SpaceDefender
{
    public sealed class PatrolRobot : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Collider2D contact;
        [SerializeField] private Animator animator;
        [SerializeField] private LevelSession session;
        [SerializeField, Min(0.1f)] private float leftDistance = 2f;
        [SerializeField, Min(0.1f)] private float rightDistance = 2f;
        [SerializeField, Min(0.1f)] private float speed = 2.3f;

        private float left;
        private float right;
        private bool movingRight = true;
        private bool defeated;
        public bool IsDefeated => defeated;

        public void Configure(Rigidbody2D rigidbody, SpriteRenderer renderer, Collider2D collider, Animator controller)
        {
            body = rigidbody;
            sprite = renderer;
            contact = collider;
            animator = controller;
        }

        public void BindSession(LevelSession level) => session = level;

        public void SetRoute(float leftRange, float rightRange, float patrolSpeed)
        {
            leftDistance = leftRange;
            rightDistance = rightRange;
            speed = patrolSpeed;
        }

        private void Start()
        {
            // Os limites são medidos a partir da posição colocada na cena.
            left = body.position.x - leftDistance;
            right = body.position.x + rightDistance;
        }

        private void FixedUpdate()
        {
            if (defeated) return;
            float target = movingRight ? right : left;
            Vector2 next = body.position;
            next.x = Mathf.MoveTowards(next.x, target, speed * Time.fixedDeltaTime);
            sprite.flipX = !movingRight;
            body.MovePosition(next);
            if (Mathf.Approximately(next.x, target))
                movingRight = !movingRight;
        }

        private void OnTriggerEnter2D(Collider2D other) => ResolveContact(other);
        private void OnTriggerStay2D(Collider2D other) => ResolveContact(other);

        private void ResolveContact(Collider2D other)
        {
            if (defeated || !other.TryGetComponent(out Astronaut player)) return;
            if (player.IsStomping(contact.bounds))
            {
                if (!session.RewardStomp(player)) return;
                defeated = true;
                contact.enabled = false;
                body.linearVelocity = Vector2.zero;
                animator.SetBool("Defeated", true);
                Destroy(gameObject, .55f);
                return;
            }

            session.TakeDamage(player, enemy: true);
        }
    }
}
