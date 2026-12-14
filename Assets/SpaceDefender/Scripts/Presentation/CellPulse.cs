using UnityEngine;

namespace SpaceDefender
{
    // O brilho continua por alguns quadros após o coletável sair da cena.
    public sealed class CellPulse : MonoBehaviour
    {
        private SpriteRenderer sprite;
        private SpriteRenderer[] sparks;
        private float elapsed;
        private const float Duration = .36f;

        public static void Emit(Vector3 position, Sprite image)
        {
            var pulse = new GameObject("Brilho de coleta");
            pulse.transform.position = position;
            var renderer = pulse.AddComponent<SpriteRenderer>();
            renderer.sprite = image;
            renderer.sortingOrder = 11;
            var effect = pulse.AddComponent<CellPulse>();
            effect.sprite = renderer;
            effect.sparks = new SpriteRenderer[7];
            for (int i = 0; i < effect.sparks.Length; i++)
            {
                var point = new GameObject("Faísca");
                point.transform.SetParent(pulse.transform, false);
                var spark = point.AddComponent<SpriteRenderer>();
                spark.sprite = image;
                spark.sortingOrder = 12;
                effect.sparks[i] = spark;
            }
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / Duration);
            float spread = Mathf.SmoothStep(0, .83f, progress);
            transform.localScale = Vector3.one * Mathf.Lerp(1, 1.35f, progress);
            sprite.color = new Color(.55f, 1, .9f, (1 - progress) * .78f);
            for (int i = 0; i < sparks.Length; i++)
            {
                float angle = i * (Mathf.PI * 2 / sparks.Length);
                var spark = sparks[i];
                spark.transform.localPosition = new Vector3(Mathf.Cos(angle) * spread, Mathf.Sin(angle) * spread, 0);
                spark.transform.localScale = Vector3.one * (.10f + .06f * (1 - progress));
                spark.transform.localRotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg - 90);
                spark.color = new Color(.65f, 1, .87f, 1 - progress);
            }
            if (progress >= 1)
                Destroy(gameObject);
        }
    }
}
