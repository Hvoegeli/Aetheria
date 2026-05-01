using UnityEngine;

namespace Aetheria.World
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 4.0f;

        private Vector2 _inputAxis;

        public Vector2 InputAxis => _inputAxis;
        public bool IsMoving => _inputAxis.sqrMagnitude > 0.01f;
        public float MoveSpeed => _moveSpeed;

        private void Update()
        {
            _inputAxis.x = Input.GetAxisRaw("Horizontal");
            _inputAxis.y = Input.GetAxisRaw("Vertical");

            if (_inputAxis.sqrMagnitude > 1f)
            {
                _inputAxis.Normalize();
            }

            transform.position += (Vector3)(_inputAxis * _moveSpeed * Time.deltaTime);
        }
    }
}
