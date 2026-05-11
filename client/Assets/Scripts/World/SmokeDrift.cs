using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Drifts a smoke quad upward with a slight horizontal sway, fades out
    /// as it rises, then resets to its origin and starts again. Smoke-test
    /// only; replace with a particle system / proper sprite atlas when art
    /// direction lands.
    /// </summary>
    public class SmokeDrift : MonoBehaviour
    {
        [SerializeField] private float _riseSpeed = 0.35f;
        [SerializeField] private float _swayAmplitude = 0.18f;
        [SerializeField] private float _swaySpeed = 0.6f;
        [SerializeField] private float _maxRise = 1.6f;

        private Vector3 _origin;
        private SpriteRenderer _renderer;
        private Color _baseColor;
        private float _seed;

        private void Awake()
        {
            _origin = transform.position;
            _renderer = GetComponent<SpriteRenderer>();
            if (_renderer != null) _baseColor = _renderer.color;
            _seed = Random.value * 100f;
        }

        private void Update()
        {
            float life = (Time.time + _seed) % (_maxRise / _riseSpeed);
            float rise = life * _riseSpeed;
            float sway = Mathf.Sin((Time.time + _seed) * _swaySpeed) * _swayAmplitude;

            transform.position = _origin + new Vector3(sway, rise, 0f);

            if (_renderer != null)
            {
                float t = rise / _maxRise;
                Color c = _baseColor;
                c.a = _baseColor.a * (1f - t);
                _renderer.color = c;
            }
        }
    }
}
