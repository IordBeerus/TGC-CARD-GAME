// Rip fix: the Post Processing v2 shaders (bloom, ambient occlusion, colour
// grading, final "Uber" pass) could not be recovered from the shipped game, so
// the exported project only has placeholder shaders. With them, any camera
// that has a PostProcessLayer renders a solid white screen.
//
// This switches post-processing off at runtime (in the editor and in builds)
// until real shaders are restored. Set Enabled = false to turn the fix off.

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DisableBrokenPostProcessing : MonoBehaviour
{
    public static bool Enabled = true;

    static readonly string[] BrokenEffectTypes =
    {
        "UnityEngine.Rendering.PostProcessing.PostProcessLayer, Unity.Postprocessing.Runtime",
        "Kino.Bloom, KinoBloom.Runtime",
    };

    static Type[] s_Types;
    float m_NextScan;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Install()
    {
        if (!Enabled) return;

        var types = new System.Collections.Generic.List<Type>();
        foreach (string name in BrokenEffectTypes)
        {
            Type t = Type.GetType(name, false);
            if (t != null && typeof(Behaviour).IsAssignableFrom(t)) types.Add(t);
        }
        s_Types = types.ToArray();
        if (s_Types.Length == 0) return;

        var go = new GameObject("[RipFix] DisableBrokenPostProcessing");
        go.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(go);
        go.AddComponent<DisableBrokenPostProcessing>();

        SceneManager.sceneLoaded += (s, m) => DisableAll();
        DisableAll();
    }

    static void DisableAll()
    {
        if (!Enabled || s_Types == null) return;
        int count = 0;
        foreach (Type t in s_Types)
        {
            foreach (UnityEngine.Object o in FindObjectsByType(t, FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var b = o as Behaviour;
                if (b != null && b.enabled) { b.enabled = false; count++; }
            }
        }
        if (count > 0) Debug.Log("[RipFix] Disabled " + count + " broken post-processing component(s).");
    }

    // Settings menus or camera code may switch effects back on, so re-check now and then.
    void Update()
    {
        if (Time.unscaledTime < m_NextScan) return;
        m_NextScan = Time.unscaledTime + 1f;
        DisableAll();
    }
}
