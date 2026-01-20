using System;
using _Game.Scripts.Grid;
using _Game.Scripts.Services;
using UnityEngine;

namespace _Game.Scripts.Gameplay
{
    public class GameBootstrapper : MonoBehaviour
    {
        private void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            Debug.Log($"[GameBootstrapper] Initializing Game...]");
            
            var gridController = ServiceLocator.Get<GridController>();
            var inputController = ServiceLocator.Get<InputController>();
            
            gridController.Initialize();
            inputController.Initialize();
        }
    }
}