using _Game.Scripts.Grid;
using UnityEngine;

namespace _Game.Scripts.Event
{
    public static class GameEvents
    {
        public struct CellClickedEvent : IEvent { public GridCell Cell; }
        public struct MovesChangedEvent : IEvent { public int RemainingMoves; }
        public struct ScoreChangedEvent : IEvent 
        { 
            public int AddedScore; 
            public int TotalScore;
        }
    }
}