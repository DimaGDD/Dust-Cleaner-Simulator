using UnityEngine;
using UnityEngine.InputSystem;
using Game.Features.Player;

namespace Game.Features.CleaningSystem
{
    public class VacuumRaycast : MonoBehaviour
    {
        private PlayerInputHandler _playerInputHandler;
        public float distance = 10f;
        public LayerMask surfaceLayer;

        private void Awake()
        {
            _playerInputHandler = GetComponent<PlayerInputHandler>();
        }

        private void Clean()
        {
            print("qdssa");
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

        private void OnEnable()
        {
            _playerInputHandler.LeftMousePressed += Clean;
        }

        private void OnDisable()
        {
            _playerInputHandler.LeftMousePressed -= Clean;
        }
    }
}