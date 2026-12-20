using System;
using UnityEngine;

namespace UnwrittenMemories
{
    /// An ordinary light switch. It works. Once in a long while, what the light comes back to is not what it left (see SwitchAnomaly).
    public class WallSwitch : Interactable
    {
        public Lamp[] lamps; public Transform rocker; public static event Action<WallSwitch, bool> Flicked;
        void Start() { prompt = "Light"; Tilt(); }
        public bool On => lamps.Length > 0 && lamps[0].Lit;
        public override void Use() { bool on = !On; foreach (var l in lamps) l.Set(on, on); Press(); Flicked?.Invoke(this, on); }
        /// Daniel's hand on the switch. Where Claire's house agrees with his, the lamp follows; where it does not, only the click is real.
        public void Family(bool on, bool agrees = true) { foreach (var l in lamps) l.Set(agrees ? on : l.Lit, on); Press(); }
        void Press() { Sound.I.Play("switch", transform.position); if (On) Sound.I.Play("bulb_on", lamps[0].transform.position, .5f); Tilt(); }
        void Tilt() { if (rocker) rocker.localRotation = Quaternion.Euler(lamps.Length > 0 && lamps[0].FamilyLit ? 8 : -8, 0, 0); }
    }
}
