using UnityEngine;

namespace SpaceDefender
{
    // Desloca só a arte decorativa. Colisores e objetos jogáveis ficam na cena.
    [DefaultExecutionOrder(90)]
    public sealed class StationScenicMotion : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField] private SpriteRenderer wall;
        [SerializeField] private SpriteRenderer[] motes;
        [SerializeField] private float levelWidth;

        public void Configure(Camera camera, SpriteRenderer background, SpriteRenderer[] details, float width)
        {
            view = camera;
            wall = background;
            motes = details;
            levelWidth = width;
        }

        private void LateUpdate()
        {
            float height = view.orthographicSize * 2;
            float width = height * view.aspect;
            Vector3 center = view.transform.position;
            float travel = Mathf.Clamp01(center.x / levelWidth) * 2 - 1;
            Vector2 size = wall.sprite.bounds.size;
            float scale = Mathf.Max(width * 1.27f / size.x, height * 1.10f / size.y);
            wall.transform.localScale = Vector3.one * scale;
            wall.transform.position = new Vector3(center.x - width * .12f * travel, center.y, 0);

            float time = Time.time;
            for (int i = 0; i < motes.Length; i++)
            {
                float x = Mathf.Repeat(i * .618034f + time * (.013f + .003f * (i % 3)), 1) - .5f;
                float y = Mathf.Repeat(i * .381966f + time * .033f, 1) - .5f;
                motes[i].transform.position = new Vector3(center.x + x * width, center.y + y * height, 0);
                Color light = motes[i].color;
                light.a = .10f + .15f * Mathf.Pow(Mathf.Sin(time * 1.15f + i), 2);
                motes[i].color = light;
            }
        }
    }
}
