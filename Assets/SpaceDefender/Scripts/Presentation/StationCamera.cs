using UnityEngine;

namespace SpaceDefender
{
    public sealed class StationCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float leftLimit = 0f;
        [SerializeField] private float rightLimit = 48f;
        [SerializeField] private float verticalCenter = 2.75f;
        [SerializeField] private float smoothTime = 0.18f;
        private Camera view;
        private float horizontalVelocity;

        public void Configure(Transform player, float width)
        {
            target = player;
            rightLimit = width;
        }

        private void Awake() => view = GetComponent<Camera>();

        private void LateUpdate()
        {
            // As bordas da vista ficam dentro do cenário, respeitando a proporção da tela.
            float halfWidth = view.orthographicSize * view.aspect;
            float min = leftLimit + halfWidth;
            float max = rightLimit - halfWidth;
            float desired = min <= max ? Mathf.Clamp(target.position.x, min, max) : (leftLimit + rightLimit) / 2f;
            Vector3 position = transform.position;
            if (Mathf.Abs(desired - position.x) > halfWidth)
            {
                position.x = desired;
                horizontalVelocity = 0;
            }
            else
            {
                position.x = Mathf.SmoothDamp(position.x, desired, ref horizontalVelocity, smoothTime);
            }
            position.y = verticalCenter;
            transform.position = position;
        }
    }
}

