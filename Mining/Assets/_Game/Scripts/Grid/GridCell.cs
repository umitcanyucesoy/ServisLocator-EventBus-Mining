using DG.Tweening;
using UnityEngine;

namespace _Game.Scripts.Grid
{
    public class GridCell : MonoBehaviour
    {
        [SerializeField] private GameObject gemVisual;
        public int x { get; private set; }
        public int y { get; private set; }
        public CellDefinition CurrentDef { get; private set; } 
        public bool HasGem { get; private set; }
        
        private int _currentHealth;
        private MeshRenderer _renderer;

        private void Awake()
        {
            _renderer = GetComponentInChildren<MeshRenderer>();
        }

        public void Configure(int cellX, int cellY, CellDefinition definition)
        {
            x = cellX;
            y = cellY;
            name = $"Cell {x},{y}";
            
            SetState(definition);
        }

        public void SetState(CellDefinition newDef)
        {
            CurrentDef = newDef;
            _currentHealth = newDef.maxHealth;

            if (_renderer != null && newDef.material != null)
            {
                _renderer.material = newDef.material;
            }
        }
        
        public void SetGemState(bool isActive)
        {
            HasGem = isActive;
            
            if (gemVisual != null)
            {
                gemVisual.SetActive(isActive);
            }
        }

        public bool TakeHit()
        {
            if (!CurrentDef.isClickable) 
            {
                transform.DOPunchRotation(Vector3.forward * 5f, 0.2f);
                return false; 
            }

            _currentHealth--;
            transform.DOShakeScale(0.15f, 0.3f);

            if (_currentHealth <= 0)
            {
                return true; 
            }
            return false; 
        }
    } 
}
