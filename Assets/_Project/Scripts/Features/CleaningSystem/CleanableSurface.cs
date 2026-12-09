using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Game.Features.CleaningSystem
{
    public class CleanableSurface : MonoBehaviour
    {
        public int maskResolution = 1024;
        public float brushSize = 0.1f; 

        private RenderTexture _maskRT;
        private Material _material;
        private Texture2D _brushTex;

        void Start()
        {
            // 1. Создаем копию материала для этого объекта
            _material = GetComponent<Renderer>().material;

            // 2. Создаем текстуру-маску
            _maskRT = new RenderTexture(maskResolution, maskResolution, 0, GraphicsFormat.R8_UNorm);
            _maskRT.Create();

            // 3. Заливаем ЧЕРНЫМ цветом (0 = полностью грязно)
            RenderTexture.active = _maskRT;
            GL.Clear(true, true, Color.black); 
            RenderTexture.active = null;

            // 4. Передаем в шейдер
            _material.SetTexture("_Mask", _maskRT);

            // 5. Создаем БЕЛУЮ кисть
            _brushTex = CreateSoftBrush(64);
        }

        public void Clean(Vector2 uv)
        {
            RenderTexture.active = _maskRT;
            GL.PushMatrix();
            GL.LoadPixelMatrix(0, maskResolution, maskResolution, 0);

            float px = uv.x * maskResolution;
            float py = (1f - uv.y) * maskResolution;
            float size = brushSize * maskResolution;

            // Рисуем БЕЛЫМ цветом (1 = чисто)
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
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha); // БЕЛЫЙ ЦВЕТ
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