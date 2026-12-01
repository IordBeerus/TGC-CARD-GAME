// RipFix: renders a line-up of customer characters to an image so their models/shaders can be checked.
// Menu: Tools/RipFix/Preview Customers (enter Play mode first, e.g. on the Title screen).
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class RipFixCustomerPreview
{
    static RipFixCustomerPreview()
    {
        EditorApplication.update += PollRequest;
    }

    // Lets the preview be triggered while the game has the mouse locked: create RipFixBackup/preview_request.txt
    static double s_NextPoll;
    static void PollRequest()
    {
        if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < s_NextPoll) return;
        s_NextPoll = EditorApplication.timeSinceStartup + 1.0;
        string req = Path.Combine(OutDir, "preview_request.txt");
        if (!File.Exists(req)) return;
        string what = File.ReadAllText(req);
        s_Walk = what.Contains("walk");
        File.Delete(req);
        if (what.Contains("pricetag")) { PreviewPriceTags(); return; }
        Preview();
    }

    static readonly Vector3 Origin = new Vector3(0f, 2000f, 0f);
    static GameObject s_Root;
    static bool s_Walk;
    static int s_Frames;

    static string OutDir
    {
        get
        {
            string dir = Path.Combine(Path.GetDirectoryName(Application.dataPath), "RipFixBackup");
            Directory.CreateDirectory(dir);
            return dir;
        }
    }

    [MenuItem("Tools/RipFix/Preview Customers")]
    public static void Preview()
    {
        if (!EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("RipFix", "Enter Play mode first (the Title screen is fine), then run this again.", "OK");
            return;
        }
        if (s_Root != null) Object.Destroy(s_Root);
        s_Root = new GameObject("RipFix_CustomerPreview");
        s_Root.transform.position = Origin;
        Object.DontDestroyOnLoad(s_Root);

        var log = new StringBuilder();
        if (Object.FindObjectsByType<SharedMaterials>(FindObjectsSortMode.None).Length == 0)
        {
            // outside the shop scene: build the shared clothing material list the game normally provides
            var sm = s_Root.AddComponent<SharedMaterials>();
            System.Func<string, Material[]> load = prefix => Enumerable.Range(1, 3)
                .Select(i => AssetDatabase.FindAssets(prefix + i + " t:Material")
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .Select(AssetDatabase.LoadAssetAtPath<Material>)
                    .FirstOrDefault(m => m != null && m.name == prefix + i))
                .Where(m => m != null).ToArray();
            sm.MaleUpper = load("MaleUpper_BC");
            sm.MaleLower = load("MaleLower_BC");
            sm.FemaleUpper = load("FemaleUpper_BC");
            sm.FemaleLower = load("FemaleLower_BC");
            sm.Shoes = load("Shoes_BC");
        }
        var prefabs = AssetDatabase.FindAssets("t:Prefab Customer")
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(p => AssetDatabase.LoadAssetAtPath<GameObject>(p))
            .Where(g => g != null && g.GetComponent<Customer>() != null)
            .ToList();
        log.AppendLine("Customer prefabs: " + string.Join(", ", prefabs.Select(p => AssetDatabase.GetAssetPath(p))));

        float x = 0f;
        foreach (var prefab in prefabs)
        {
            var cust = prefab.GetComponent<Customer>();
            if (cust.m_CharacterCustom == null) { log.AppendLine(prefab.name + ": no CharacterCustomization"); continue; }
            var ccSrc = cust.m_CharacterCustom;
            var names = new List<string>();
            if (ccSrc.Presets != null)
                names = ccSrc.Presets.Presets.Select(p => p.CharacterName).ToList();
            log.AppendLine(prefab.name + " presets: " + string.Join(", ", names));
            foreach (var n in names.Take(5))
            {
                var go = Object.Instantiate(ccSrc.gameObject, s_Root.transform);
                go.name = prefab.name + "_" + n;
                go.transform.localPosition = new Vector3(x, 0f, 0f);
                go.transform.localRotation = Quaternion.identity;
                go.SetActive(true);
                var cc = go.GetComponent<CC.CharacterCustomization>();
                cc.CharacterName = n;
                if (cc.MaterialsStorage == null)
                {
                    var stores = Object.FindObjectsByType<SharedMaterials>(FindObjectsSortMode.None);
                    if (stores.Length > 0) cc.MaterialsStorage = stores[0];
                }
                foreach (var lg in go.GetComponentsInChildren<LODGroup>(true)) lg.ForceLOD(0);
                var anim = go.GetComponent<Animator>();
                if (anim != null && s_Walk)
                {
                    foreach (var prm in anim.parameters)
                        if (prm.name == "MoveSpeed" && prm.type == AnimatorControllerParameterType.Float) anim.SetFloat("MoveSpeed", 1.05f);
                    anim.applyRootMotion = false;
                }
                try { cc.Initialize(); }
                catch (System.Exception e) { log.AppendLine("  Initialize " + n + " failed: " + e); }
                x += 0.9f;
            }
        }
        File.WriteAllText(Path.Combine(OutDir, "customer_preview_log.txt"), log.ToString());

        // wait a few frames so Destroy/Start/animation settle, then render
        s_Frames = 0;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!EditorApplication.isPlaying || s_Root == null) { EditorApplication.update -= Tick; return; }
        if (++s_Frames < 30) return;
        EditorApplication.update -= Tick;
        try { RenderAndDump(); }
        catch (System.Exception e) { Debug.LogException(e); }
    }

    static void RenderAndDump()
    {
        var sb = new StringBuilder();
        foreach (var r in s_Root.GetComponentsInChildren<Renderer>(true))
        {
            var smr = r as SkinnedMeshRenderer;
            sb.Append(GetPath(r.transform)).Append(" active=").Append(r.gameObject.activeInHierarchy).Append(" enabled=").Append(r.enabled);
            if (smr != null)
            {
                var m = smr.sharedMesh;
                sb.Append(" mesh=").Append(m ? m.name : "NULL")
                  .Append(" verts=").Append(m ? m.vertexCount : 0)
                  .Append(" bones=").Append(smr.bones.Length)
                  .Append(" nullBones=").Append(smr.bones.Count(b => b == null))
                  .Append(" rootBone=").Append(smr.rootBone ? smr.rootBone.name : "NULL")
                  .Append(" bindposes=").Append(m ? m.bindposeCount : 0)
                  .Append(" blendshapes=").Append(m ? m.blendShapeCount : 0)
                  .Append(" uv2=").Append(m && m.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord1));
            }
            sb.AppendLine();
            foreach (var mat in r.sharedMaterials)
            {
                if (mat == null) { sb.AppendLine("    mat NULL"); continue; }
                sb.Append("    mat ").Append(mat.name).Append(" shader=").Append(mat.shader ? mat.shader.name : "NULL")
                  .Append(" supported=").Append(mat.shader && mat.shader.isSupported).Append(" queue=").Append(mat.renderQueue);
                var texNames = mat.GetTexturePropertyNames();
                foreach (var tn in texNames)
                {
                    var t = mat.GetTexture(tn);
                    if (t != null) sb.Append(" ").Append(tn).Append("=").Append(t.name).Append("(").Append(t.width).Append("x").Append(t.height).Append(")");
                }
                sb.AppendLine();
            }
        }
        File.WriteAllText(Path.Combine(OutDir, "customer_preview_renderers.txt"), sb.ToString());
        ExportTextures();

        var camGo = new GameObject("RipFix_PreviewCam");
        camGo.transform.SetParent(s_Root.transform, false);
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.35f, 0.4f, 0.45f);
        cam.fieldOfView = 30f;
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 100f;
        cam.cullingMask = ~0;
        cam.renderingPath = RenderingPath.Forward;
        var lightGo = new GameObject("RipFix_PreviewLight");
        lightGo.transform.SetParent(s_Root.transform, false);
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.cullingMask = ~0;

        int count = s_Root.GetComponentsInChildren<CC.CharacterCustomization>(true).Length;
        float width = Mathf.Max(1, count - 1) * 0.9f;
        Vector3 center = Origin + new Vector3(width * 0.5f, 0.9f, 0f);
        float dist = Mathf.Max(4f, width * 1.9f + 2f);

        // front and back line-ups
        Shoot(cam, light, center, Vector3.forward, dist, 2400, 900, "customer_preview_a.png");
        Shoot(cam, light, center, Vector3.back, dist, 2400, 900, "customer_preview_b.png");
        // closer full-body shots, four characters each
        for (int g = 0; g * 4 < count; g++)
        {
            Vector3 c4 = Origin + new Vector3((g * 4 + 1.5f) * 0.9f, 0.9f, 0f);
            Shoot(cam, light, c4, Vector3.forward, 6.5f, 1400, 900, "customer_group_" + g + ".png");
        }
        // side views (walk cycles show clothing problems)
        for (int g = 0; g * 4 < count; g++)
        {
            Vector3 c4 = Origin + new Vector3((g * 4 + 1.5f) * 0.9f, 0.9f, 0f);
            Shoot(cam, light, c4 + new Vector3(0, 0, 0), (Vector3.forward + Vector3.right * 0.9f).normalized, 6.0f, 1400, 900, "customer_side_" + g + ".png");
        }
        // close-ups of the first two characters' heads
        Vector3 head = Origin + new Vector3(0.45f, 1.55f, 0f);
        Shoot(cam, light, head, Vector3.forward, 2.2f, 1200, 800, "customer_preview_head_a.png");
        Shoot(cam, light, head, Vector3.back, 2.2f, 1200, 800, "customer_preview_head_b.png");

        Object.Destroy(camGo);
        Object.Destroy(lightGo);
        Object.Destroy(s_Root);
        s_Root = null;
        Debug.Log("[RipFix] Customer preview written to " + OutDir);
    }

    static void Shoot(Camera cam, Light light, Vector3 target, Vector3 fromDir, float dist, int w, int h, string file)
    {
        cam.transform.position = target + fromDir * dist;
        cam.transform.LookAt(target);
        light.transform.rotation = Quaternion.LookRotation(-fromDir + Vector3.down * 0.6f + Vector3.right * 0.3f);
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        rt.antiAliasing = 4;
        cam.targetTexture = rt;
        cam.Render();
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        cam.targetTexture = null;
        File.WriteAllBytes(Path.Combine(OutDir, file), tex.EncodeToPNG());
        Object.Destroy(tex);
        rt.Release();
        Object.Destroy(rt);
    }

    static void ExportTextures()
    {
        string dir = Path.Combine(OutDir, "customer_tex");
        Directory.CreateDirectory(dir);
        var done = new HashSet<string>();
        var mats = new HashSet<Material>();
        foreach (var r in s_Root.GetComponentsInChildren<Renderer>(true))
            foreach (var m in r.sharedMaterials) if (m != null) mats.Add(m);
        foreach (var sm in Object.FindObjectsByType<SharedMaterials>(FindObjectsSortMode.None))
            foreach (var f in typeof(SharedMaterials).GetFields())
            {
                var v = f.GetValue(sm);
                if (v is Material m1) mats.Add(m1);
                else if (v is IEnumerable<Material> list) foreach (var m2 in list) if (m2 != null) mats.Add(m2);
            }
        var sb = new StringBuilder();
        foreach (var m in mats)
        {
            sb.Append(m.name).Append(" shader=").Append(m.shader.name).AppendLine();
            foreach (var tn in m.GetTexturePropertyNames())
            {
                var t = m.GetTexture(tn) as Texture2D;
                if (t == null) continue;
                sb.Append("   ").Append(tn).Append(" = ").Append(t.name).Append(" ").Append(t.width).Append("x").Append(t.height).Append(" ").Append(t.format).AppendLine();
                if (!done.Add(t.name)) continue;
                int w = Mathf.Min(256, t.width), h = Mathf.Max(1, Mathf.RoundToInt(w * (float)t.height / t.width));
                var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                Graphics.Blit(t, rt);
                var prev = RenderTexture.active; RenderTexture.active = rt;
                var o = new Texture2D(w, h, TextureFormat.RGBA32, false);
                o.ReadPixels(new Rect(0, 0, w, h), 0, 0); o.Apply();
                RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
                string safe = string.Join("_", t.name.Split(Path.GetInvalidFileNameChars()));
                File.WriteAllBytes(Path.Combine(dir, safe + ".png"), o.EncodeToPNG());
                Object.Destroy(o);
            }
            sb.Append("   colors:");
            foreach (var cn in new[] { "_Color", "_BaseColor", "_Tint", "_Skin_Tint", "_Hair_Tint", "_Hair_Color", "_InnerColor", "_AdditionalColor" })
                if (m.HasProperty(cn)) sb.Append(" ").Append(cn).Append("=").Append(m.GetColor(cn));
            sb.AppendLine();
        }
        File.WriteAllText(Path.Combine(OutDir, "customer_materials.txt"), sb.ToString());
    }

    // Renders each price tag prefab with sample data to RipFixBackup/pricetag_preview.png
    static void PreviewPriceTags()
    {
        var root = new GameObject("RipFix_PriceTagPreview");
        root.transform.position = Origin + new Vector3(0, 50, 0);
        var names = new[] { "UI_PriceTag_Grp", "UI_PriceTagCard_Grp", "UI_PriceTagItemBox_Grp", "UI_PriceTagPackageBox_Grp", "UI_PriceTagWarehouseRack_Grp" };
        var log = new StringBuilder();
        float y = 0;
        var barcodeField = typeof(UI_PriceTag).GetField("m_ShowBarcode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var flush = typeof(UI_PriceTag).GetMethod("FlushInstancedProperties", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        foreach (var n in names)
        {
            var guid = AssetDatabase.FindAssets(n + " t:Prefab").FirstOrDefault(g => Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(g)) == n);
            if (guid == null) { log.AppendLine(n + " not found"); continue; }
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
            var go = Object.Instantiate(prefab, root.transform);
            go.transform.localPosition = new Vector3(0, y, 0);
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = Vector3.one;
            var tag = go.GetComponentInChildren<UI_PriceTag>(true);
            if (tag != null && tag.m_InstancedRenderer != null)
            {
                float lx = Mathf.Abs(tag.m_InstancedRenderer.transform.lossyScale.x);
                if (lx > 1e-5f) go.transform.localScale = Vector3.one * (0.5f / lx);
                go.transform.position += (root.transform.position + new Vector3(0, y, 0)) - tag.m_InstancedRenderer.bounds.center;
                log.AppendLine(n + " quad rot " + tag.m_InstancedRenderer.transform.rotation.eulerAngles);
            }
            y -= 0.3f;
            try
            {
                var items = (EItemType[])System.Enum.GetValues(typeof(EItemType));
                var item = items.FirstOrDefault(it => it != EItemType.None && tag.m_AtlasMap != null && tag.m_AtlasMap.GetItemIconIndex((int)it) >= 0);
                tag.SetItemImage(item);
                tag.SetPriceText(12.99f);
                tag.SetAmountText(24);
                if (barcodeField != null && tag.m_InstancedShowsBarcode) barcodeField.SetValue(tag, true);
                flush?.Invoke(tag, null);
                tag.SetVisible(true);
                if (tag.m_InstancedRenderer) tag.m_InstancedRenderer.enabled = true;
                log.AppendLine(n + " ok, icon item " + item);
            }
            catch (System.Exception e) { log.AppendLine(n + " failed: " + e.Message); }
        }
        var camGo = new GameObject("RipFix_PriceTagCam");
        camGo.transform.SetParent(root.transform, false);
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.3f, 0.32f, 0.36f);
        cam.orthographic = true;
        cam.orthographicSize = 0.85f;
        cam.nearClipPlane = 0.01f; cam.farClipPlane = 10f;
        // tags face the camera from either side; try both and keep the one with content
        foreach (var side in new[] { -1f, 1f })
        {
            camGo.transform.position = root.transform.position + new Vector3(0, -0.6f, side * 2f);
            camGo.transform.rotation = Quaternion.LookRotation(new Vector3(0, 0, -side));
            var rt = new RenderTexture(1200, 1200, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            cam.targetTexture = rt; cam.Render();
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(1200, 1200, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1200, 1200), 0, 0); tex.Apply();
            RenderTexture.active = prev; cam.targetTexture = null;
            File.WriteAllBytes(Path.Combine(OutDir, side < 0 ? "pricetag_preview_a.png" : "pricetag_preview_b.png"), tex.EncodeToPNG());
            Object.Destroy(tex); rt.Release();
        }
        Object.Destroy(root);
        File.WriteAllText(Path.Combine(OutDir, "pricetag_preview_log.txt"), log.ToString());
        Debug.Log("[RipFix] Price tag preview written");
    }

    static string GetPath(Transform t)
    {
        var parts = new List<string>();
        while (t != null && t.gameObject != s_Root) { parts.Add(t.name); t = t.parent; }
        parts.Reverse();
        return string.Join("/", parts);
    }
}
