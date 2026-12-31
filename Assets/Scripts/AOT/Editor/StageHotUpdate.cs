using System.IO;
using HybridCLR.Editor;
using UnityEditor;
using UnityEngine;

namespace NewCq.AOT.Editor
{
    internal static class StageHotUpdate
    {
        [MenuItem("NewCq/AOT/Stage DLLs for YooAsset")]
        private static void Stage()
        {
            const string code = "Assets/ResourcesAB/Code";
            const string metadata = "Assets/ResourcesAB/AOTAssembly";
            var target = EditorUserBuildSettings.activeBuildTarget;
            var stripped = SettingsUtil.GetAssembliesPostIl2CppStripDir(target);
            var compiled = SettingsUtil.GetHotUpdateDllsOutputDirByTarget(target);
            var aot = SettingsUtil.AOTAssemblyNames;
            var hot = SettingsUtil.HotUpdateAssemblyNamesExcludePreserved;
            var files = aot.ConvertAll(name => Path.Combine(stripped, name));
            foreach (var name in hot)
            {
                files.Add(Path.Combine(compiled, name + ".dll"));
                files.Add(Path.Combine(compiled, name + ".pdb"));
            }
            foreach (var file in files)
                if (!File.Exists(file))
                    throw new FileNotFoundException($"Run HybridCLR Generate/All for {target} first: {file}", file);

            Directory.CreateDirectory(code);
            Directory.CreateDirectory(metadata);
            foreach (var name in hot)
            {
                var bytes = File.ReadAllBytes(Path.Combine(compiled, name + ".dll"));
                // Match GameUpdate.Decryption; symbols and AOT metadata remain unmodified.
                for (int i = 0; i < bytes.Length; i++)
                    bytes[i] ^= 135;
                File.WriteAllBytes(Path.Combine(code, name + ".dll.bytes"), bytes);
                File.Copy(Path.Combine(compiled, name + ".pdb"), Path.Combine(code, name + ".pdb.bytes"), true);
            }
            foreach (var name in aot)
                File.Copy(Path.Combine(stripped, name), Path.Combine(metadata, name + ".bytes"), true);
            File.WriteAllText(Path.Combine(metadata, "allaot.txt"), string.Join("|", aot) + "|");
            AssetDatabase.Refresh();
            Debug.Log($"[AOT] {target}: staged {files.Count} files for DefaultPackage.");
        }

        [MenuItem("NewCq/AOT/Rebuild Editor Simulation")]
        public static void RebuildSimulation()
        {
            YooAsset.EditorSimulateModeHelper.SimulateBuild("DefaultPackage");
        }
    }
}
