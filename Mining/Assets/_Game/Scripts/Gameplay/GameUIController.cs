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

        public override void Initialize()
        {
            EventBus.Subscribe<GameEvents.MovesChangedEvent>(OnMovesChanged);
        }

        protected override void OnDestroy()
        {
            EventBus.Unsubscribe<GameEvents.MovesChangedEvent>(OnMovesChanged);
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