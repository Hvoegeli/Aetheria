using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Replacement for WalkAnimator when the character is a single pixel-art
    /// sprite (not a multi-part rig). When the player moves, bobs the sprite
    /// slightly and flips horizontally based on movement direction. Smoke-test
    /// only — replace with proper sprite-swap walk-cycle when contractor sprite
    /// sheets land (4 frames × 4 directions × 1 idle, etc.).
    /// </summary>
    public class PixelCharacterBob : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private Transform _spriteRoot;
        [SerializeField] private float _bobSpeed = 8f;
        [SerializeField] private float _bobAmplitude = 0.06f;

        private float _phase;
        private Vector3 _baseLocalPos;

        public void Wire(PlayerController player, Transform spriteRoot)
        {
            _player = player;
            _spriteRoot = spriteRoot;
            if (_spriteRoot != null) _baseLocalPos = _spriteRoot.localPosition;
        }

        private void Awake()
        {
            if (_spriteRoot != null) _baseLocalPos = _spriteRoot.localPosition;
        }

        private void Update()
        {
            if (_player == null || _spriteRoot == null) return;

            if (_player.IsMoving)
            {
                _phase += Time.deltaTime * _bobSpeed;
                float bob = Mathf.Abs(Mathf.Sin(_phase)) * _bobAmplitude;
                _spriteRoot.localPosition = _baseLocalPos + new Vector3(0f, bob, 0f);

                if (Mathf.Abs(_player.InputAxis.x) > 0.01f)
                {
                    Vector3 scale = _spriteRoot.localScale;
                    scale.x = Mathf.Abs(scale.x) * (_player.InputAxis.x > 0f ? 1f : -1f);
                    _spriteRoot.localScale = scale;
                }
            }
            else
            {
                _phase = 0f;
                _spriteRoot.localPosition = _baseLocalPos;
            }
        }
    }
}
