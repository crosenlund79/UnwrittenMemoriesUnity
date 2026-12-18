using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    /// Sunday: her birthday, the house full of warmth and the garden full of voices, none of them with a name.
    /// Draft A the first time. Once Claire has begun to notice contradictions (stage 2), the afternoon has been revised: draft B.
    /// At the bottom of the garden the lawn stops in a straight line and there is only white, because nothing has been written there.
    public class SundayMemory : MonoBehaviour
    {
        public GameObject draftA, draftB; public Transform voices, returnTo; public Transform[] words; public float edgeZ = 20; public Transform cake;
        static int showcaseVisits; bool white, warned; Vector3[] home; float[] phase;
        public bool B { get; private set; }

        void Awake()
        {
            B = Story.Active ? Story.Stage >= 2 : showcaseVisits++ % 2 == 1; if (draftA) draftA.SetActive(!B); if (draftB) draftB.SetActive(B);
            home = new Vector3[words.Length]; phase = new float[words.Length]; for (int i = 0; i < words.Length; i++) { home[i] = words[i].position; phase[i] = Random.value * 10; }
        }
        IEnumerator Start()
        {
            while (!PlayerController.I || PlayerController.I.Locked) yield return null; yield return new WaitForSeconds(2.6f);
            if (Story.Once(B ? "sunday_b" : "sunday_a")) Sound.I.Speak(B ? "vo_u2_sunday_changed" : "vo_u2_sunday_home", B ? "This isn't how it was. ...Is it?" : "Sunday. It always smelled like this on Sundays.");
            // they call from the garden, from just behind the hedge, never where she can see them. In draft B there is only one of them, and she is not sure of the name.
            yield return new WaitForSeconds(9); int k = 0;
            while (true)
            {
                if (!white && voices)
                {
                    if (B) { if (k == 0) Sound.I.Play("vo_mum_clara", voices.position); else Sound.I.Play("party_murmur", voices.position, .45f); }
                    else Sound.I.Play(k % 3 == 2 ? "party_murmur" : k % 2 == 0 ? "vo_mum_outside" : "vo_dad_candles", voices.position);
                    k++;
                }
                yield return new WaitForSeconds(Random.Range(B ? 34f : 22f, B ? 55f : 38f));
            }
        }
        void Update()
        {
            for (int i = 0; i < words.Length; i++) { float t = Time.time * .12f + phase[i]; words[i].position = home[i] + new Vector3(Mathf.Sin(t) * .5f, Mathf.Sin(t * 1.7f) * .18f, Mathf.Cos(t * .8f) * .3f); }
            var pc = PlayerController.I; if (!pc || white) return; float z = pc.transform.position.z;
            if (!warned && z > edgeZ - 2.2f) { warned = true; if (Story.Once("line_edge")) Sound.I.Speak("vo_u2_edge", "It just... stops. There's nothing there."); }
            if (z > edgeZ + 1.4f) StartCoroutine(Whiteout());
        }
        /// She walks into the white and it gives her back to the garden. Nothing happens to her; nothing can, there.
        IEnumerator Whiteout()
        {
            white = true; var pc = PlayerController.I; pc.Locked = true; Sound.I.Play("void_whiteout", pc.cam.transform.position); Sound.I.Duck(SoundGroup.Ambience, .2f, 2.5f);
            yield return Game.I.UI.White(1, 1.6f); yield return new WaitForSeconds(1.2f); pc.Place(returnTo); yield return new WaitForSeconds(.4f); Sound.I.Duck(SoundGroup.Ambience, 1, 3); yield return Game.I.UI.White(0, 2.2f); pc.Locked = false; white = false; warned = false;
        }
    }
}
