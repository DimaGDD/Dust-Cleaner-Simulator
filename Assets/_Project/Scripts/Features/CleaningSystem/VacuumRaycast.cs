using UnityEngine;
using UnityEngine.InputSystem;
using Game.Features.Player;

namespace Game.Features.CleaningSystem
{
    public class VacuumRaycast : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float distance = 10f;
        [SerializeField] private LayerMask surfaceLayer;

        private Camera _mainCamera;

        private PlayerInputHandler _playerInputHandler;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _playerInputHandler = GetComponent<PlayerInputHandler>();
        }

        private void Update()
        {
            if (_playerInputHandler.IsLeftMouseHeld)
            {
                Clean();
            }
        }

        private void Clean()
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            
            if (Physics.Raycast(ray, out RaycastHit hit, distance, surfaceLayer))
            {
                CleanableSurface surface = hit.collider.GetComponent<CleanableSurface>();
                if (surface != null)
                {
                    surface.Clean(hit.textureCoord);
                }
            }
        }
    }
}