using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.Tilemaps;

// 一键修复：瓦片材质（粉色）、按 64 网格重切图、重建 Tile 与调色板、清空画坏的地图
public static class RpgTileFixer
{
    const string SPR = "Assets/Sprites";
    const string TILE_DIR = "Assets/Sprites/Tiles";
    const string PALETTE = "Assets/Sprites/Scenes 1/Grass Tiles.prefab";

    static readonly string[] Sheets = { "Tilemap_Flat.png", "Tilemap_Elevation.png", "Torch_Red.png" };
    const int Cell = 64;

    [MenuItem("工具/① 修复瓦片（材质+重切+清空地图）")]
    public static void RunAll()
    {
        try
        {
            foreach (var s in Sheets)
            {
                try { Reslice(s); }
                catch (System.Exception e) { Debug.LogError($"[fixer] 重切 {s} 失败: {e}"); }
            }
            FixMaterials();
            var made = RebuildTiles();
            RebuildPalette(made);
            ClearMaps();

            var scene = EditorSceneManager.GetActiveScene();
            if (scene.IsValid() && scene.isDirty) EditorSceneManager.SaveScene(scene);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[RpgTileFixer] 完成：重切 {Sheets.Length} 张图，生成 {made.Values.Sum(v => v.Count)} 个 Tile，已清空地图（Ctrl+Z 可撤销）。");
            EditorUtility.DisplayDialog("修复完成",
                "① 瓦片材质已改为 Sprite-Lit-Default（粉色消失）\n" +
                "② 三张瓦片图已按 64×64 网格重切\n" +
                "③ Tile 资产和调色板已重建\n" +
                "④ 地图已清空（Ctrl+Z 可撤销清空）\n\n" +
                "打开 Window → 2D → Tile Palette，选 Grass Tiles 重新画。", "好");
        }
        catch (System.Exception e)
        {
            Debug.LogError("[RpgTileFixer] 整体失败: " + e);
            EditorUtility.DisplayDialog("出错了", e.Message + "\n\n详情看 Console。", "好");
        }
    }

    // ---------- 1. 重切 ----------
    static void Reslice(string file)
    {
        string path = SPR + "/" + file;
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) { Debug.LogError("[fixer] 找不到导入器: " + path); return; }

        int w, h;
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (tex != null) { w = tex.width; h = tex.height; }
        else
        {
            var probe = new Texture2D(2, 2);
            probe.LoadImage(File.ReadAllBytes(Path.Combine(Directory.GetCurrentDirectory(), path)));
            w = probe.width; h = probe.height;
            Object.DestroyImmediate(probe);
        }

        // 先改导入设置并让 Unity 重新导入一次（此时它还不是 Multiple）
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Multiple;
        ti.spritePixelsPerUnit = Cell;
        ti.filterMode = FilterMode.Point;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.maxTextureSize = 4096;
        ti.SaveAndReimport();

        // 再用官方 API 写入切片（新版接口，不是废弃的 spritesheet）
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dp = factory.GetSpriteEditorDataProviderFromObject(ti);
        dp.InitSpriteEditorDataProvider();

