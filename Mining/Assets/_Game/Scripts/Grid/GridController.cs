using _Game.Scripts.Services;
using UnityEngine;

namespace _Game.Scripts.Grid
{
    public class GridController : GameService<GridController>
    {
        [Header("Configuration")] 
        [SerializeField] private GridData gridData;
        [SerializeField] private Transform container;

        private GridCell[,] _gridCells;
        
        public override void Initialize()
        {
            GenerateGrid();
        }

        private void GenerateGrid()
        {
            ClearGrid();
            _gridCells = new GridCell[gridData.width,  gridData.height];

            for (int x = 0; x < gridData.width; x++)
            {
                for (int y = 0; y < gridData.height; y++)
                {
                    CreateCell(x, y);
                }
            }
        }

        private void CreateCell(int x, int y)
        {
            var position = new Vector3(x * gridData.cellSize, 0, y * gridData.cellSize);
            var cellObj = Instantiate(gridData.cellPrefab, position, Quaternion.identity, container);
            GridCell cell = cellObj.GetComponent<GridCell>();

            if (cell)
            {
                cell.Setup(x,y);
                _gridCells[x, y] = cell;
            }
        }

        private void ClearGrid()
        {
            foreach (Transform child in container)
            {
                Destroy(child.gameObject);
            }
        }
    }
}