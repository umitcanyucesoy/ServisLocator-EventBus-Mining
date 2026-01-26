using _Game.Scripts.Services;
using UnityEngine;
using UnityEngine.UI;

namespace _Game.Scripts.Grid
{
    public class SkillButton : MonoBehaviour
    {
        [SerializeField] private SkillType skillType; 
        
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(OnClicked);
        }

        private void OnClicked()
        {
            var gridController = ServiceLocator.Get<GridController>();
            if (gridController != null)
            {
                gridController.ActivateSkill(skillType);
            }
        }
    }
}