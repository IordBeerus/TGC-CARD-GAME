// RipFix: the game sometimes ends up using a CGameManager that was created empty at start-up
// (its CSingleton creates a blank one if something asks for it before the real one exists).
// That blank manager has no Text_ScriptableObject, which turns off the on-screen key tooltips and logs
// "[InputTooltipUI] Input tooltip data is NULL". This watcher gives any CGameManager without one the game's text data.
using UnityEngine;
using UnityEngine.SceneManagement;

public class RipFixTextSOWatcher : MonoBehaviour
{
    static Text_ScriptableObject s_TextSO;
    float m_Next;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        var holder = Resources.Load<RipFixTextSORef>("RipFixTextSORef");
        s_TextSO = holder != null ? holder.textSO : null;
        if (s_TextSO == null) return;
        var go = new GameObject("RipFixTextSOWatcher") { hideFlags = HideFlags.HideAndDontSave };
        DontDestroyOnLoad(go);
        go.AddComponent<RipFixTextSOWatcher>();
        SceneManager.sceneLoaded += (s, m) => Patch();
    }

    static void Patch()
    {
        if (s_TextSO == null) return;
        if (CGameManager.m_Instance != null && CGameManager.m_Instance.m_TextSO == null)
            CGameManager.m_Instance.m_TextSO = s_TextSO;
        foreach (var gm in FindObjectsByType<CGameManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (gm.m_TextSO == null) gm.m_TextSO = s_TextSO;
    }

    void Update()
    {
        if (Time.unscaledTime < m_Next) return;
        m_Next = Time.unscaledTime + 0.2f;
        Patch();
    }
}
