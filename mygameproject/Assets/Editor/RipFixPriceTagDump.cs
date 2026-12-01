// RipFix: one-shot diagnostic for the price tag shader rebuild.
// Runs once after compile when RipFixBackup/pricetag_request.txt exists; writes the atlas image and atlas map data.
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class RipFixPriceTagDump
{
    static RipFixPriceTagDump()
    {
        EditorApplication.delayCall += Run;
    }

    static void Run()
    {
        string dir = Path.Combine(Path.GetDirectoryName(Application.dataPath), "RipFixBackup");
        string req = Path.Combine(dir, "pricetag_request.txt");
        if (!File.Exists(req)) return;
        File.Delete(req);
        var sb = new StringBuilder();

        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath("b0291dbabdc76a94c8572d39cc2ec503"));
        if (tex != null)
        {
            sb.AppendLine("Atlas: " + AssetDatabase.GetAssetPath(tex) + " " + tex.width + "x" + tex.height + " " + tex.format);
            var rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(tex, rt);
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var o = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
            o.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0); o.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(dir, "pricetag_atlas.png"), o.EncodeToPNG());
            Object.DestroyImmediate(o);
        }
        else sb.AppendLine("Atlas texture not found");

        foreach (var guid in AssetDatabase.FindAssets("t:PriceTagAtlasMap"))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var map = AssetDatabase.LoadAssetAtPath<PriceTagAtlasMap>(path);
            sb.AppendLine("Map: " + path);
            sb.AppendLine(EditorJsonUtility.ToJson(map, true));
        }

        int n = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab"))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null) continue;
            foreach (var tag in go.GetComponentsInChildren<UI_PriceTag>(true))
            {
                if (n++ > 12) break;
                sb.AppendLine("PriceTag in " + path + " / " + tag.name);
                sb.AppendLine(EditorJsonUtility.ToJson(tag, true));
                if (tag.m_InstancedRenderer != null)
                {
                    var t = tag.m_InstancedRenderer.transform;
                    var mf = tag.m_InstancedRenderer.GetComponent<MeshFilter>();
                    sb.AppendLine("  renderer " + t.name + " lossyScale=" + t.lossyScale + " localScale=" + t.localScale +
                        " mesh=" + (mf && mf.sharedMesh ? mf.sharedMesh.name + " bounds " + mf.sharedMesh.bounds : "none") +
                        " mat=" + (tag.m_InstancedRenderer.sharedMaterial ? tag.m_InstancedRenderer.sharedMaterial.name : "none"));
                    if (mf && mf.sharedMesh)
                        sb.AppendLine("  verts " + string.Join(" ", mf.sharedMesh.vertices.Select(v => v.ToString("F3"))) + " uvs " + string.Join(" ", mf.sharedMesh.uv.Select(v => v.ToString("F2"))));
                }
            }
        }
        File.WriteAllText(Path.Combine(dir, "pricetag_dump.txt"), sb.ToString());
        Debug.Log("[RipFix] Price tag dump written");
    }
}
