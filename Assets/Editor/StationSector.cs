using UnityEngine;

namespace SpaceDefender.Editor
{
    // Coordenadas editáveis de cada setor. O gerador reutiliza os mesmos prefabs.
    internal sealed class StationSector
    {
        internal struct Deck
        {
            internal float Left, Right, Top;
            internal Deck(float left, float right, float top = 0)
            {
                Left = left;
                Right = right;
                Top = top;
            }
        }

        internal struct Patrol
        {
            internal float X, Y, Left, Right, Speed;
            internal Patrol(float x, float y, float left, float right, float speed)
            {
                X = x;
                Y = y;
                Left = left;
                Right = right;
                Speed = speed;
            }
        }

        internal string Scene, Title, Message, Next;
        internal int Theme;
        internal float Width;
        internal Color32 WallTint, Accent;
        internal Deck[] Decks;
        internal float[] Ladders, Hazards;
        internal Vector2[] Cells;
        internal Patrol[] Robots;

        internal static StationSector[] Campaign() => new[]
        {
            new StationSector
            {
                Scene = "Level01", Title = "Estação Espacial", Next = "Level02", Width = 48, Theme = 0,
                Message = "Use a escada para alcançar a passarela. Caia sobre os robôs para derrotá-los.",
                WallTint = new(255, 255, 255, 255), Accent = new(73, 243, 221, 255),
                Decks = new Deck[] { new(0, 20), new(23.1f, 35), new(38.15f, 48), new(11.45f, 19.3f, 3.2f), new(27.35f, 29.95f, 1f) },
                Ladders = new[] { 10.7f },
                Hazards = new[] { 8.05f, 32f },
                Cells = new Vector2[] { new(5.6f, .85f), new(15.4f, 4.05f), new(28.65f, 1.85f), new(40.3f, .85f) },
                Robots = new Patrol[] { new(16.4f, .625f, 2.1f, 2.1f, 2.15f), new(43.1f, .625f, 1.25f, 1.2f, 2.65f) }
            },
            new StationSector
            {
                Scene = "Level02", Title = "Laboratório Abandonado", Next = "Level03", Width = 58, Theme = 1,
                Message = "Os equipamentos foram abandonados. Use os acessos altos e corra nos vãos.",
                WallTint = new(166, 238, 226, 255), Accent = new(131, 229, 203, 255),
                Decks = new Deck[] { new(0, 14.4f), new(17.8f, 32), new(35.65f, 46.7f), new(50.1f, 58),
                    new(8.55f, 13.5f, 3.2f), new(28.55f, 33.25f, 3.2f), new(40.2f, 43.8f, 1.15f) },
                Ladders = new[] { 7.8f, 27.8f },
                Hazards = new[] { 12.25f, 24.45f, 44.65f },
                Cells = new Vector2[] { new(5.1f, .85f), new(11.1f, 4.05f), new(21.15f, .85f), new(30.9f, 4.05f), new(42.25f, 2f) },
                Robots = new Patrol[] { new(21.75f, .625f, .5f, 1.1f, 2.75f), new(38.3f, .625f, .9f, 1.45f, 2.95f), new(53.6f, .625f, 1.55f, 1.1f, 3.15f) }
            },
            new StationSector
            {
                Scene = "Level03", Title = "Reator Nuclear", Next = "", Width = 68, Theme = 2,
                Message = "Recupere as últimas células e estabilize o reator para completar a missão.",
                WallTint = new(247, 172, 189, 255), Accent = new(255, 170, 115, 255),
                Decks = new Deck[] { new(0, 14.4f), new(18.25f, 29.6f), new(33.7f, 45), new(49.15f, 57.5f), new(61.45f, 68),
                    new(9.25f, 13.55f, 3.2f), new(21.1f, 24.65f, 1.15f), new(41.15f, 46.35f, 3.2f), new(51.1f, 54.2f, 1.05f) },
                Ladders = new[] { 8.5f, 40.4f },
                Hazards = new[] { 6.25f, 27.15f, 38.05f, 55.45f, 64.95f },
                Cells = new Vector2[] { new(4.35f, .85f), new(11.65f, 4.05f), new(22.7f, 2f), new(36.5f, .85f), new(43.95f, 4.05f), new(52.65f, 1.9f) },
                Robots = new Patrol[] { new(11.25f, .625f, 1.6f, 1.25f, 3.05f), new(24.35f, .625f, 2.8f, 1.5f, 3.2f),
                    new(36.65f, .625f, 1.05f, .95f, 3.35f), new(44f, 3.825f, 1.1f, 1.05f, 3.55f), new(63.05f, .625f, .4f, .88f, 3.7f) }
            }
        };
    }
}
