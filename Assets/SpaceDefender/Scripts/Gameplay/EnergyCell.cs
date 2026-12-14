using UnityEngine;

namespace SpaceDefender
{
    public sealed class EnergyCell : MonoBehaviour
    {
        [SerializeField] private LevelSession session;
        [SerializeField, Min(0)] private int points = 100;

        public void Configure(LevelSession level) => session = level;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Astronaut player) && session.Collect(player, points))
            {
                CellPulse.Emit(transform.position, GetComponent<SpriteRenderer>().sprite);
                gameObject.SetActive(false);
            }
        }
    }
}
