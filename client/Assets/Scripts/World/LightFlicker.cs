using System.Reflection;
using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Subtly varies a Light2D's intensity around a base value using Perlin
    /// noise. Reflection-based access to Light2D so this script compiles
    /// without a hard URP dependency. Attach to a GameObject that has a
    /// Light2D component; sets up automatically in Awake.
    /// </summary>
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField] private float _baseIntensity = 1.0f;
        [SerializeField] private float _flickerAmplitude = 0.18f;
        [SerializeField] private float _flickerSpeed = 2.0f;

        private Component _light2D;
        private FieldInfo _intensityField;
        private float _seed;

        public void Configure(float baseIntensity, float amplitude, float speed)
        {
            _baseIntensity = baseIntensity;
            _flickerAmplitude = amplitude;
            _flickerSpeed = speed;
        }

        private void Awake()
        {
            _seed = Random.value * 100f;
            System.Type light2DType = ResolveType("UnityEngine.Rendering.Universal.Light2D");
            if (light2DType == null) return;

            _light2D = GetComponent(light2DType);
            if (_light2D == null) return;

            _intensityField = light2DType.GetField("m_Intensity",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        }

        private void Update()
        {
            if (_intensityField == null || _light2D == null) return;

            float noise = Mathf.PerlinNoise(_seed + Time.time * _flickerSpeed, 0f);
            float t = (noise - 0.5f) * 2f;
            float intensity = _baseIntensity + t * _flickerAmplitude;
            _intensityField.SetValue(_light2D, intensity);
        }

        private static System.Type ResolveType(string fullName)
        {
            foreach (Assembly asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                System.Type t = asm.GetType(fullName);
                if (t != null) return t;
            }
            return null;
        }
    }
}