        int cols = w / Cell, rows = h / Cell;
        string baseName = Path.GetFileNameWithoutExtension(file);
        var rects = new SpriteRect[cols * rows];
        int i = 0;
        for (int row = 0; row < rows; row++)
        for (int col = 0; col < cols; col++)
        {
            rects[i++] = new SpriteRect
            {
                name = $"{baseName}_{row:00}_{col:00}",
                spriteID = GUID.Generate(),
                rect = new Rect(col * Cell, (rows - 1 - row) * Cell, Cell, Cell),
                alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f),
                border = Vector4.zero
            };
        }
        dp.SetSpriteRects(rects);
        dp.Apply();
        ti.SaveAndReimport();

        Debug.Log($"[fixer] {file} → {w}x{h}，切 {cols}x{rows}={cols * rows} 个");
    }

    // ---------- 2. 材质 ----------
    static void FixMaterials()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(
            "Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat");
        if (mat == null)
        {
            var g = AssetDatabase.FindAssets("Sprite-Lit-Default t:Material").FirstOrDefault();
            if (g != null) mat = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
        }
        if (mat == null) { Debug.LogError("[fixer] 找不到 Sprite-Lit-Default 材质"); return; }

        int n = 0;
        foreach (var r in Object.FindObjectsOfType<TilemapRenderer>(true))
        {
            Undo.RecordObject(r, "Fix Tilemap Material");
            r.sharedMaterial = mat;
            EditorUtility.SetDirty(r);
            n++;
        }
        Debug.Log($"[fixer] 已给 {n} 个 TilemapRenderer 设置材质");
    }

    // ---------- 3. 重建 Tile ----------
    static Dictionary<string, List<TileBase>> RebuildTiles()
    {
        var sheetPaths = new HashSet<string>(Sheets.Select(s => SPR + "/" + s));

        // 删掉由这几张图切出来的旧 Tile
        var toDelete = new List<string>();
        string absRoot = Path.Combine(Directory.GetCurrentDirectory(), SPR);
        foreach (var p in Directory.GetFiles(absRoot, "*.asset", SearchOption.AllDirectories))
        {
            string ap = p.Replace('\\', '/');
            int idx = ap.IndexOf("/Assets/", System.StringComparison.OrdinalIgnoreCase);
            if (idx >= 0) ap = ap.Substring(idx + 1);
            if (!ap.StartsWith("Assets/")) continue;
            var t = AssetDatabase.LoadAssetAtPath<TileBase>(ap);
            if (!(t is Tile tile) || tile.sprite == null) continue;
            if (sheetPaths.Contains(AssetDatabase.GetAssetPath(tile.sprite.texture))) toDelete.Add(ap);
        }
        foreach (var p in toDelete) AssetDatabase.DeleteAsset(p);
        Debug.Log($"[fixer] 删除旧 Tile {toDelete.Count} 个");

        if (!AssetDatabase.IsValidFolder(TILE_DIR)) AssetDatabase.CreateFolder(SPR, "Tiles");

        var result = new Dictionary<string, List<TileBase>>();
        foreach (var s in Sheets)
        {
            string path = SPR + "/" + s;
            string prefix = Path.GetFileNameWithoutExtension(s);
            var list = new List<TileBase>();
            foreach (var sp in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(x => x.name))
            {
                var tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = sp;
                tile.color = Color.white;
                tile.colliderType = Tile.ColliderType.Sprite;
                string ap = $"{TILE_DIR}/{prefix}_{sp.name}.asset";
                AssetDatabase.CreateAsset(tile, ap);
                list.Add(tile);
            }
            result[prefix] = list;
            Debug.Log($"[fixer] {prefix}: 生成 {list.Count} 个 Tile");
        }
        AssetDatabase.SaveAssets();
        return result;
    }

    // ---------- 4. 调色板 ----------
    static void RebuildPalette(Dictionary<string, List<TileBase>> made)
    {
        if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), PALETTE)))
        {
            Debug.LogWarning("[fixer] 没有调色板 prefab，跳过");
            return;
        }

        var root = PrefabUtility.LoadPrefabContents(PALETTE);
        try
        {
            var tm = root.GetComponentInChildren<Tilemap>(true);
            if (tm == null) { Debug.LogWarning("[fixer] 调色板里没有 Tilemap"); return; }
            tm.ClearAllTiles();

            int row = 0;
            foreach (var kv in made)
            {
                if (kv.Value.Count == 0) continue;
                int cols = kv.Key == "Tilemap_Elevation" ? 4 : (kv.Key == "Torch_Red" ? 21 : 10);
                for (int i = 0; i < kv.Value.Count; i++)
                    tm.SetTile(new Vector3Int(i % cols, -(row + i / cols), 0), kv.Value[i]);
                row += Mathf.CeilToInt(kv.Value.Count / (float)cols) + 1;
            }
            PrefabUtility.SaveAsPrefabAsset(root, PALETTE);
            Debug.Log("[fixer] 调色板已重建");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    // ---------- 5. 清空地图 ----------
    static void ClearMaps()
    {
        int n = 0;
        foreach (var tm in Object.FindObjectsOfType<Tilemap>(true))
        {
            Undo.RecordObject(tm, "Clear Tilemap");
            tm.ClearAllTiles();
            EditorUtility.SetDirty(tm);
            n++;
        }
        Debug.Log($"[fixer] 清空 {n} 个 Tilemap");
    }
}
