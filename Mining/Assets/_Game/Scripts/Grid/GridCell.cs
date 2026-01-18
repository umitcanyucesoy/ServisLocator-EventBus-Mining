using UnityEngine;

namespace _Game.Scripts.Grid
{
    public class GridCell : MonoBehaviour
    {
        public int x;
        public int y;

        public void Setup(int cellX, int cellY)
        {
            x = cellX;
            y = cellY;
            name = $"{cellX},{cellY}";
        }
    }
}