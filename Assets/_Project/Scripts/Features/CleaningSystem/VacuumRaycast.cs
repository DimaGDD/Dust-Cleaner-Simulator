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

        [Header("Tool Data Test")] // Потом эти параметры будут у самих инструментов
        [Range(0.01f, 0.5f)][SerializeField] private float _brushWidth = 0.1f;
        [Range(0.01f, 0.5f)][SerializeField] private float _brushHeight = 0.2f;
        [Range(0.01f, 1f)] [SerializeField] private float _cleaningPower = 0.5f;
        [SerializeField] private float _toolRPM = 1000f;
        [SerializeField] private BrushShape _toolShape = BrushShape.Circle;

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
            Ray ray = _mainCamera.ScreenPointToRay(mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit, distance, surfaceLayer))
            {
                CleanableSurface surface = hit.collider.GetComponent<CleanableSurface>();

                if (surface != null)
                {
                    float angle = 0f;
                    angle = _mainCamera.transform.eulerAngles.y;

                    surface.Clean(hit.textureCoord, _brushWidth, _brushHeight, _cleaningPower, _toolShape, angle);
                }
            }
        }
    }
}