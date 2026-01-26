using System.Collections.Generic;
using System.Linq;
using _Game.Scripts.Event;
using _Game.Scripts.Services;
using DG.Tweening;
using UnityEngine;

namespace _Game.Scripts.Grid
{
    public enum SkillType
    {
        None,
        ColumnBomb, 
        AreaBomb   
    }
    
    public class GridController : GameService<GridController>
    {
        [Header("Configuration")] 
        [SerializeField] private GridData gridData;
        [SerializeField] private Transform container;

        private readonly List<List<GridCell>> _rows = new();
        private SkillType _activeSkill = SkillType.None;
        
        private int _targetBottomY;
        private int _generatedMaxY;
        private bool _isShifting;
        private int _remainingMoves;
        private int _currentScore = 0;
        
        public override void Initialize()
        {
            _remainingMoves = gridData.maxMoves;
            
            GenerateGrid();
            EventBus.Subscribe<GameEvents.CellClickedEvent>(OnCellClicked);
            EventBus.Fire(new GameEvents.MovesChangedEvent { RemainingMoves = _remainingMoves });
        }

        protected override void OnDestroyed()
        {
            EventBus.Unsubscribe<GameEvents.CellClickedEvent>(OnCellClicked);
        }

        private void GenerateGrid()
        {
            ClearGrid();

            if (gridData.definitions == null || gridData.definitions.Count == 0)
            {
                return;
            }

            var initialRowCount = gridData.visibleRows + 1;
            for (int y = 0; y < initialRowCount; y++)
                CreateRow(y);

            _targetBottomY = gridData.visibleRows - 1;
        }
        
        public void ActivateSkill(SkillType skillType)
        {
            _activeSkill = skillType;
        }

        private void OnCellClicked(GameEvents.CellClickedEvent eventData)
        {
            if (_remainingMoves <= 0)
            {
                Debug.Log("Hakkınız bitti!");
                return;
            }

            if (_activeSkill != SkillType.None)
            {
                UseMove();
                ExecuteSkill(eventData.Cell);
                return;
            }

            if (_isShifting) return;

            GridCell cell = eventData.Cell;

            if (cell.CurrentDef.isClickable)
            {
                UseMove();
            }

            CellType explodedType = cell.CurrentDef.type; 
            bool hadGem = cell.HasGem; 

            bool isDestroyed = cell.TakeHit();

            if (isDestroyed)
            {
                if (hadGem)
                {
                    int scoreToAdd = gridData.gemScoreValue;
                    _currentScore += scoreToAdd;
            
                    EventBus.Fire(new GameEvents.ScoreChangedEvent 
                    { 
                        AddedScore = scoreToAdd,
                        TotalScore = _currentScore
                    });
                }

                CheckAndUnlockNeighbors(cell.x, cell.y, explodedType);
                cell.gameObject.SetActive(false); 

                if (cell.y == _targetBottomY)
                {
                    ShiftGridUp();
                }
            }
        }
        
        private void UseMove()
        {
            _remainingMoves--;
            EventBus.Fire(new GameEvents.MovesChangedEvent { RemainingMoves = _remainingMoves });

            if (_remainingMoves <= 0)
            {
                Debug.Log("OYUN BİTTİ - Hamleler tükendi.");
            }
        }
        
        private void ExecuteColumnExplosion(GridCell targetCell)
        {
            int targetX = targetCell.x;

            foreach (var row in _rows)
            {
                if (row.Count > 0 && row[0].y > _targetBottomY) continue;

                if (targetX >= 0 && targetX < row.Count)
                {
                    var cell = row[targetX];
                    if (cell && cell.gameObject.activeSelf)
                    {
                        cell.gameObject.SetActive(false);
                    }
                }
            }

            var bottomRow = _rows.FirstOrDefault(r => r.Count > 0 && r[0].y == _targetBottomY);

            if (bottomRow != null)
            {
                int[] sides = { targetX - 1, targetX + 1 };
                foreach (var x in sides)
                {
                    if (x >= 0 && x < bottomRow.Count)
                    {
                        var cell = bottomRow[x];
                        if (cell && cell.gameObject.activeSelf)
                        {
                            cell.gameObject.SetActive(false);
                        }
                    }
                }
            }
        }

        private void ExecuteAreaExplosion(GridCell centerCell)
        {
            int cX = centerCell.x;
            int cY = centerCell.y;

            Vector2Int[] offsets = 
            {
                Vector2Int.zero, 
                
                new Vector2Int(0, -1), new Vector2Int(0, -2),
                new Vector2Int(0, 1),  new Vector2Int(0, 2),
                new Vector2Int(-1, 0), new Vector2Int(-2, 0),
                new Vector2Int(1, 0),  new Vector2Int(2, 0),
                
                new Vector2Int(-1, -1),
                new Vector2Int(1, -1),
                new Vector2Int(-1, 1),
                new Vector2Int(1, 1)
            };

            foreach (var offset in offsets)
            {
                int targetX = cX + offset.x;
                int targetY = cY + offset.y;

                GridCell cell = GetCellAt(targetX, targetY);
                
                if (cell != null && cell.gameObject.activeSelf)
                {
                    cell.gameObject.SetActive(false);
                }
            }
        }
        
