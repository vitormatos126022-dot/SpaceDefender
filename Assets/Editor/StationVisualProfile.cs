using UnityEngine;

namespace SpaceDefender.Editor
{
    // O perfil troca as referências dos prefabs sem editar os sprites do protótipo.
    public sealed class StationVisualProfile : ScriptableObject
    {
        [Header("Personagens")]
        public Sprite astronautIdle;
        public Sprite robotIdle;
        public AnimatorOverrideController astronautClips;
        public AnimatorOverrideController robotClips;

        [Header("Objetos comuns")]
        public Sprite platform;
        public Sprite laboratoryPlatform;
        public Sprite reactorPlatform;
        public Sprite ladder;
        public Sprite cell;
        public Sprite doorClosed;
        public Sprite doorOpen;
        public Sprite hazard;

        [Header("Cenários")]
        public Sprite wall;
        public Sprite stationLandmark;
        public Sprite laboratoryLandmark;
        public Sprite reactorLandmark;
        public Sprite stationBackground;
        public Sprite laboratoryBackground;
        public Sprite reactorBackground;
        public Sprite menuPortrait;

        internal Sprite Background(int theme) => theme switch
        {
            0 => stationBackground,
            1 => laboratoryBackground,
            _ => reactorBackground
        };

        internal Sprite Landmark(int theme) => theme switch
        {
            0 => stationLandmark,
            1 => laboratoryLandmark,
            _ => reactorLandmark
        };
    }
}
