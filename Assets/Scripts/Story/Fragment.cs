using UnityEngine;

namespace UnwrittenMemories
{
    /// A page, the author's notes, a photograph or a card: read it, and it joins what Claire knows.
    public class Fragment : Interactable
    {
        public string id; [Tooltip("Picked up and kept (pages), or left where it is (a photograph on the wall).")] public bool take = true;
        public override bool Available => enabled && Chapter.Of(id) != null;
        void Start() { if (take && Story.Active && Story.Has(id)) gameObject.SetActive(false); }
        public override void Use()
        {
            var f = Chapter.Of(id); if (f == null) return; Sound.I.Play(f.kind == PaperKind.Photo ? "photo_take" : "paper", transform.position);
            Game.I.UI.ShowPaper(f, () => { Story.Collect(f); if (take) gameObject.SetActive(false); });
        }
    }

}
