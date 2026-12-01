// RipFix diagnostics: dumps the phone app button UI setup to RipFixBackup/phone_ui_dump.txt.
// Menu: Tools > RipFix > Dump Phone UI (works best in Play mode with the phone open).
#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class RipFixDiagnostics
{
    [MenuItem("Tools/RipFix/Dump Phone UI")]
    static void DumpPhoneUI()
    {
        var sb = new StringBuilder();
        foreach (var rt in Resources.FindObjectsOfTypeAll<RectTransform>())
        {
            if (rt.gameObject.scene.name == null) continue; // skip assets
            if (!rt.name.StartsWith("PhoneButtonGrp_Restock") && !rt.name.StartsWith("PhoneButtonGrp_Setting")) continue;
            Dump(rt, sb, "");
        }
        string path = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "RipFixBackup", "phone_ui_dump.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllText(path, sb.ToString());
        Debug.Log("[RipFix] Phone UI dump written to " + path);
    }

    static void Dump(RectTransform rt, StringBuilder sb, string indent)
    {
        sb.AppendLine($"{indent}{rt.name} active={rt.gameObject.activeInHierarchy} size={rt.rect.size} sizeDelta={rt.sizeDelta} " +
                      $"anchorMin={rt.anchorMin} anchorMax={rt.anchorMax} pos={rt.anchoredPosition} scale={rt.localScale} lossy={rt.lossyScale}");
        foreach (var c in rt.GetComponents<Component>())
        {
            if (c is RectTransform) continue;
            sb.Append($"{indent}   [{c.GetType().FullName}]");
            if (c is Image img)
            {
                sb.Append($" type={img.type} preserveAspect={img.preserveAspect} useSpriteMesh={img.useSpriteMesh} color={img.color} ppuMult={img.pixelsPerUnitMultiplier}");
                if (img.sprite != null)
                {
                    var s = img.sprite;
                    sb.Append($" sprite='{s.name}' rect={s.rect} textureRect={SafeTexRect(s)} border={s.border} ppu={s.pixelsPerUnit} pivot={s.pivot} packed={s.packed}");
                    if (s.texture != null) sb.Append($" tex='{s.texture.name}' {s.texture.width}x{s.texture.height} path={AssetDatabase.GetAssetPath(s.texture)}");
                }
                if (img.material != null) sb.Append($" material='{img.material.name}' shader='{img.material.shader.name}'");
            }
            if (c is LayoutGroup || c is LayoutElement || c is ContentSizeFitter || c is AspectRatioFitter)
                sb.Append(" " + JsonUtility.ToJson(c));
            sb.AppendLine();
        }
        foreach (Transform child in rt)
            if (child is RectTransform crt) Dump(crt, sb, indent + "    ");
    }

    static string SafeTexRect(Sprite s)
    {
        try { return s.textureRect.ToString(); } catch { return "n/a"; }
    }
}
#endif
