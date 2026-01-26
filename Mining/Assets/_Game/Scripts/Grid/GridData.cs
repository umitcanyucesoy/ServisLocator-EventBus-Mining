using System.Collections.Generic;
using UnityEngine;

namespace _Game.Scripts.Grid
{
    [CreateAssetMenu(fileName = "NewGridData", menuName = "Game/Grid Data")]
    public class GridData : ScriptableObject
    {
        [Header("Grid Dimensions")]
        public int width = 5;
        public int visibleRows = 6;
        
        [Header("Grid Settings")]
        public float cellSize = 1.1f;
        public float scrollDuration = 0.5f;
        public int maxMoves = 50;
        
        [Header("Assets")] 
        public GameObject cellPrefab;
        
        [Header("Cell Types")]
        public List<CellDefinition> definitions;
        
        [Header("Gem Settings")]
        [Range(0f, 1f)] 
        public float gemSpawnRate = 0.2f;
        public int gemScoreValue = 20;
    }
}