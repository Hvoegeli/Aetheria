using UnityEngine;

namespace Aetheria.World
{
    /// <summary>
    /// Coordinate helpers for "fake isometric" — flat 2D rendering with sprites
    /// painted to look isometric. Sized for dankey44's Miniature World pack
    /// (32×32 px tile sprites at 32 PPU = 1×1 world-unit bounding box, with a
    /// visible 2:1 iso diamond inside). Adjacent tiles tessellate at half-step
    /// offsets.
    /// </summary>
    public static class IsometricGrid
    {
        public const float TileWorldWidth = 1f;
        public const float TileWorldHeight = 0.5f;

        public static Vector3 TileToWorld(float tx, float ty, float z = 0f)
        {
            float wx = (tx - ty) * (TileWorldWidth * 0.5f);
            float wy = (tx + ty) * (TileWorldHeight * 0.5f);
            return new Vector3(wx, wy, z);
        }

        public static Vector2 WorldToTile(Vector2 world)
        {
            float tx = (world.x / (TileWorldWidth * 0.5f) + world.y / (TileWorldHeight * 0.5f)) * 0.5f;
            float ty = (world.y / (TileWorldHeight * 0.5f) - world.x / (TileWorldWidth * 0.5f)) * 0.5f;
            return new Vector2(tx, ty);
        }
    }
}
