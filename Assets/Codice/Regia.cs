// Resa dell'immagine: luce, contrasto, bagliori, profondita'
using UnityEngine; using UnityEngine.Rendering; using UnityEngine.Rendering.Universal;
namespace Nove {
public static class Regia {
  static Volume vol; public static DepthOfField sfoca;
  public static void Camera(Camera c) {
    c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = new Color(.02f, .03f, .05f); c.nearClipPlane = .1f; c.farClipPlane = 90; c.allowHDR = true; c.allowMSAA = true; var d = c.GetUniversalAdditionalCameraData(); d.renderPostProcessing = true; d.renderShadows = true; d.antialiasing = AntialiasingMode.None; if (vol) return;
    var g = new GameObject("resa"); vol = g.AddComponent<Volume>(); vol.isGlobal = true; var p = ScriptableObject.CreateInstance<VolumeProfile>(); vol.sharedProfile = p; var t = p.Add<Tonemapping>(true); t.mode.Override(TonemappingMode.ACES); var b = p.Add<Bloom>(true); b.threshold.Override(1.05f); b.intensity.Override(.42f); b.scatter.Override(.62f); var a = p.Add<ColorAdjustments>(true); a.postExposure.Override(.38f); a.contrast.Override(6); a.saturation.Override(6); var v = p.Add<Vignette>(true); v.intensity.Override(.20f); v.smoothness.Override(.5f); var s = p.Add<ShadowsMidtonesHighlights>(true); s.shadows.Override(new Vector4(.96f, .99f, 1.06f, .02f)); s.highlights.Override(new Vector4(1.03f, 1.0f, .96f, 0));
  }
}
}
