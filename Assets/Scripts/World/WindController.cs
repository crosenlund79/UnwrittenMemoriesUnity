using UnityEngine;

namespace UnwrittenMemories
{
    [ExecuteAlways]
    public class WindController : MonoBehaviour
    {
        public Vector2 direction = new(.8f, .6f); public float gustSpeed = 1, strength = 1, snow = 1;
        void Update() { var d = direction.normalized; Shader.SetGlobalVector("_UMWind", new Vector4(d.x, gustSpeed, d.y, strength)); Shader.SetGlobalFloat("_UMSnow", snow); }
    }
}
