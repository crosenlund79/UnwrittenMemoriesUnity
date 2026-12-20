using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// The cabin's scene: how it is seen from the menu, and how Claire arrives in it.
    public class Property : MonoBehaviour
    {
        public Camera menu; public Transform menuTo; public PlayerController player; public Evening evening;
        Vector3 from; Quaternion face; LoopHandle music, air; float held; bool gliding;

        void Awake() { Game.I.Property = this; from = menu.transform.position; face = menu.transform.rotation; player.gameObject.SetActive(false); menu.gameObject.SetActive(true); }
        IEnumerator Start() { yield return null; if (!Game.I.Busy) { Enter(Game.I.Mode); StartCoroutine(Game.I.UI.Fade(0, 2)); } }   // opened directly in the Editor
        void OnDestroy() { if (Game.I && Game.I.Property == this) Game.I.Property = null; }

        public void Enter(PlayMode mode)
        {
            bool story = mode == PlayMode.Story; menu.gameObject.SetActive(!story); player.gameObject.SetActive(story);
            if (story) evening.Begin(); else { player.Locked = true; evening.porch.Snap(true); air = Sound.I.Loop("menu", Vector3.zero, 6); Game.I.UI.ShowMenu(); }
        }
        void Update()
        {
            if (gliding || !menu.gameObject.activeSelf) return; if (music == null && !Game.I.Busy) music = Sound.I.Loop("theme", Vector3.zero, 2);      // from its first note, when there is something to see
            held += Time.deltaTime; float t = held * .21f;      // hand-held stillness, never a fly-by
            menu.transform.SetPositionAndRotation(from + new Vector3(Mathf.Sin(t) * .05f, Mathf.Sin(t * .7f) * .02f, Mathf.Sin(t * .43f) * .06f), face * Quaternion.Euler(Mathf.Sin(t * .9f) * .16f, Mathf.Sin(t * .6f) * .3f, 0));
        }
        /// New Game, from the menu: the camera goes to the house and the house closes over it.
        public void Arrive() { if (!gliding) StartCoroutine(Glide()); }
        IEnumerator Glide()
        {
            gliding = true; Game.I.UI.ShowCinema(); music?.Stop(7); air?.Stop(6); Vector3 a = menu.transform.position; var r = menu.transform.rotation; bool fading = false; const float s = 9;
            for (float t = 0; t < 1; t += Time.deltaTime / s)
            {
                float e = t * t * (3 - 2 * t); menu.transform.SetPositionAndRotation(Vector3.Lerp(a, menuTo.position, e), Quaternion.Slerp(r, menuTo.rotation, e));
                if (t > .62f && !fading) { fading = true; StartCoroutine(Game.I.UI.Fade(1, 3)); } yield return null;
            }
            yield return new WaitForSeconds(.8f); Game.I.Mode = PlayMode.Story; gliding = false; Enter(PlayMode.Story); yield return new WaitForSeconds(1.5f); yield return Game.I.UI.Fade(0, 3.5f);
        }
    }
}
