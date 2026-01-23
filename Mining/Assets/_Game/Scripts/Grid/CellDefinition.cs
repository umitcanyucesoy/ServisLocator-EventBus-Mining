using UnityEngine;

namespace _Game.Scripts.Grid
{
    [CreateAssetMenu(fileName = "NewCellDefinition", menuName = "Game/Cell Definition", order = 0)]
    public class CellDefinition : ScriptableObject
    {
        public CellType type;
        public int maxHealth = 1;
        public bool isClickable = true;
        public Material material;
    }
}