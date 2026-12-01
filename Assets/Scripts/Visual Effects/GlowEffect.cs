using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GlowEffect : MonoBehaviour
{
    public Color emissionColor = new Color(0x23 / 255f, 0xFF / 255f, 0x82 / 255f); // #23FF82
    public float glowSpeed = 2f; // Speed of glowing
    public float minIntensity = 0f; // Minimum emission intensity
    public float maxIntensity = 1f; // Maximum emission intensity

    // Every material on EVERY renderer glows, not just one indexed slot on one renderer — many
    // low-poly props (e.g. Kenney's food-kit models) are built from several separate pieces, each
    // its own child GameObject with its own Renderer/materials (Meat_Sandwich_Fridge is 7 separate
    // <node>s in sub.dae — bread, lettuce, meat, tomatoes x3 — each a distinct Renderer, not one
    // renderer with 7 material slots like Watermelon_Fridge's single-mesh case). Glowing only the
    // first renderer found (or only one material slot on it) lights up just one ingredient/region
    // — invisible in practice for most of the mesh even though the effect is technically "working".
    private List<Material> glowMaterials = new List<Material>();

    private float emissionIntensity;
    private bool increasing = true;
    private Coroutine glowCoroutine;

    void Start()
    {
        EnsureMaterial();
    }

    /// <summary>
    /// Resolves <see cref="glowMaterials"/> (every material on every renderer under this
    /// GameObject) and enables emission on each. Idempotent and safe to call from
    /// <see cref="Activate"/> directly — a component added via AddComponent() at runtime (e.g.
    /// FindObjectTask's reveal flow) can have Activate() called the same frame it's added, before
    /// Unity has run its own Start(), so Activate() can't just assume Start() already did this.
    /// </summary>
    private void EnsureMaterial()
    {
        if (glowMaterials.Count > 0) return;

        // GetComponentsInChildren (plural), not GetComponent/GetComponentInChildren (singular):
        // most item prefabs have the actual mesh (and its Renderer) on CHILD GameObject(s) under
        // an empty root transform — the same transform Interactive/this component live on. Plain
        // GetComponent<Renderer>() would find nothing for any item shaped that way, and the
        // singular GetComponentInChildren<Renderer>() only grabs the FIRST one — models built from
        // several separate pieces, each its own Renderer (e.g. Meat_Sandwich_Fridge: bread,
        // lettuce, meat, tomatoes as 7 separate nodes/renderers in the source .dae), would then
        // only glow whichever one happened to be first, leaving the rest of the mesh dark.
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
        {
            Debug.LogWarning($"GlowEffect ({name}): no Renderer was found on this GameObject or " +
                              "its children — glow will not be visible.");
            return;
        }

        foreach (Renderer renderer in renderers)
        {
            foreach (Material mat in renderer.materials)
            {
                // Setting _EmissionColor alone does nothing visually unless the shader's emission
                // feature is actually enabled on the material (normally toggled via the
                // "Emission" checkbox in the material Inspector) — enable it here so this works
                // even on a material that's never had that touched.
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                mat.SetColor("_EmissionColor", emissionColor * minIntensity);
                glowMaterials.Add(mat);
            }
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
            if (glowMaterials.Count > 0)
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

                // Apply the emission color with intensity to every glowing material
                Color c = emissionColor * emissionIntensity;
                for (int i = 0; i < glowMaterials.Count; i++)
                    glowMaterials[i].SetColor("_EmissionColor", c);
            }

            // Wait for the next frame
            yield return null;
        }
    }

    private void set_material_transparent (bool set)
    {
        if (glowMaterials.Count == 0) return;
        int queue = set ? 3000 : 1;
        for (int i = 0; i < glowMaterials.Count; i++)
            glowMaterials[i].renderQueue = queue;
    }

    public void Activate()
    {
        EnsureMaterial();
        Debug.Log(glowMaterials.Count > 0
            ? $"[GlowEffect] Activate() on '{name}' — glowing {glowMaterials.Count} material(s)."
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
            Color c = emissionColor * minIntensity;
            for (int i = 0; i < glowMaterials.Count; i++)
                glowMaterials[i].SetColor("_EmissionColor", c);
        }
    }
}
