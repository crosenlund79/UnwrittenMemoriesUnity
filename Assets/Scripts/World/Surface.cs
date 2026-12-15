using UnityEngine;

namespace UnwrittenMemories
{
    public enum SurfaceKind { Wood, Forest, Pebble, Rug, Grit, Tile, Lino }

    /// What a collider sounds like underfoot. Terrain switches to pebbles along the waterline.
    public class Surface : MonoBehaviour
    {
        public SurfaceKind kind;
        public float pebblesBelow = -1000;
        public SurfaceKind At(Vector3 p) => p.y < pebblesBelow ? SurfaceKind.Pebble : kind;
    }
}
