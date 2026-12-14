using UnityEngine;

namespace SpaceDefender
{
    // Perigo fixo. Os robôs resolvem seu contato de topo e lateral separadamente.
    public sealed class DamageZone : MonoBehaviour
    {
        [SerializeField] private LevelSession session;
        public void Configure(LevelSession level) => session = level;

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.TryGetComponent(out Astronaut player))
                session.TakeDamage(player);
        }
    }
}
