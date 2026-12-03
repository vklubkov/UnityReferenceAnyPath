#if UNITY_EDITOR

using System;
using System.IO;
using UnityEditor;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityObject = UnityEngine.Object;

namespace ReferenceAnyPath {
    public static class AssetTraits {
        public const int None = IntFlag.None;
        public const int GuidString = IntFlag.Bit0;
        public const int AssetName = IntFlag.Bit1;
        public const int AssetTypeName = IntFlag.Bit2;
        public const int AbsolutePath = IntFlag.Bit3;
        public const int RelativePath = IntFlag.Bit4;
        public const int SystemPaths = AbsolutePath | RelativePath;
        public const int AssetPath = IntFlag.Bit5;
        public const int Asset = IntFlag.Bit6;
        public const int Extensions = IntFlag.Bit7;
        public const int PackagePath = IntFlag.Bit8;
        public const int EditorPaths = SystemPaths | AssetPath | PackagePath;
        public const int RuntimePath = IntFlag.Bit9;
        public const int ShortPath = IntFlag.Bit10;
        public const int SceneName = IntFlag.Bit11;
        public const int BuildIndex = IntFlag.Bit12;
        public const int Link = IntFlag.Bit13;
    }

    public readonly ref struct AssetDetails {
        struct Parser {
            int _assetTraits;

            public string GuidString { get; private set; }
            public string AssetName { get; private set; }
            public string AssetTypeName { get; private set; }
            public string[] Extensions { get; private set; }
            public string AbsolutePath { get; private set; }
            public string RelativePath { get; private set; }
            public string AssetPath { get; private set; }
            public UnityObject Asset { get; private set; }
            public string PackagePath { get; private set; }
            public string RuntimePath { get; private set; }
            public string ShortPath { get; private set; }
            public string SceneName { get; private set; }
            public int BuildIndex { get; private set; }
            public UnityObject Link { get; private set; }

            public void Parse(int assetTraits, UnityObject asset, int pathTraits) {
                BuildIndex = -1;

                _assetTraits = assetTraits;
                Asset = asset;

                if (_assetTraits is AssetTraits.None or AssetTraits.Asset)
                    return; // Nothing to do

                GuidString = GetGuidString(assetTraits, asset);
                AssetName = GetAssetName(assetTraits, Asset);
                AssetTypeName = GetAssetTypeName(assetTraits, Asset);
                AssetPath = GetAssetPath(assetTraits, Asset);
                Extensions = GetExtension(assetTraits, AssetPath);
                AbsolutePath = GetAbsolutePath(assetTraits, AssetPath);
                RelativePath = GetRelativePath(assetTraits, AbsolutePath);
                PackagePath = GetPackagePath(assetTraits, AssetPath);
                GetRuntimePath(assetTraits, pathTraits);
                Link = GetLink(assetTraits, Asset);
            }

            static string GetGuidString(int assetTraits, UnityObject asset) {
                if (asset == null)
                    return null;

                if (assetTraits == AssetTraits.None)
                    return null;

                if (assetTraits.HasNo(AssetTraits.GuidString))
                    return null;

                if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(asset, out var guidString, out _))
                    return null;

                if (string.IsNullOrEmpty(guidString))
                    return null;

                return guidString;
            }

            static string GetAssetName(int assetTraits, UnityObject asset) {
                if (asset == null)
                    return null;

                if (assetTraits == AssetTraits.None)
                    return null;

                if (assetTraits.HasNo(AssetTraits.AssetName))
                    return null;

                return asset.name;
            }

            static string GetAssetTypeName(int assetTraits, UnityObject asset) {
                if (asset == null)
                    return null;

                if (assetTraits == AssetTraits.None)
                    return null;

                if (assetTraits.HasNo(AssetTraits.AssetTypeName))
                    return null;

                return asset.GetType().Name;
            }

            static string GetAssetPath(int assetTraits, UnityObject asset) {
                if (asset == null)
                    return null;

                if (assetTraits == AssetTraits.None)
                    return null;

                if (assetTraits.HasNo(AssetTraits.EditorPaths |
                                      AssetTraits.RuntimePath |
                                      AssetTraits.ShortPath |
                                      AssetTraits.SceneName |
                                      AssetTraits.BuildIndex)) {
                    return null;
                }

                return AssetDatabase.GetAssetPath(asset);
            }

            static string[] GetExtension(int assetTraits, string assetPath) {
                if (assetPath == null)
                    return null;

                if (assetTraits.HasNo(AssetTraits.Extensions))
                    return null;

                return assetPath.GetAllExtensionsFromPath();
            }

            static string GetAbsolutePath(int assetTraits, string assetPath) {
                if (assetPath == null)
                    return null;

                if (assetTraits.HasNo(AssetTraits.SystemPaths))
                    return null;

#if UNITY_6000_5_OR_NEWER
                return FileUtil.PathToAbsolutePath(assetPath);
#else
                return Path.GetFullPath(assetPath).UnifySeparators();
#endif
            }

            static string GetRelativePath(int assetTraits, string absolutePath) {
                if (absolutePath == null)
                    return null;

                if (assetTraits.HasNo(AssetTraits.RelativePath))
                    return null;

                return Path.GetRelativePath(UnityPathExtensions.ProjectPath, absolutePath)
                    .UnifySeparators()
                    .CollapseSeparators();
            }

            static string GetPackagePath(int assetTraits, string assetPath) {
                if (string.IsNullOrEmpty(assetPath))
                    return null;

                if (assetTraits.HasNo(AssetTraits.PackagePath))
                    return null;

                if (PackageInfo.FindForAssetPath(assetPath) == null)
                    return null;

                return assetPath;
            }

            void GetRuntimePath(int assetTraits, int pathTraits) {
                var assetPath = AssetPath;
                if (AssetPath == null)
                    return;

                if (assetTraits.HasNo(AssetTraits.RuntimePath |
                                      AssetTraits.ShortPath |
                                      AssetTraits.SceneName |
                                      AssetTraits.BuildIndex)) {
                    return;
                }

                var canBeScene = pathTraits.Has(PathTraits.Scene);
                if (!canBeScene && assetTraits.HasNo(AssetTraits.RuntimePath))
                    return;

                if (!DoesAssetExist(assetPath, pathTraits))
                    return;

                var canBeStreamingAsset = pathTraits.Has(PathTraits.StreamingAsset);
                var canBeResource = pathTraits.Has(PathTraits.Resource);
                var isRestricted = canBeScene || canBeStreamingAsset || canBeResource;

                // If the asset is a scene, it can neither be a StreamingAsset nor a Resource.
                var buildIndex = GetScenePathFromAssetPath(assetPath);
                if (buildIndex != -1) {
                    RuntimePath = !isRestricted || canBeScene ? assetPath : null;

                    if (assetTraits.HasAnyOf(AssetTraits.ShortPath | AssetTraits.SceneName)) {
                        var tempPath = assetPath;
                        if (tempPath.StartsWith("Assets/"))
                            tempPath = tempPath.Substring(startIndex: "Assets/".Length);

                        var parentPath = Path.GetDirectoryName(tempPath).UnifySeparators();
                        SceneName = Path.GetFileNameWithoutExtension(tempPath);
                        ShortPath = string.IsNullOrEmpty(parentPath)
                            ? SceneName
                            : parentPath + "/" + SceneName;
                    }

                    BuildIndex = buildIndex;
                    return;
                }

                // If the asset is a StreamingAsset, it can't be a Resource.
                var streamingAssetPath = GetStreamingAssetPath(assetPath);
                if (streamingAssetPath != null) {
                    RuntimePath = !isRestricted || canBeStreamingAsset ? streamingAssetPath : null;
                    return;
                }

                // Now it only can be a resource or not a runtime asset at all.
                var resourcePath = GetResourcePath(assetPath);
                if (resourcePath != null) {
                    RuntimePath = !isRestricted || canBeResource ? resourcePath : null;
                    // ReSharper disable once RedundantJumpStatement
                    return;
                }

                // Not a runtime asset
            }

            static bool DoesAssetExist(string unpackedAssetPath, int pathTraits) {
                if (string.IsNullOrEmpty(unpackedAssetPath))
                    return false;

                if (!AssetDatabase.AssetPathExists(unpackedAssetPath))
                    return false;

                if (pathTraits.Has(PathTraits.Folder) && AssetDatabase.IsValidFolder(unpackedAssetPath))
                    return true;

                if (pathTraits.Has(PathTraits.File) && !AssetDatabase.IsValidFolder(unpackedAssetPath))
                    return true;

                return false;
            }

            static int GetScenePathFromAssetPath(string assetPath) {
                if (string.IsNullOrEmpty(assetPath))
                    return -1;

                if (!assetPath.EndsWith(".unity"))
                    return -1;

                var scenes = EditorBuildSettings.scenes;

                // ReSharper disable once ForCanBeConvertedToForeach
                // ReSharper disable once LoopCanBeConvertedToQuery
                for (var i = 0; i < scenes.Length; i++) {
                    var scene = scenes[i];
                    if (!scene.enabled)
                        continue;

                    if (scene.path != assetPath)
                        continue;

                    return i;
                }

                return -1;
            }

            static string GetStreamingAssetPath(string assetPath) {
                const string streamingAssetsFolder = "Assets/StreamingAssets";
                const string streamingAssetsFolderWithSeparator = streamingAssetsFolder + "/";

                if (assetPath == streamingAssetsFolder)
                    return ""; // The StreamingAssets folder itself

                if (!assetPath.StartsWith(streamingAssetsFolderWithSeparator))
                    return null; // Not a streaming asset

                return assetPath.Substring(startIndex: streamingAssetsFolderWithSeparator.Length); // A streaming asset
            }

            static string GetResourcePath(string assetPath) {
                if (assetPath.Contains("/Editor/") || assetPath.EndsWith("/Editor"))
                    return null; // Resources in the Editor folder are not included in the build

                var index = assetPath.IndexOf("/Resources/", StringComparison.Ordinal);
                if (index == -1)
                    return assetPath.EndsWith("/Resources") ? "" : null; // ? Resources folder itself : Not a resource

                if (assetPath.EndsWith(".a") ||
                    assetPath.EndsWith(".aar") ||
                    assetPath.EndsWith(".bc") ||
                    assetPath.EndsWith(".c") ||
                    assetPath.EndsWith(".cc") ||
                    assetPath.EndsWith(".cpp") ||
                    assetPath.EndsWith(".dll") ||
                    assetPath.EndsWith(".def") ||
                    assetPath.EndsWith(".dylib") ||
                    assetPath.EndsWith(".h") ||
                    assetPath.EndsWith(".jar") ||
                    assetPath.EndsWith(".jslib") ||
                    assetPath.EndsWith(".jspre") ||
                    assetPath.EndsWith(".m") ||
                    assetPath.EndsWith(".mm") ||
                    assetPath.EndsWith(".prx") ||
                    assetPath.EndsWith(".rpl") ||
                    assetPath.EndsWith(".so") ||
                    assetPath.EndsWith(".sprx") ||
                    assetPath.EndsWith(".suprx") ||
                    assetPath.EndsWith(".swift") ||
                    assetPath.EndsWith(".winmd") ||
                    assetPath.EndsWith(".xcframework") ||
                    assetPath.EndsWith(".xex") ||
                    assetPath.EndsWith(".xib") ||
                    assetPath.EndsWith(".androidlib") ||
                    assetPath.EndsWith(".bundle") ||
                    assetPath.EndsWith(".framework") ||
                    assetPath.EndsWith(".plugin")) {
                    // These files are not treated as Resources when in the Resources folder.
                    // https://docs.unity.com/engine/latest/manual/programming-environment/plug-ins/plug-in-inspector
                    return null;
                }

                var resourcePath = assetPath.Substring(startIndex: index + "/Resources/".Length);
                if (!AssetDatabase.IsValidFolder(assetPath))
                    resourcePath = RemoveExtension(resourcePath);

                return resourcePath; // A normal resource

                static string RemoveExtension(string path) => Path.ChangeExtension(path, null).UnifySeparators();
            }

            static UnityObject GetLink(int assetTraits, UnityObject asset) {
                if (asset == null)
                    return null;

                if (assetTraits.HasNo(AssetTraits.Link))
                    return null;

                return asset;
            }
        }

