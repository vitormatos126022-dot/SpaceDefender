using UnityEngine;

namespace SpaceDefender
{
    // Uma fonte contínua toca a trilha e outra mistura os sinais curtos.
    public sealed class StationAudio : MonoBehaviour
    {
        [SerializeField] private AudioSource music;
        [SerializeField] private AudioSource effects;
        [SerializeField] private AudioClip jump, cell, damage, robot, denied, exit, defeat;

        public void Configure(AudioSource track, AudioSource signals, AudioClip launch, AudioClip collect,
            AudioClip injury, AudioClip alert, AudioClip locked, AudioClip open, AudioClip stomp)
        {
            music = track;
            effects = signals;
            jump = launch;
            cell = collect;
            damage = injury;
            robot = alert;
            denied = locked;
            exit = open;
            defeat = stomp;
        }

        private void Start() => music.Play();

        public void Jump() => effects.PlayOneShot(jump, 0.73f);
        public void Collect() => effects.PlayOneShot(cell, 0.9f);
        public void Damage(bool enemy) => effects.PlayOneShot(enemy ? robot : damage);
        public void Denied() => effects.PlayOneShot(denied, 0.7f);
        public void Open() => effects.PlayOneShot(exit);
        public void Defeat() => effects.PlayOneShot(defeat, .88f);
    }
}
