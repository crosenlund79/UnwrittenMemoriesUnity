using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;

namespace UnwrittenMemories.EditorTools
{
    /// HDRP only strips shaders it knows as its own Lit. Our foliage is always opaque and deferred, so its
    /// forward, transparent and debug passes can never be drawn; leaving them in adds over an hour of compiling.
    class FoliageStripper : IPreprocessShaders
    {
        static readonly HashSet<string> Unused = new() { "Forward", "TransparentBackface", "TransparentDepthPrepass", "TransparentDepthPostpass", "FullScreenDebug", "RayTracingPrepass" };
        public int callbackOrder => 100;
        public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
        {
            if (shader.name == "Unwritten/Foliage" && Unused.Contains(snippet.passName)) data.Clear();
        }
    }
}
