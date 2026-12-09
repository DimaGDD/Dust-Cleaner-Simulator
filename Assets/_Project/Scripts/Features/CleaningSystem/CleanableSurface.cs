using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Game.Features.CleaningSystem
{
    public class CleanableSurface : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int _maskResolution = 1024;

        private RenderTexture _maskRT;
        private Material _material;
        private Texture2D _circleBrushTex;
        private Texture2D _rectBrushTex;

        private void Start()
        {
            _material = GetComponent<Renderer>().material;

            _maskRT = new RenderTexture(_maskResolution, _maskResolution, 0, GraphicsFormat.R8_UNorm);
            _maskRT.Create();

            RenderTexture.active = _maskRT;
            GL.Clear(true, true, Color.black); 
            RenderTexture.active = null;

            _material.SetTexture("_Mask", _maskRT);

            _circleBrushTex = CreateCircleBrush(64);
            _rectBrushTex = CreateSquareBrush(64);
        }

        public void Clean(Vector2 uv, float brushWidth, float brushHeight, float strength, BrushShape shape, float angle)
        {
            RenderTexture.active = _maskRT;
            GL.PushMatrix();

            GL.LoadPixelMatrix(0, _maskResolution, _maskResolution, 0);

            float px = uv.x * _maskResolution;
            float py = (1f - uv.y) * _maskResolution;

            float width = brushWidth * _maskResolution;
            float height = brushHeight * _maskResolution;

            Texture2D brushToUse = (shape == BrushShape.Circle) ? _circleBrushTex : _rectBrushTex;

            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(px, py, 0),
                Quaternion.Euler(0, 0, angle),
                Vector3.one
            );
            GL.MultMatrix(matrix);

            Graphics.DrawTexture(
                new Rect(-width / 2, -height / 2, width, height),
                brushToUse,
                new Rect(0, 0, 1, 1),
                0, 0, 0, 0,
                new Color(1f, 1f, 1f, strength)
            );

            GL.PopMatrix();
            RenderTexture.active = null;
        }

        private Texture2D CreateCircleBrush(int size)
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
                    float t = dist / radius;
                    float alpha = 1f - Mathf.SmoothStep(0.8f, 1f, t);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }

        private Texture2D CreateSquareBrush(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[size * size];
            float feather = size * 0.2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float edgeX = Mathf.Min(x, size - 1 - x);
                    float edgeY = Mathf.Min(y, size - 1 - y);
                    float minEdgeDist = Mathf.Min(edgeX, edgeY);

                    float alpha = Mathf.Clamp01(minEdgeDist / feather);
                    alpha = Mathf.SmoothStep(0f, 1f, alpha);

                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }

        void OnDestroy()
        {
            if (_maskRT != null) { _maskRT.Release(); Destroy(_maskRT); }
            if (_circleBrushTex != null) Destroy(_circleBrushTex);
            if (_rectBrushTex != null) Destroy(_rectBrushTex);
        }
    }
}