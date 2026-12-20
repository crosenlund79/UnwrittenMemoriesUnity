using UnityEngine;

namespace UnwrittenMemories
{
    /// The one hour everyone in the house agrees on. Holiday time: compressed, and adjustable in one place.
    public class HouseTime : MonoBehaviour
    {
        public static HouseTime I { get; private set; }
        [Tooltip("House minutes per real minute.")] public float pace = 10; public float Minutes { get; private set; } = 520;
        /// Stopped by the developer tools.
        public bool Held { get; set; }
        public int Day => Mathf.FloorToInt(Minutes / 1440); public float OfDay => Mathf.Repeat(Minutes, 1440);
        void Awake() { I = this; if (Game.I && Game.I.Mode == PlayMode.Story) Minutes = Game.I.State.minutes; }
        void OnDestroy() { if (I == this) I = null; }
        void Update() { if (Game.I.Mode == PlayMode.Story && !Game.I.Busy && !Held) Minutes += Time.deltaTime / 60 * pace; }
        public void Set(float m) => Minutes = m;
        /// Time that nobody saw pass.
        public void Reach(float ofDay) { float t = Day * 1440 + ofDay; if (t > Minutes) Minutes = t; }
    }
}
