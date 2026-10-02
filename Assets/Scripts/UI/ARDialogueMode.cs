using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
#if UNITY_AR_FOUNDATION
using UnityEngine.XR.ARFoundation;
#endif
#if UNITY_INPUT_SYSTEM
using UnityEngine.InputSystem.XR;
#endif

/// <summary>
/// Manages the transition between live AR mode and a "pinned 3D" dialogue mode
/// used when the camera moves to face an NPC for a conversation.
///
/// APPROACH — "Pin" (recommended over a full AR↔3D scene switch):
///   • Disables ARCameraBackground  → the phone camera feed disappears, showing the 3D scene.
///   • Disables TrackedPoseDriver   → the camera stops tracking head movement; we now own it.
///   • Tweens Camera.main to a target pose using a smooth curve.
///   • To return: fade out → snap camera back to remembered pose → re-enable both components → fade in.
///
/// A fullscreen dark overlay (ScreenFader) is used to mask the hard position snap moments.
///
/// SETUP:
///   Add this component to any persistent GameObject (e.g. the one holding Lumier_MainController).
///   It will auto-find the AR components on Camera.main at runtime.
///   No Inspector fields required. The component self-configures.
/// </summary>
public class ARDialogueMode : MonoBehaviour
{
    // ── Singleton ─────────────────────────────────────────────────────────────
    public static ARDialogueMode Instance { get; private set; }

    // ── Inspector settings ────────────────────────────────────────────────────
    [Header("Transition")]
    [Tooltip("Duration of the screen fade to black (seconds).")]
    [SerializeField] private float fadeDuration = 0.35f;

    [Tooltip("Duration of the camera tween from its current position to the target (seconds).")]
    [SerializeField] private float moveDuration = 0.8f;

    [Tooltip("Fade overlay color (usually black).")]
    [SerializeField] private Color fadeColor = Color.black;

    [Header("AR Background")]
    [Tooltip("Disable the AR camera feed immediately on Start so the 3D scene is always shown. " +
             "Keep OFF in the AR/Home scene. Turn ON only for a pure-3D scene with no AR components.")]
    [SerializeField] private bool disableARBackground = false;

    // ── State ─────────────────────────────────────────────────────────────────
    private bool         _inDialogueMode;
    private Pose         _savedPose;          // camera world pose before entering dialogue mode
    private Canvas       _faderCanvas;
    private CanvasGroup  _faderGroup;
    private Coroutine    _activeCoroutine;

    // Cached AR components (found once on first Enter)
    private Behaviour _arCameraBackground;
    private Behaviour _trackedPoseDriver;

    // The camera pose to lock to while in dialogue mode
    private Pose _lockedPose;

