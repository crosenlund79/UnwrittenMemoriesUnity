using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// The character prototype's scene is a copy of the cabin with Claire's body in it. It opens straight into the house, quiet, with nothing of the evening running.
    /// "Return to the menu" leads to the game's ordinary menu, and from there the whole story can be played with the body present.
    [DefaultExecutionOrder(-500)]
    public class ClaireStage : MonoBehaviour
    {
        public static ClaireStage I { get; private set; } public Claire claire; public ClaireView view; public Transform start; static bool been;
        /// Nothing of the story runs: no family, no haunting, no saving.
        public bool Quiet { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Forget() { been = false; I = null; }
        void Awake() { I = this; if (!been) { Game.I.Mode = PlayMode.Story; Game.I.Unsaved = true; } }
        void OnDestroy() { if (I == this) I = null; }
        IEnumerator Start()
        {
            if (been) yield break; been = true; Quiet = true; var p = Game.I.Property; if (Haunt.I) Haunt.I.enabled = false; p.menu.gameObject.SetActive(false); p.player.gameObject.SetActive(true); HouseTime.I.Set(20 * 60); HouseTime.I.Held = true; p.evening.porch.Snap(true); yield return null;
            p.player.Place(start); p.player.Locked = false; GraphicsOptions.I.Apply(); Game.I.UI.ShowGame(); yield return Game.I.UI.Fade(0, 1.2f); Game.I.UI.Title("V   first or third person          F7   Claire's developer panel          T   sit, stand");
        }
        /// From the panel: the family comes home and the house may do as it likes. Still nothing is saved.
        public void Wake() { if (!Quiet) return; Quiet = false; HouseTime.I.Held = false; if (Haunt.I) Haunt.I.enabled = true; Game.I.Property.evening.Select(Evening.Free); }
    }
}
