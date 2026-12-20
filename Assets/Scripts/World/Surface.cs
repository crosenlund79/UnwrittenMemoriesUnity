using UnityEngine;

namespace UnwrittenMemories
{
    public enum SurfaceKind { Wood, Snow, Pebble, Rug, Grit, Tile, Stair }

    /// What a collider sounds like underfoot. Terrain switches to pebbles along the waterline.
    public class Surface : MonoBehaviour
    {
        public SurfaceKind kind;
        public float pebblesBelow = -1000;
        public SurfaceKind At(Vector3 p) => p.y < pebblesBelow ? SurfaceKind.Pebble : kind;
    }
}
