using System.Collections;
using UnityEngine;

namespace UnwrittenMemories
{
    public class Drawer : Interactable
    {
        public Vector3 slide = new(0, 0, .28f); public float seconds = .8f; public string cue = "drawer"; bool open, moving; Vector3 home;
        void Awake() { home = transform.localPosition; prompt = "Open"; }
        public override bool Available => enabled && !moving;
        public override void Use() => StartCoroutine(Move());
        IEnumerator Move()
        {
            moving = true; open = !open; Sound.I.Play(cue, transform.position); Vector3 a = transform.localPosition, b = open ? home + slide : home;
            for (float t = 0; t < 1; t += Time.deltaTime / seconds) { transform.localPosition = Vector3.Lerp(a, b, 1 - (1 - t) * (1 - t)); yield return null; }
            transform.localPosition = b; prompt = open ? "Close" : "Open"; moving = false;
        }
    }
}
