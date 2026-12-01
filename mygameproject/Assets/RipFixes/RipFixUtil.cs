// RipFix: helpers used by the warning fixes in the game scripts.
using UnityEngine;

public static class RipFixUtil
{
    // Same as Object.DontDestroyOnLoad, but skips objects that aren't at the root of the scene.
    // Unity ignores the call for those anyway (it only logs a warning), so behaviour is unchanged.
    public static void DontDestroyOnLoadSafe(Object target)
    {
        GameObject go = target as GameObject;
        if (go == null && target is Component c) go = c.gameObject;
        if (go != null && go.transform.parent != null) return;
        Object.DontDestroyOnLoad(target);
    }
}
