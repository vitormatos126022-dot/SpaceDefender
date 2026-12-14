using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SpaceDefender
{
    // Lê ações a cada quadro e aplica movimento somente no passo da física.
    public sealed class Astronaut : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private CapsuleCollider2D capsule;
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private Animator animator;
        [SerializeField] private LayerMask groundLayers;
        [SerializeField] private LevelSession session;
        [SerializeField] private float walkSpeed = 4.6f;
        [SerializeField] private float runSpeed = 7.6f;
        [SerializeField] private float jumpSpeed = 10.8f;
        [SerializeField] private float climbSpeed = 3.2f;
        [SerializeField, Min(0)] private float jumpBuffer = .12f;
        [SerializeField, Min(0)] private float edgeGrace = .09f;

        private readonly HashSet<Collider2D> ladders = new();
        private InputAction move;
        private InputAction run;
        private InputAction jump;
        private Vector2 direction;
        private float gravity;
        private bool running;
        private float jumpUntil = float.NegativeInfinity;
        private float groundUntil = float.NegativeInfinity;
        private bool releaseLadder;
        private bool climbing;
        private float feetBeforeStep;

        public void Configure(Rigidbody2D rigidbody, CapsuleCollider2D collider,
            SpriteRenderer renderer, Animator controller, LayerMask ground)
        {
            body = rigidbody;
            capsule = collider;
            sprite = renderer;
            animator = controller;
            groundLayers = ground;
        }

        public void BindSession(LevelSession level) => session = level;

        private void Awake()
        {
            gravity = body.gravityScale;
            feetBeforeStep = capsule.bounds.min.y;
            move = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d").With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            run = new InputAction("Run", InputActionType.Button, "<Keyboard>/leftShift");
            run.AddBinding("<Keyboard>/rightShift");
            jump = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        }

        private void OnEnable()
        {
            move.Enable();
            run.Enable();
            jump.Enable();
        }

        private void OnDisable()
        {
            move.Disable();
            run.Disable();
            jump.Disable();
            direction = Vector2.zero;
            jumpUntil = float.NegativeInfinity;
        }

        private void OnDestroy()
        {
            move.Dispose();
            run.Dispose();
            jump.Dispose();
        }

        private void Update()
        {
            if (Time.timeScale == 0) return;
            direction = move.ReadValue<Vector2>();
            running = run.IsPressed();
            if (jump.WasPressedThisFrame())
                jumpUntil = Time.time + jumpBuffer;
        }

        private void FixedUpdate()
        {
            Bounds bounds = capsule.bounds;
            feetBeforeStep = bounds.min.y;
            Vector2 probe = new(bounds.center.x, bounds.min.y - 0.035f);
            bool grounded = body.linearVelocity.y <= 0.15f &&
                Physics2D.OverlapBox(probe, new Vector2(bounds.size.x * 0.85f, 0.12f), 0, groundLayers);

            float now = Time.time;
            if (grounded) groundUntil = now + edgeGrace;
            bool verticalInput = Mathf.Abs(direction.y) > .15f;
            if (!verticalInput || ladders.Count == 0) releaseLadder = false;
            // O pulo pode soltar a escada mesmo enquanto o botão de subida está pressionado.
            climbing = !releaseLadder && ladders.Count > 0 && (climbing || verticalInput);
            float vertical = climbing ? direction.y * climbSpeed : body.linearVelocity.y;
            // Uma janela curta preserva um pulo pedido perto da borda ou antes do pouso.
            if (now <= jumpUntil && (grounded || now <= groundUntil || climbing))
            {
                releaseLadder = climbing;
                climbing = false;
                vertical = jumpSpeed;
                grounded = false;
                jumpUntil = groundUntil = float.NegativeInfinity;
                session?.PlayJump();
            }

            body.gravityScale = climbing ? 0 : gravity;
            float horizontal = direction.x * (running && !climbing ? runSpeed : walkSpeed);
            body.linearVelocity = new Vector2(horizontal, vertical);
            if (Mathf.Abs(horizontal) > 0.1f)
                sprite.flipX = horizontal < 0;

            animator.SetBool("Grounded", grounded);
            animator.SetBool("Climbing", climbing);
            animator.SetFloat("Speed", Mathf.Abs(horizontal));
            animator.SetBool("Running", running);
            animator.SetFloat("ClimbRate", Mathf.Abs(direction.y));
        }

        private void OnTriggerEnter2D(Collider2D other) => RegisterLadder(other);

        // Revalida o contato quando o reposicionamento termina dentro da mesma escada.
        private void OnTriggerStay2D(Collider2D other) => RegisterLadder(other);

        private void RegisterLadder(Collider2D other)
        {
            if (other.TryGetComponent<Ladder>(out _))
                ladders.Add(other);
        }

        private void OnTriggerExit2D(Collider2D other) => ladders.Remove(other);

        public void Respawn(Vector2 position)
        {
            climbing = false;
            ladders.Clear();
            releaseLadder = false;
            jumpUntil = groundUntil = float.NegativeInfinity;
            body.gravityScale = gravity;
            body.position = position;
            transform.position = position;
            body.linearVelocity = Vector2.zero;
            feetBeforeStep = position.y + capsule.offset.y - capsule.size.y * .5f;
        }

        public bool IsStomping(Bounds enemy)
        {
            if (!enabled || !body.simulated || climbing || body.linearVelocity.y >= -.1f)
                return false;

            Bounds player = capsule.bounds;
            // O pé precisa vir de cima; a margem horizontal evita confundir a lateral com o topo.
            return feetBeforeStep >= enemy.max.y - .16f &&
                Mathf.Abs(player.center.x - enemy.center.x) <= enemy.extents.x + player.extents.x * .55f;
        }

        public void BounceFromStomp()
        {
            releaseLadder = true;
            climbing = false;
            jumpUntil = groundUntil = float.NegativeInfinity;
            body.gravityScale = gravity;
            body.linearVelocity = new Vector2(body.linearVelocity.x, 6.1f);
            animator.SetBool("Grounded", false);
            animator.SetBool("Climbing", false);
        }

        public void SetInvulnerable(bool active) =>
            sprite.color = active ? new Color(0.55f, 1f, 1f, 0.65f) : Color.white;

        public void Stop()
        {
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
            enabled = false;
            animator.SetFloat("Speed", 0);
            animator.SetBool("Climbing", false);
            animator.SetBool("Grounded", true);
        }
    }
}

