using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace SpaceDefender
{
    public sealed class StationHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text livesText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text cellsText;
        [SerializeField] private TMP_Text message;
        [SerializeField] private GameObject result;
        [SerializeField] private TMP_Text resultTitle;
        [SerializeField] private TMP_Text resultDetails;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;
        private float hideMessageAt;

        public void Configure(TMP_Text lives, TMP_Text score, TMP_Text cells, TMP_Text status,
            GameObject panel, TMP_Text title, TMP_Text details, Button restart, Button menu)
        {
            livesText = lives;
            scoreText = score;
            cellsText = cells;
            message = status;
            result = panel;
            resultTitle = title;
            resultDetails = details;
            restartButton = restart;
            menuButton = menu;
        }

        public void BindResultActions(UnityAction restart, UnityAction menu)
        {
            restartButton.onClick.AddListener(restart);
            menuButton.onClick.AddListener(menu);
        }

        // O HUD é atualizado pela fase quando os dados mudam.
        public void SetCounters(int lives, int score, int cells, int required)
        {
            livesText.text = $"VIDAS   {lives}";
            scoreText.text = $"PONTOS   {score:0000}";
            cellsText.text = $"CÉLULAS   {cells}/{required}";
        }

        public void Notify(string content, float seconds = 2.7f)
        {
            message.text = content;
            hideMessageAt = Time.unscaledTime + seconds;
        }

        public void ShowResult(string title, string details)
        {
            message.text = string.Empty;
            resultTitle.text = title;
            resultDetails.text = details;
            result.SetActive(true);
            restartButton.Select();
        }

        private void Update()
        {
            if (message.text.Length > 0 && Time.unscaledTime >= hideMessageAt)
                message.text = string.Empty;
        }
    }
}
