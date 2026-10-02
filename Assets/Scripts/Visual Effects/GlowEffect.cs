using UnityEngine;
using System.Collections;

public class GlowEffect : MonoBehaviour
{
    public Color emissionColor = new Color(0x23 / 255f, 0xFF / 255f, 0x82 / 255f); // #23FF82
    public float glowSpeed = 2f; // Speed of glowing
    public float minIntensity = 0f; // Minimum emission intensity
    public float maxIntensity = 1f; // Maximum emission intensity
    public int glowMaterialIndex = 1; // Index of the glow material in the material array
    private Material glowMaterial;

    private Material material;
    private float emissionIntensity;
    private bool increasing = true;
    // private bool isActive = false; // Indicates whether the glow effect is active
    private Coroutine glowCoroutine;

    void Start()
    {
        EnsureMaterial();
    }

    /// <summary>
    /// Resolves <see cref="glowMaterial"/> and enables emission on it. Idempotent and safe to call
    /// from <see cref="Activate"/> directly — a component added via AddComponent() at runtime
    /// (e.g. FindObjectTask's reveal flow) can have Activate() called the same frame it's added,
    /// before Unity has run its own Start(), so Activate() can't just assume Start() already did this.
    /// </summary>
    private void EnsureMaterial()
    {
        if (glowMaterial != null) return;

        // GetComponentInChildren, not GetComponent: most item prefabs have the actual mesh (and
        // its Renderer) on a CHILD GameObject under an empty root transform — the same transform
        // Interactive/this component live on. GetComponent<Renderer>() alone would find nothing
        // for any item shaped that way and silently never glow.
        Renderer renderer = GetComponentInChildren<Renderer>();

        if (renderer != null && renderer.materials.Length > 0)
        {
            // Most items only have a single material (index 0) — glowMaterialIndex (default 1)
            // assumed a dedicated second "glow" material slot that most props don't actually have.
            // Clamp into range instead of requiring one, so a single-material item still glows
            // (on its only material) rather than silently failing with an out-of-bounds warning.
            int index = Mathf.Clamp(glowMaterialIndex, 0, renderer.materials.Length - 1);
            glowMaterial = renderer.materials[index];

            // Setting _EmissionColor alone does nothing visually unless the shader's emission
            // feature is actually enabled on the material (normally toggled via the "Emission"
            // checkbox in the material Inspector) — enable it here so this works even on a
            // material that's never had that touched.
            glowMaterial.EnableKeyword("_EMISSION");
            glowMaterial.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;

            glowMaterial.SetColor("_EmissionColor", emissionColor * minIntensity);
        }
        else
        {
            Debug.LogWarning($"GlowEffect ({name}): no Renderer with at least one material was " +
                              "found on this GameObject or its children — glow will not be visible.");
        }
    }

    void Update()
    {

    }

    private IEnumerator GlowCoroutine()
    {
        increasing = true;
        while (true) // This will run indefinitely
        {
            if (glowMaterial != null)
            {
                // Adjust the emission intensity over time
                if (increasing)
                {
                    emissionIntensity += Time.deltaTime * glowSpeed;
                    if (emissionIntensity >= maxIntensity)
                    {
                        emissionIntensity = maxIntensity;
                        increasing = false;
                    }
                }
                else
                {
                    emissionIntensity -= Time.deltaTime * glowSpeed;
                    if (emissionIntensity <= minIntensity)
                    {
                        emissionIntensity = minIntensity;
                        increasing = true;
                    }
                }

                // Apply the emission color with intensity to the glow material
                glowMaterial.SetColor("_EmissionColor", emissionColor * emissionIntensity);
            }

            // Wait for the next frame
            yield return null;
        }
    }

    private void set_material_transparent (bool set)
    {
        if (glowMaterial == null) return;
        if (set) glowMaterial.renderQueue = 3000;
        else glowMaterial.renderQueue = 1;

    }

    public void Activate()
    {
        EnsureMaterial();
        Debug.Log(glowMaterial != null
            ? $"[GlowEffect] Activate() on '{name}' — glowing material '{glowMaterial.name}'."
            : $"[GlowEffect] Activate() on '{name}' — no material resolved, nothing will be visible.");

        emissionIntensity = minIntensity; // Reset intensity when activated

        set_material_transparent(true);

        // Stop any existing coroutine to prevent multiple instances
        if (glowCoroutine != null)
        {
            StopCoroutine(glowCoroutine);
        }

        // Start the glow coroutine
        glowCoroutine = StartCoroutine(GlowCoroutine());
    }

    /// Method to deactivate the glow effect
    public void Deactivate()
    {
        set_material_transparent(false);

        if (glowCoroutine != null)
        {
            StopCoroutine(glowCoroutine);
            glowCoroutine = null;

            /// Reset the glow to its minimum intensity
            if (glowMaterial != null)
                glowMaterial.SetColor("_EmissionColor", emissionColor * minIntensity);
        }
    }
}
