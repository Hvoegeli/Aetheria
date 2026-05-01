using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Procedural walk-cycle animator for the placeholder humanoid character.
    /// Reads PlayerController.IsMoving and InputAxis to animate child limb
    /// transforms (arms swing, legs swing, body bobs, character flips left/right).
    /// Replace with proper Animator + AnimationClips when contractor sprite
    /// sheets land. Smoke-test only.
    /// </summary>
    public class WalkAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private Transform _bodyRoot;
        [SerializeField] private Transform _armLeft;
        [SerializeField] private Transform _armRight;
        [SerializeField] private Transform _legLeft;
        [SerializeField] private Transform _legRight;

        [SerializeField] private float _walkCycleSpeed = 6f;
        [SerializeField] private float _limbSwingDegrees = 35f;
        [SerializeField] private float _bodyBobAmplitude = 0.05f;

        private float _phase;
        private Vector3 _bodyBaseLocalPos;

        public void Wire(PlayerController player, Transform bodyRoot, Transform armLeft, Transform armRight, Transform legLeft, Transform legRight)
        {
            _player = player;
            _bodyRoot = bodyRoot;
            _armLeft = armLeft;
            _armRight = armRight;
            _legLeft = legLeft;
            _legRight = legRight;
            if (_bodyRoot != null) _bodyBaseLocalPos = _bodyRoot.localPosition;
        }

        private void Awake()
        {
            if (_bodyRoot != null) _bodyBaseLocalPos = _bodyRoot.localPosition;
        }

        private void Update()
        {
            if (_player == null) return;

            bool moving = _player.IsMoving;

            if (moving)
            {
                _phase += Time.deltaTime * _walkCycleSpeed;

                if (Mathf.Abs(_player.InputAxis.x) > 0.01f)
                {
                    float facing = _player.InputAxis.x > 0f ? 1f : -1f;
                    Vector3 scale = transform.localScale;
                    scale.x = Mathf.Abs(scale.x) * facing;
                    transform.localScale = scale;
                }

                float swing = Mathf.Sin(_phase) * _limbSwingDegrees;
                if (_armLeft != null) _armLeft.localRotation = Quaternion.Euler(0, 0, swing);
                if (_armRight != null) _armRight.localRotation = Quaternion.Euler(0, 0, -swing);
                if (_legLeft != null) _legLeft.localRotation = Quaternion.Euler(0, 0, -swing * 0.8f);
                if (_legRight != null) _legRight.localRotation = Quaternion.Euler(0, 0, swing * 0.8f);

                if (_bodyRoot != null)
                {
                    float bob = Mathf.Abs(Mathf.Sin(_phase * 2f)) * _bodyBobAmplitude;
                    _bodyRoot.localPosition = _bodyBaseLocalPos + new Vector3(0, bob, 0);
                }
            }
            else
            {
                _phase = 0f;
                if (_armLeft != null) _armLeft.localRotation = Quaternion.identity;
                if (_armRight != null) _armRight.localRotation = Quaternion.identity;
                if (_legLeft != null) _legLeft.localRotation = Quaternion.identity;
                if (_legRight != null) _legRight.localRotation = Quaternion.identity;
                if (_bodyRoot != null) _bodyRoot.localPosition = _bodyBaseLocalPos;
            }
        }
    }
}
