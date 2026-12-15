using System.Collections.Generic;
using UnityEngine;

namespace UnwrittenMemories
{
    [PreferBinarySerialization] public class ScatterData : ScriptableObject { public List<ScatterField.Layer> layers = new(); }
}
