using UnityEngine;

namespace UnwrittenMemories
{
    /// Two hands on a painted dial.
    public class AnalogClock : MonoBehaviour
    {
        public Transform hour, minute; public float lag;
        void Update() { if (!HouseTime.I) return; float m = HouseTime.I.OfDay + lag; if (minute) minute.localRotation = Quaternion.Euler(0, 0, Mathf.Floor(m * 4) / 4 * 6); if (hour) hour.localRotation = Quaternion.Euler(0, 0, m * .5f); }
    }
}