    // ── Unity ──────────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        BuildFaderCanvas();
    }

    private void Start()
    {
        // If we never want AR background (pure 3D mode), kill it immediately.
        if (disableARBackground)
            SetAREnabled(false);
    }

    /// <summary>
    /// Runs after all Update() calls (including TrackedPoseDriver).
    /// While locked, we forcibly re-apply the target pose every frame so
    /// TrackedPoseDriver cannot drift the camera away.
    /// </summary>
    private void LateUpdate()
    {
        if (!_inDialogueMode) return;
        if (Camera.main == null) return;
        Camera.main.transform.SetPositionAndRotation(_lockedPose.position, _lockedPose.rotation);
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Fades to black, disables AR tracking/background, moves the camera
    /// to <paramref name="targetPosition"/>/<paramref name="targetRotation"/>,
    /// then fades back in.  <paramref name="onComplete"/> fires when the scene
    /// is fully visible at the new pose.
    /// </summary>
    public void EnterDialogueMode(Vector3 targetPosition, Quaternion targetRotation, Action onComplete = null)
    {
        if (_inDialogueMode) return;
        if (_activeCoroutine != null) StopCoroutine(_activeCoroutine);
        _activeCoroutine = StartCoroutine(EnterRoutine(targetPosition, targetRotation, onComplete));
    }

    /// <summary>
    /// Fades to black, re-enables AR tracking/background, restores the camera
    /// to its pre-dialogue pose, then fades back in.
    /// <paramref name="onComplete"/> fires when the AR view is fully visible again.
    /// </summary>
    public void ExitDialogueMode(Action onComplete = null)
    {
        if (!_inDialogueMode) return;
        if (_activeCoroutine != null) StopCoroutine(_activeCoroutine);
        _activeCoroutine = StartCoroutine(ExitRoutine(onComplete));
    }

    public bool IsInDialogueMode => _inDialogueMode;

    /// <summary>
    /// Fades to black, invokes <paramref name="onFadedOut"/> while the screen is covered (e.g. to
    /// destroy UI or trigger a scene load), then fades back in. Independent of dialogue-mode
    /// state; safe to call whether or not <see cref="EnterDialogueMode"/> was ever used. Use this
    /// instead of an abrupt instant cut wherever content disappears right before a scene switch,
    /// to avoid a one-frame overlap between the old and new scene's UI.
    ///
    /// The fade-back-in always runs, even though a real scene load (if one happens inside
    /// <paramref name="onFadedOut"/>) would destroy this object and make it moot anyway — that
    /// guarantees the black cover can never get stuck when no scene load actually happens (e.g.
    /// the return scene isn't wired up / isn't in Build Settings yet), rather than relying on an
    /// assumption about what the callback does.
    /// </summary>
    public void FadeOutThen(Action onFadedOut)
    {
        if (_activeCoroutine != null) StopCoroutine(_activeCoroutine);
        _activeCoroutine = StartCoroutine(FadeOutThenInRoutine(onFadedOut));
    }

    private IEnumerator FadeOutThenInRoutine(Action onFadedOut)
    {
        yield return StartCoroutine(Fade(0f, 1f, fadeDuration));
        onFadedOut?.Invoke();
        yield return StartCoroutine(Fade(1f, 0f, fadeDuration));
    }

    // ── Coroutines ─────────────────────────────────────────────────────────────

    private IEnumerator EnterRoutine(Vector3 targetPos, Quaternion targetRot, Action onComplete)
    {
        // 1. Fade to black
        yield return StartCoroutine(Fade(0f, 1f, fadeDuration));

        // 2. Save current camera pose
        Transform cam = Camera.main.transform;
        _savedPose = new Pose(cam.position, cam.rotation);

        // 3. Disable AR (safe: won't crash if components are absent)
        SetAREnabled(false);
        _inDialogueMode = true;

        // 4. Lock the target pose — LateUpdate will enforce this every frame
        _lockedPose = new Pose(targetPos, targetRot);
        cam.SetPositionAndRotation(targetPos, targetRot);

        // 5. Fade back in
        yield return StartCoroutine(Fade(1f, 0f, fadeDuration));

        onComplete?.Invoke();
    }

    private IEnumerator ExitRoutine(Action onComplete)
    {
        // 1. Fade to black
        yield return StartCoroutine(Fade(0f, 1f, fadeDuration));

        // 2. Release the camera lock
        _inDialogueMode = false;

        // 3. Only re-enable AR if we started with it on
        if (!disableARBackground)
            SetAREnabled(true);

        // 4. Snap camera back to saved pose
        Camera.main.transform.SetPositionAndRotation(_savedPose.position, _savedPose.rotation);

        // 4. Short grace period for AR to settle before revealing
        yield return new WaitForSeconds(0.1f);

        // 5. Fade back in
        yield return StartCoroutine(Fade(1f, 0f, fadeDuration));

        onComplete?.Invoke();
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        _faderGroup.alpha = from;
        _faderCanvas.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            _faderGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        _faderGroup.alpha = to;
        if (Mathf.Approximately(to, 0f))
            _faderCanvas.gameObject.SetActive(false);
    }

    // ── Private helpers ────────────────────────────────────────────────────────

    private void SetAREnabled(bool enabled)
    {
        if (_arCameraBackground == null || _trackedPoseDriver == null)
            CacheARComponents();

        if (_arCameraBackground != null) _arCameraBackground.enabled = enabled;
        if (_trackedPoseDriver  != null) _trackedPoseDriver.enabled  = enabled;
    }

    private void CacheARComponents()
    {
        if (Camera.main == null) return;
        GameObject camGO = Camera.main.gameObject;

        // ARCameraBackground (AR Foundation)
        _arCameraBackground = camGO.GetComponent("ARCameraBackground") as Behaviour;

        // TrackedPoseDriver — can come from either Input System or legacy XR packages
        _trackedPoseDriver = camGO.GetComponent("TrackedPoseDriver") as Behaviour;

        if (_arCameraBackground == null)
            Debug.LogWarning("[ARDialogueMode] ARCameraBackground not found on Camera.main. " +
                             "AR background will not be hidden during dialogue.");
        if (_trackedPoseDriver == null)
            Debug.LogWarning("[ARDialogueMode] TrackedPoseDriver not found on Camera.main. " +
                             "Camera will not be locked during dialogue.");
    }

    /// <summary>Creates a fullscreen black canvas used for fading.</summary>
    private void BuildFaderCanvas()
    {
        GameObject faderGO = new GameObject("ARDialogueFader");
        faderGO.transform.SetParent(transform, false);

        _faderCanvas             = faderGO.AddComponent<Canvas>();
        _faderCanvas.renderMode  = RenderMode.ScreenSpaceOverlay;
        _faderCanvas.sortingOrder = 9999;     // always on top

        _faderGroup       = faderGO.AddComponent<CanvasGroup>();
        _faderGroup.alpha = 0f;
        _faderGroup.blocksRaycasts = true;
        _faderGroup.interactable   = false;

        // Fullscreen black image
        GameObject imgGO = new GameObject("FadeImage");
        imgGO.transform.SetParent(faderGO.transform, false);
        RectTransform rt  = imgGO.AddComponent<RectTransform>();
        rt.anchorMin        = Vector2.zero;
        rt.anchorMax        = Vector2.one;
        rt.offsetMin        = Vector2.zero;
        rt.offsetMax        = Vector2.zero;
        Image img     = imgGO.AddComponent<Image>();
        img.color     = fadeColor;
        img.raycastTarget = true;

        faderGO.SetActive(false); // hidden until a fade is needed
    }
}
