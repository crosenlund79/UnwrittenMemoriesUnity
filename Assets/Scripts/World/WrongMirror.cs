using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.HighDefinition;

namespace UnwrittenMemories
{
    /// A pane that looks out on another place, live. In the bathroom it is a mirror, and the place is the forest: the same trees, the same fog, the same sky, this minute.
    /// `place` stands where the pane would hang out there. An eye beside the pane is an eye beside the place, so the picture has true depth and parallax. Nobody is reflected.
    /// Point `place` at anything else (the outside of the cabin, for one) and the pane shows that instead.
    public class WrongMirror : MonoBehaviour
    {
        public Renderer glass; public Vector2 size = new(.5f, .7f); [Tooltip("Where the pane looks from; it looks along this transform's -z.")] public Transform place;
        [Tooltip("Pixels across, per quality preset.")] public int[] across = { 256, 384, 512, 640 }; public float reach = 5.5f, depth = 160; [Range(0, 1)] public float silvering = .82f; public string line = "c_mirror";
        Camera eye; RenderTexture picture; MaterialPropertyBlock b; float seen; static readonly int Map = Shader.PropertyToID("_UnlitColorMap"), Tint = Shader.PropertyToID("_UnlitColor");
        public bool Showing => eye && eye.enabled;

        void OnEnable()
        {
            b ??= new(); if (!place) return; var g = new GameObject("through the mirror"); g.transform.SetParent(place, false); eye = g.AddComponent<Camera>(); eye.enabled = false; eye.depth = -20; eye.farClipPlane = depth; var h = g.AddComponent<HDAdditionalCameraData>();
            h.antialiasing = HDAdditionalCameraData.AntialiasingMode.TemporalAntialiasing; h.TAAQuality = HDAdditionalCameraData.TAAQualityLevel.Low; h.volumeAnchorOverride = g.transform; h.allowDynamicResolution = false; h.customRenderingSettings = true;
            // the main view grades and blooms the picture once; doing it here as well is what made the old mirror glow
            foreach (var f in new[] { FrameSettingsField.Tonemapping, FrameSettingsField.ColorGrading, FrameSettingsField.Bloom, FrameSettingsField.Vignette, FrameSettingsField.FilmGrain, FrameSettingsField.DepthOfField, FrameSettingsField.MotionBlur, FrameSettingsField.SSR, FrameSettingsField.SSAO, FrameSettingsField.ContactShadows, FrameSettingsField.Volumetrics, FrameSettingsField.ReprojectionForVolumetrics, FrameSettingsField.ShadowMaps, FrameSettingsField.Decals, FrameSettingsField.SubsurfaceScattering })
            { h.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)f] = true; h.renderingPathCustomFrameSettings.SetEnabled(f, false); }
        }
        void OnDisable() { if (eye) Destroy(eye.gameObject); if (picture) { picture.Release(); Destroy(picture); picture = null; } }
        void Fit()
        {
            int w = across[Mathf.Clamp(GraphicsOptions.I ? GraphicsOptions.I.Data.baseLevel : 2, 0, across.Length - 1)], h = Mathf.RoundToInt(w * size.y / size.x); if (picture && picture.width == w) return; if (picture) { picture.Release(); Destroy(picture); }
            picture = new RenderTexture(w, h, 24, GraphicsFormat.B10G11R11_UFloatPack32) { name = "mirror", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; picture.Create(); eye.targetTexture = picture; glass.GetPropertyBlock(b); b.SetTexture(Map, picture); b.SetColor(Tint, new Color(silvering, silvering, silvering, 1)); glass.SetPropertyBlock(b);
        }
        void LateUpdate()
        {
            var c = Camera.main; if (!c || !eye) { if (eye) eye.enabled = false; return; } Vector3 e = transform.InverseTransformPoint(c.transform.position); bool on = e.z > .02f && e.sqrMagnitude < reach * reach && GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(c), glass.bounds); eye.enabled = on; if (!on) { seen = 0; return; } Fit();
            // the eye out there, and a frustum whose window is exactly the pane
            eye.transform.localPosition = e; eye.transform.localRotation = Quaternion.Euler(0, 180, 0); float n = Mathf.Max(.03f, e.z), hw = size.x / 2, hh = size.y / 2;      // looking along -z: the eye's right is the pane's -x
            eye.nearClipPlane = n; eye.projectionMatrix = Matrix4x4.Frustum(e.x - hw, e.x + hw, -hh - e.y, hh - e.y, n, depth); eye.cullingMatrix = eye.projectionMatrix * eye.worldToCameraMatrix;
            bool looking = e.z < 1.7f && Mathf.Abs(e.x) < .6f && Vector3.Dot(c.transform.forward, (transform.position - c.transform.position).normalized) > .93f; seen = looking ? seen + Time.deltaTime : 0;
            if (seen > 1.1f && Game.I.Mode == PlayMode.Story && Game.I.State.Once("mirror")) { Sound.I.Play("dread_swell", transform.position, .6f); Dialogue.I.Claire(line, 8); }
        }
    }
}