        private void ExecuteSkill(GridCell targetCell)
        {
            switch (_activeSkill)
            {
                case SkillType.ColumnBomb:
                    ExecuteColumnExplosion(targetCell);
                    break;
                case SkillType.AreaBomb:
                    ExecuteAreaExplosion(targetCell);
                    break;
            }

            _activeSkill = SkillType.None;
            ShiftGridUp(); 
        }

        private void CheckAndUnlockNeighbors(int centerX, int centerY, CellType sourceType)
        {
            Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

            foreach (var dir in directions)
            {
                GridCell neighbor = GetCellAt(centerX + dir.x, centerY + dir.y);

                if (neighbor != null && neighbor.gameObject.activeSelf)
                {
                    CellType neighborType = neighbor.CurrentDef.type;

                    if (sourceType == CellType.Normal) 
                    {
                        if (neighborType == CellType.Locked)
                        {
                            ChangeCellType(neighbor, CellType.Normal);
                        }
                    }
                    else if (sourceType == CellType.Stone)
                    {
                        if (neighborType == CellType.Obsidian)
                        {
                            ChangeCellType(neighbor, CellType.Stone);
                        }
                    }
                }
            }
        }

        private void ChangeCellType(GridCell cell, CellType targetType)
        {
            var targetDef = gridData.definitions.FirstOrDefault(d => d.type == targetType);
            if (targetDef != null)
            {
                cell.SetState(targetDef);
                cell.transform.DOPunchScale(Vector3.one * 0.2f, 0.25f);
            }
        }

        private GridCell GetCellAt(int x, int y)
        {
            var targetRow = _rows.FirstOrDefault(row => row.Count > 0 && row[0].y == y);

            if (targetRow != null && x >= 0 && x < targetRow.Count)
            {
                return targetRow[x];
            }
            return null;
        }

        private void CreateRow(int yIndex)
        {
            List<GridCell> newRow = new();
            for (int x = 0; x < gridData.width; x++)
            {
                Vector3 pos = new Vector3(x * gridData.cellSize - .15f, 0, -yIndex * gridData.cellSize);
                var cellObj = Instantiate(gridData.cellPrefab, pos, Quaternion.identity, container);
                cellObj.transform.localPosition = pos;

                GridCell cell = cellObj.GetComponent<GridCell>();
                if (cell)
                {
                    cell.Configure(x, yIndex, GetRandomDefinition());
                    bool shouldHaveGem = Random.value < gridData.gemSpawnRate;
                    cell.SetGemState(shouldHaveGem);
                    newRow.Add(cell);
                }
            }
            _rows.Add(newRow);
            _generatedMaxY = yIndex;
        }

        private CellDefinition GetRandomDefinition()
        {
            return gridData.definitions[Random.Range(0, gridData.definitions.Count)];
        }

        private void ShiftGridUp()
        {
            _isShifting = true;
            _targetBottomY++;

            float startZ = container.position.z;
            float targetZ = startZ + gridData.cellSize;
            float startX = container.position.x;
    
            float shakeStrength = 0.1f; 
            float shakeFrequency = 10f;

            DOVirtual.Float(0f, 1f, gridData.scrollDuration, (t) => 
                {
                    float easedT = DOVirtual.EasedValue(0, 1, t, Ease.OutCubic);
                    float currentZ = Mathf.Lerp(startZ, targetZ, easedT);

                    float currentX = startX + Mathf.Sin(t * shakeFrequency) * shakeStrength * (1 - t);

                    container.position = new Vector3(currentX, container.position.y, currentZ);
                })
                .OnComplete(() => 
                {
                    container.position = new Vector3(startX, container.position.y, targetZ);
                    _isShifting = false;
                    CleanupTopRow();
                });

            CreateRow(_generatedMaxY + 1);
        }

        private void CleanupTopRow()
        {
            if (_rows.Count > gridData.visibleRows + 2)
            {
                foreach (var cell in _rows[0]) if(cell) Destroy(cell.gameObject);
                _rows.RemoveAt(0);
            }
        }

        private void ClearGrid()
        {
            _rows.Clear();
            _targetBottomY = 0;
            _generatedMaxY = 0;
            _isShifting = false;
            container.position = Vector3.zero;
            foreach (Transform child in container) Destroy(child.gameObject);
        }
    }
}