        public static AssetDetails Query(int assetTraits, string assetPath, int pathTraits = PathTraits.None) {
            if (string.IsNullOrEmpty(assetPath))
                return new(assetTraits, null, pathTraits);

            if (Path.IsPathRooted(assetPath)) // AssetDatabase outputs a warning when used with rooted paths
                return new(assetTraits, null, pathTraits);

            var asset = AssetDatabase.LoadAssetAtPath<UnityObject>(assetPath);
            return new(assetTraits, asset, pathTraits);
        }

        public static AssetDetails Query(
            int assetTraits, UnityObject asset, int pathTraits = PathTraits.None) =>
                new(assetTraits, asset, pathTraits);

        public string GuidString { get; }
        public string AssetName { get; }
        public string AssetTypeName { get; }
        public string[] Extensions { get; }
        public string AbsolutePath { get; }
        public string RelativePath { get; }
        public string AssetPath { get; }
        public UnityObject Asset { get; }
        public string PackagePath { get; }
        public string RuntimePath { get; }
        public string ShortPath { get; }
        public string SceneName { get; }
        public int BuildIndex { get; }
        public UnityObject Link { get; }

        AssetDetails(int assetTraits, UnityObject asset, int pathTraits) {
            var parser = new Parser();
            parser.Parse(assetTraits, asset, pathTraits);

            Asset = parser.Asset;
            GuidString = parser.GuidString;
            AssetName = parser.AssetName;
            AssetTypeName = parser.AssetTypeName;
            AssetPath = parser.AssetPath;
            Extensions = parser.Extensions;
            AbsolutePath = parser.AbsolutePath;
            RelativePath = parser.RelativePath;
            PackagePath = parser.PackagePath;
            RuntimePath = parser.RuntimePath;
            ShortPath = parser.ShortPath;
            SceneName = parser.SceneName;
            BuildIndex = parser.BuildIndex;
            Link = parser.Link;
        }
    }
}

#endif