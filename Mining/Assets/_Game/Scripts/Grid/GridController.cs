using System.Collections.Generic;
using _Game.Scripts.Event;
using _Game.Scripts.Services;
using DG.Tweening;
using UnityEngine;

namespace _Game.Scripts.Grid
{
    public class GridController : GameService<GridController>
    {
        [Header("Configuration")] 
        [SerializeField] private GridData gridData;
        [SerializeField] private Transform container;

        private readonly List<List<GridCell>> _rows = new();
        private int _targetBottomY;
        private int _generatedMaxY;
        private bool _isShifting;
        
        public override void Initialize()
        {
            GenerateGrid();
            EventBus.Subscribe<GameEvents.CellClickedEvent>(OnCellClicked);
        }

        protected override void OnDestroyed()
        {
            EventBus.Unsubscribe<GameEvents.CellClickedEvent>(OnCellClicked);
        }

        private void GenerateGrid()
        {
            ClearGrid();

            // Veri kontrolü
            if (gridData.definitions == null || gridData.definitions.Count == 0)
            {
                Debug.LogError("GridData içinde 'Definitions' listesi boş! Lütfen taş tiplerini ekle.");
                return;
            }

            var initialRowCount = gridData.visibleRows + 1;
            for (int y = 0; y < initialRowCount; y++)
                CreateRow(y);

            _targetBottomY = gridData.visibleRows - 1;
        }

        private void CreateRow(int yIndex)
        {
            List<GridCell> newRow = new();

            for (int x = 0; x < gridData.width; x++)
            {
                Vector3 position = new Vector3(x * gridData.cellSize, 0, -yIndex * gridData.cellSize);
                
                var cellObj = Instantiate(gridData.cellPrefab, position, Quaternion.identity, container);
                cellObj.transform.localPosition = position;

                GridCell cell = cellObj.GetComponent<GridCell>();
                if (cell)
                {
                    // --- RASTGELE TİP SEÇİMİ ---
                    var randomDef = GetRandomDefinition();
                    
                    // Hücreyi hem koordinat hem tip ile kuruyoruz
                    cell.Configure(x, yIndex, randomDef);
                    
                    newRow.Add(cell);
                }
            }
            
            _rows.Add(newRow);
            _generatedMaxY = yIndex;
        }
        
        // İleride burayı olasılık hesaplarıyla geliştireceğiz (Şimdilik full random)
        private CellDefinition GetRandomDefinition()
        {
            int index = Random.Range(0, gridData.definitions.Count);
            return gridData.definitions[index];
        }
        
        private void OnCellClicked(GameEvents.CellClickedEvent eventData)
        {
            if (_isShifting) return;
            
            GridCell cell = eventData.Cell;
            
            // --- YENİ MANTIK ---
            // Hücreye vuruyoruz, eğer ölürse (true dönerse) işlemleri yapıyoruz.
            bool isDestroyed = cell.TakeHit();
            
            if (isDestroyed)
            {
                cell.gameObject.SetActive(false); // Veya partikül efekti + destroy
                
                if (cell.y == _targetBottomY)
                {
                    ShiftGridUp();
                }
            }
        }
        
        // ... (ShiftGridUp, CleanupTopRow ve ClearGrid kodları AYNEN kalacak) ...
        private void ShiftGridUp()
        {
             _isShifting = true;
            _targetBottomY++;

            float newZ = container.position.z + gridData.cellSize;
            
            container.DOMoveZ(newZ, gridData.scrollDuration)
                .SetEase(Ease.OutCubic)
                .OnComplete(() => 
                {
                    _isShifting = false;
                    CleanupTopRow();
                });

            CreateRow(_generatedMaxY + 1);
        }

        private void CleanupTopRow()
        {
            if (_rows.Count > gridData.visibleRows + 2)
            {
                List<GridCell> oldRow = _rows[0];
                foreach (var cell in oldRow) if(cell != null) Destroy(cell.gameObject);
                _rows.RemoveAt(0);
            }
        }

        private void ClearGrid()
        {
            _rows.Clear();
            _targetBottomY = 0;
            _generatedMaxY = 0;
            _isShifting = false;
            if(container) container.position = Vector3.zero;

            foreach (Transform child in container) Destroy(child.gameObject);
        }
    }
}