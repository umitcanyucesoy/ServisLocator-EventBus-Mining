using System;
using _Game.Scripts.Event;
using _Game.Scripts.Grid;
using _Game.Scripts.Services;
using UnityEngine;

namespace _Game.Scripts.Gameplay
{
    public class InputController : GameService<InputController>
    {
        private Camera _camera;
        
        public override void Initialize()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
                HandleInput();
        }

        private void HandleInput()
        {
            if (!_camera) return;

            var ray = _camera.ScreenPointToRay(Input.mousePosition);
            Debug.DrawRay(ray.origin, ray.direction * 100, Color.red);

            if (Physics.Raycast(ray, out var hit))
            {
                var clickedCell = hit.transform.GetComponentInParent<GridCell>();
                if (clickedCell)
                    EventBus.Fire(new GameEvents.CellClickedEvent { Cell = clickedCell });
            }
        }
    }
}