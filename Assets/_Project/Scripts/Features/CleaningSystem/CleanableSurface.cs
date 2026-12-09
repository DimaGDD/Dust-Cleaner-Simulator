using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Game.Features.CleaningSystem
{
    public class CleanableSurface : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int _maskResolution = 1024;
        [SerializeField] private float _brushSize = 0.1f; 

        private RenderTexture _maskRT;
        private Material _material;
        private Texture2D _brushTex;

        private void Start()
        {
            _material = GetComponent<Renderer>().material;

            _maskRT = new RenderTexture(_maskResolution, _maskResolution, 0, GraphicsFormat.R8_UNorm);
            _maskRT.Create();

            RenderTexture.active = _maskRT;
            GL.Clear(true, true, Color.black); 
            RenderTexture.active = null;

            _material.SetTexture("_Mask", _maskRT);

            _brushTex = CreateSoftBrush(64);
        }

        public void Clean(Vector2 uv)
        {
            RenderTexture.active = _maskRT;
            GL.PushMatrix();
            GL.LoadPixelMatrix(0, _maskResolution, _maskResolution, 0);

            float px = uv.x * _maskResolution;
            float py = (1f - uv.y) * _maskResolution;
            float size = _brushSize * _maskResolution;

            Graphics.DrawTexture(new Rect(px - size / 2, py - size / 2, size, size), _brushTex);

            GL.PopMatrix();
            RenderTexture.active = null;
        }

        private Texture2D CreateSoftBrush(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[size * size];
            Vector2 center = new Vector2(size / 2f, size / 2f);
            float radius = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01(1f - (dist / radius));
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        void OnDestroy()
        {
            if (_maskRT != null) { _maskRT.Release(); Destroy(_maskRT); }
            if (_brushTex != null) Destroy(_brushTex);
        }
    }
}