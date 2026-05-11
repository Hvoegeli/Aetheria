using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Per-frame Y-sort for moving sprites (Player, future moving NPCs).
    /// Sets the SpriteRenderer's sortingOrder based on world Y so sprites
    /// further "north" (higher Y) draw behind sprites further "south" (lower Y).
    /// Static sprites can set sortingOrder once at creation instead of using
    /// this component.
    /// </summary>
    public class YSort : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private float _yOffset = 0f;

        public void Wire(SpriteRenderer renderer, float yOffset = 0f)
        {
            _renderer = renderer;
            _yOffset = yOffset;
        }

        private void LateUpdate()
        {
            if (_renderer == null) return;
            _renderer.sortingOrder = Mathf.RoundToInt(-(transform.position.y + _yOffset) * 100f);
        }
    }
}
