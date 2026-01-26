using _Game.Scripts.Event;
using _Game.Scripts.Services;
using TMPro;
using UnityEngine;


namespace _Game.Scripts.Gameplay
{
    public class GameUIController : GameService<GameUIController>
    {
        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI movesText;
        [SerializeField] private TextMeshProUGUI gemScoreText;
        
        private int _displayedScore = 0;

        public override void Initialize()
        {
            EventBus.Subscribe<GameEvents.MovesChangedEvent>(OnMovesChanged);
            EventBus.Subscribe<GameEvents.ScoreChangedEvent>(OnScoreChanged);
            
            UpdateScoreText(0);
        }

        protected override void OnDestroyed()
        {
            EventBus.Unsubscribe<GameEvents.MovesChangedEvent>(OnMovesChanged);
            EventBus.Unsubscribe<GameEvents.ScoreChangedEvent>(OnScoreChanged);
        }

        private void OnScoreChanged(GameEvents.ScoreChangedEvent data)
        {
            _displayedScore = data.TotalScore;
            UpdateScoreText(_displayedScore);
        }

        private void UpdateScoreText(int score)
        {
            if (gemScoreText != null)
            {
                gemScoreText.text = score.ToString(); 
            }
        }

        private void OnMovesChanged(GameEvents.MovesChangedEvent data)
        {
            if (movesText != null)
            {
                movesText.text = $"{data.RemainingMoves}/50";
            }
        }
    }
}