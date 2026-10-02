using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shared Canvas/CanvasScaler configuration for the code-built runtime UI (SpeechBubbleUI,
/// DialogueNavigationUI, FindObjectPoolIndicatorUI, etc.).
///
/// NOTE: this project does NOT use CanvasScaler's "Scale With Screen Size" + reference-resolution
/// approach — that was tried and reverted. Reference-resolution scaling is only predictable when
/// the reference aspect ratio roughly matches the actual runtime aspect ratio; testing swung
/// between a portrait phone target and a small landscape Editor Game view produced wildly
/// different (and wrong in both directions) results depending on which axis got matched.
///
/// Instead, each UI class computes its own panel dimensions as PERCENTAGES of the actual current
/// <see cref="Screen.width"/>/<see cref="Screen.height"/> at runtime (see SpeechBubbleUI's
/// `*Frac` fields for the pattern) and this class just keeps every canvas at a plain 1:1 pixel
/// scale (Constant Pixel Size, scaleFactor 1) so those percentage-computed pixel values are what
/// actually lands on screen, with no additional (and unpredictable) scaler math layered on top.
/// </summary>
public static class UIScaling
{
    /// <summary>Ensures <paramref name="canvasGO"/> has a plain 1:1 pixel CanvasScaler (no reference-resolution scaling).</summary>
    public static CanvasScaler ConfigureScaler(GameObject canvasGO)
    {
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>() ?? canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor = 1f;
        return scaler;
    }
}
