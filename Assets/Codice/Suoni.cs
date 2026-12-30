using System.Collections.Generic; using UnityEngine;
namespace Nove {
public class Suoni { // effetti e pubblico
  readonly AudioSource[] S; readonly AudioSource folla; int i; readonly Dictionary<string, AudioClip> C = new Dictionary<string, AudioClip>(); public bool on = true; float liv;
  public Suoni(GameObject g) { S = new AudioSource[8]; for (int k = 0; k < 8; k++) { S[k] = g.AddComponent<AudioSource>(); S[k].playOnAwake = false; } folla = g.AddComponent<AudioSource>(); folla.clip = Resources.Load<AudioClip>("Suoni/pubblico"); folla.loop = true; folla.volume = 0; folla.Play(); }
  public void Via(string n, float v = 1, float tono = 1) { if (!on) return; if (!C.TryGetValue(n, out var c)) c = C[n] = Resources.Load<AudioClip>("Suoni/" + n); var s = S[i++ % 8]; s.clip = c; s.volume = Mathf.Clamp01(v); s.pitch = tono * Random.Range(.96f, 1.04f); s.Play(); }
  public void Pubblico(float v, float dt) { liv += ((on ? v : 0) - liv) * (1 - Mathf.Exp(-dt * 3)); folla.volume = liv; folla.pitch = .97f + liv * .10f; }
  public void Evento(Evento e, bool demo) { float k = Mathf.Clamp01(e.sp / 27); switch (e.tipo) { case "battuta": case "colpo": Via("schiacciata", .35f + .65f * k, .9f + .2f * k); break; case "tocco": Via(e.k == "set" ? "palleggio" : "bagher", .8f); break; case "muro": Via("muro"); break; case "terra": Via("terra", .3f + .7f * k); break; case "rete": Via("rete"); break; case "striscia": Via("striscia", .7f); break; case "tuffo": case "salto": Via("scarpa" + Random.Range(0, 3)); break; case "pronti": if (!demo) Via("fischio", .5f); break; case "punto": if (!demo) Via("fischio", .6f); Via("boato", e.w == 0 ? 1 : .4f); break; case "salvata": Via("boato", .35f, 1.1f); break; case "giudizio": if (e.u >= .8f) Via("perfetto", .5f); break; case "set": case "fine": Via("fischio_lungo", .7f); break; } }
}
}
