using UnityEngine;

namespace SpaceDefender
{
    public sealed class ExitDoor : MonoBehaviour
    {
        [SerializeField] private LevelSession session;
        [SerializeField] private SpriteRenderer indicator;
        [SerializeField] private Sprite closedSprite;
        [SerializeField] private Sprite openSprite;
        private bool unlocked;

        public void Configure(LevelSession level, SpriteRenderer renderer, Sprite closed, Sprite open)
        {
            session = level;
            indicator = renderer;
            closedSprite = closed;
            openSprite = open;
        }

        public void SetUnlocked(bool value)
        {
            unlocked = value;
            indicator.sprite = unlocked ? openSprite : closedSprite;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Astronaut player))
                session.TryExit(player);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (unlocked && other.TryGetComponent(out Astronaut player))
                session.TryExit(player);
        }
    }
}
