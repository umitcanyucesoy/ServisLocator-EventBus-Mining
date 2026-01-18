using UnityEngine;

namespace _Game.Scripts.Grid
{
    [CreateAssetMenu(fileName = "NewGridData", menuName = "Game/Grid Data")]
    public class GridData : ScriptableObject
    {
        [Header("Grid Settings")]
        public int width = 5;
        public int height = 5;
        public float cellSize = 1.1f;

        [Header("Assets")] 
        public GameObject cellPrefab;
    }
}