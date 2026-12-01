// RipFix: runtime diagnostics for player builds (WebGL). Logs customer / pathfinding / shader state
// to the browser console with the tag [RipFixDiag] for the first few minutes of the shop scene.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RipFixRuntimeDiag : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (Application.isEditor) return;
        var go = new GameObject("RipFixDiag");
        DontDestroyOnLoad(go);
        go.AddComponent<RipFixRuntimeDiag>();
    }

    float m_Timer;
    float m_SceneTime;
    int m_Reports;
    bool m_ShaderReportDone;

    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene s, LoadSceneMode m)
    {
        m_SceneTime = 0f;
        m_Reports = 0;
        m_ShaderReportDone = false;
        Debug.Log("[RipFixDiag] scene loaded: " + s.name);
    }

    void Update()
    {
        m_SceneTime += Time.unscaledDeltaTime;
        m_Timer += Time.unscaledDeltaTime;
        if (m_Timer < 8f || m_Reports >= 40) return;
        m_Timer = 0f;
        var cm = FindFirstObjectByType<CustomerManager>();
        if (cm == null) return;
        if (m_Reports == 0) EnableAstarPathLog();
        m_Reports++;
        try { Report(cm); }
        catch (System.Exception e) { Debug.LogError("[RipFixDiag] report failed: " + e); }
    }

    void Report(CustomerManager cm)
    {
        var sb = new StringBuilder();
        sb.Append($"[RipFixDiag] t={m_SceneTime:0}s timeScale={Time.timeScale} ");
        List<Customer> list = cm.GetCustomerList();
        int total = list != null ? list.Count : -1;
        int active = 0, inHierarchy = 0;
        if (list != null)
            foreach (var c in list)
            {
                if (c == null) continue;
                if (c.IsActive()) active++;
                if (c.gameObject.activeInHierarchy) inHierarchy++;
            }
        sb.Append($"customers total={total} active={active} activeInHierarchy={inHierarchy} ");
        sb.Append(DescribeAstar());
        Debug.Log(sb.ToString());

        if (list != null)
        {
            int shown = 0;
            foreach (var c in list)
            {
                if (c == null || !c.gameObject.activeInHierarchy) continue;
                if (shown++ >= 3) break;
                var rs = c.GetComponentsInChildren<Renderer>(true);
                int enabled = rs.Count(r => r.enabled && r.gameObject.activeInHierarchy);
                int visible = rs.Count(r => r.isVisible);
                var smrs = c.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                int noMesh = smrs.Count(r => r.enabled && r.gameObject.activeInHierarchy && r.sharedMesh == null);
                var shaders = rs.Where(r => r.enabled && r.gameObject.activeInHierarchy)
                                .SelectMany(r => r.sharedMaterials).Where(m => m != null && m.shader != null)
                                .Select(m => m.shader).Distinct()
                                .Select(s => s.name + (s.isSupported ? "" : "(UNSUPPORTED)"));
                var lod = c.GetComponentInChildren<LODGroup>(true);
                var anim = c.GetComponentInChildren<Animator>(true);
                string init = c.m_CharacterCustom != null ? c.m_CharacterCustom.m_HasInit.ToString() : "noCC";
                object waiting = typeof(Customer).GetField("m_IsWaitingForPathCallback", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance)?.GetValue(c);
                string seekerInfo = DescribeSeeker(c.m_Seeker);
                Debug.Log($"[RipFixDiag]   {c.name} pos={c.transform.position} state={c.m_CurrentState} waitingForPath={waiting} seeker[{seekerInfo}] ccInit={init} " +
                          $"renderers={rs.Length} enabled={enabled} visible={visible} skinnedNoMesh={noMesh} " +
                          $"lod={(lod ? lod.enabled + "/" + lod.lodCount : "none")} anim={(anim ? anim.enabled + "/" + (anim.runtimeAnimatorController != null) : "none")} " +
                          $"shaders=[{string.Join(", ", shaders)}]");
            }
        }

        if (!m_ShaderReportDone && m_SceneTime > 20f)
        {
            m_ShaderReportDone = true;
            var bad = new HashSet<string>();
            foreach (var r in FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                foreach (var m in r.sharedMaterials)
                    if (m != null && m.shader != null && !m.shader.isSupported) bad.Add(m.shader.name);
            Debug.Log("[RipFixDiag] unsupported shaders in scene: " + (bad.Count == 0 ? "none" : string.Join(", ", bad)));
        }
    }

    const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    static object Get(object o, string name)
    {
        if (o == null) return null;
        var t = o.GetType();
        while (t != null)
        {
            var f = t.GetField(name, All | BindingFlags.DeclaredOnly);
            if (f != null) return f.GetValue(o);
            var p = t.GetProperty(name, All | BindingFlags.DeclaredOnly);
            if (p != null && p.GetIndexParameters().Length == 0) { try { return p.GetValue(o); } catch { return "<err>"; } }
            t = t.BaseType;
        }
        return null;
    }

    static string DescribeSeeker(Component seeker)
    {
        if (seeker == null) return "none";
        object path = null;
        try { path = seeker.GetType().GetMethod("GetCurrentPath", System.Type.EmptyTypes)?.Invoke(seeker, null); } catch { }
        if (path == null) return "noPath";
        return $"{path.GetType().Name} state={Get(path, "PipelineState") ?? Get(path, "pipelineState")} " +
               $"compState={Get(path, "CompleteState") ?? Get(path, "completeState")} error={Get(path, "error")} log='{Get(path, "errorLog")}' " +
               $"isDone={(SafeCall(seeker, "IsDone"))}";
    }

    static object SafeCall(object o, string method)
    {
        try { return o.GetType().GetMethod(method, System.Type.EmptyTypes)?.Invoke(o, null); } catch (System.Exception e) { return "<" + e.GetType().Name + ">"; }
    }

    static void EnableAstarPathLog()
    {
        var t = System.Type.GetType("AstarPath, AstarPathfindingProject");
        object ap = t?.GetField("active", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        var f = t?.GetField("logPathResults", BindingFlags.Public | BindingFlags.Instance);
        if (ap == null || f == null) { Debug.Log("[RipFixDiag] could not enable A* path log"); return; }
        try { f.SetValue(ap, System.Enum.Parse(f.FieldType, "Normal")); } catch (System.Exception e) { Debug.Log("[RipFixDiag] A* path log: " + e.Message); }
        Debug.Log("[RipFixDiag] A* logPathResults = " + f.GetValue(ap));
    }

    // A* is read through reflection so this file can never break compilation if its API differs
    static string DescribeAstar()
    {
        var t = System.Type.GetType("AstarPath, AstarPathfindingProject");
        if (t == null) return "astar=typeNotFound";
        var activeField = t.GetField("active", BindingFlags.Public | BindingFlags.Static);
        object ap = activeField != null ? activeField.GetValue(null) : null;
        if (ap == null || (ap is Object o && o == null)) return "astar=noActiveInstance";
        object data = t.GetField("data")?.GetValue(ap) ?? t.GetProperty("data")?.GetValue(ap);
        if (data == null) return "astar=noData";
        var graphs = (data.GetType().GetField("graphs")?.GetValue(data) ?? data.GetType().GetProperty("graphs")?.GetValue(data)) as System.Array;
        if (graphs == null) return "astar graphs=null";
        var sb = new StringBuilder("astar threadCount=" + (t.GetField("threadCount")?.GetValue(ap) ?? "?") + " graphs=" + graphs.Length);
        object proc = Get(ap, "pathProcessor");
        object queue = Get(proc, "queue");
        sb.Append($" scanning={Get(ap, "isScanning")} workItemBusy={Get(ap, "IsAnyWorkItemInProgress")} graphUpdQueued={Get(ap, "IsAnyGraphUpdateQueued")} graphUpdBusy={Get(ap, "IsAnyGraphUpdateInProgress")}");
        sb.Append($" proc[threads={Get(proc, "NumThreads")} multi={Get(proc, "IsUsingMultithreading")} coroutine={(Get(proc, "threadCoroutine") != null)}]");
        if (queue != null)
        {
            sb.Append(" queue[" + queue.GetType().Name);
            foreach (var f in queue.GetType().GetFields(All))
                if (f.FieldType.IsPrimitive || f.FieldType.IsEnum) sb.Append($" {f.Name}={f.GetValue(queue)}");
            foreach (var p in queue.GetType().GetProperties(All))
                if ((p.PropertyType.IsPrimitive || p.PropertyType.IsEnum) && p.GetIndexParameters().Length == 0)
                    try { sb.Append($" {p.Name}={p.GetValue(queue)}"); } catch { }
            sb.Append("]");
        }
        foreach (var g in graphs)
        {
            if (g == null) { sb.Append(" [null]"); continue; }
            object n = null;
            try { n = g.GetType().GetMethod("CountNodes", System.Type.EmptyTypes)?.Invoke(g, null); } catch { }
            sb.Append($" [{g.GetType().Name} nodes={n ?? "?"}]");
        }
        return sb.ToString();
    }
}
