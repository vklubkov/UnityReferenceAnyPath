#if UNITY_EDITOR

using System;
using System.IO;
using UnityEditor;
using UnityObject = UnityEngine.Object;

namespace ReferenceAnyPath {
    public static class InputPathTraits {
        public const int None = IntFlag.None;
        public const int PackedPath = IntFlag.Bit0;
        public const int UnpackedPath = IntFlag.Bit1;
        public const int InputPaths = PackagePath | UnpackedPath;
        public const int Extensions = IntFlag.Bit2;
        public const int ExpandTilde = IntFlag.Bit3;
        public const int ExpandEnvVariables = IntFlag.Bit4;
        public const int ExpandSymlinks = IntFlag.Bit5;
        public const int ExpandAll = ExpandTilde | ExpandEnvVariables | ExpandSymlinks;
        public const int AbsolutePath = IntFlag.Bit6;
        public const int RelativePath = IntFlag.Bit7;
        public const int SystemPaths = AbsolutePath | RelativePath;
        public const int AssetPath = IntFlag.Bit8;
        public const int Asset = IntFlag.Bit9;
        public const int PackagePath = IntFlag.Bit10;
        public const int EditorPaths = SystemPaths | AssetPath | PackagePath;
    }

    public readonly ref struct InputPathDetails {
        struct Parser {
            int _inputPathTraits;

            public string PackedPath { get; private set; }
            public string UnpackedPath { get; private set; }
            public string[] Extension { get; private set; }
            public string AbsolutePath { get; private set; }
            public string RelativePath { get; private set; }
            public string AssetPath { get; private set; }
            public UnityObject Asset { get; private set; }
            public string PackagePath { get; private set; }

            public void Parse(int inputPathTraits, string packedInputPath) {
                _inputPathTraits = inputPathTraits;
                PackedPath = packedInputPath;

                if (_inputPathTraits is InputPathTraits.None or InputPathTraits.PackedPath)
                    return; // Nothing to do

                ParseInputPath();
            }

            void ParseInputPath() {
                GetUnpackedInputPathWithUnifiedSeparators();
                if (TryNullForUnpackedInputPath())
                    return; // When null - nothing to do

                if (TryEmptyForUnpackedInputPath())
                    return; // When empty - can only be the project path

                if (TryAssetForUnpackedInputPath())
                    return; // Can point to an asset already

                GetAbsolutePath();
                GetRelativePath();
                if (TryEmptyForRelativePath())
                    return; // When empty - can only be the project path

                if (TryAssetForRelativePath())
                    return; // Can still point to an asset

                GetPackagePathFromAbsolutePath();
                if (TryAssetForPackagePath())
                    // ReSharper disable once RedundantJumpStatement to keep the code uniform
                    return; // Can still point to an asset

                // A system path (valid or invalid)
                Extension = AbsolutePath?.GetAllExtensionsFromPath();
            }

            void GetUnpackedInputPathWithUnifiedSeparators() =>
                UnpackedPath = PackedPath.UnpackSerialized(allowEmpty: true).UnifySeparators();

            bool TryNullForUnpackedInputPath() => UnpackedPath == null;

            bool TryEmptyForUnpackedInputPath() {
                if (UnpackedPath != "")
                    return false;

                AbsolutePath = UnityPathExtensions.ProjectPath;
                RelativePath = "";
                Extension = Array.Empty<string>();
                return true;
            }

            bool TryAssetForUnpackedInputPath() {
                var assetTraits = AssetTraits.Asset;
                assetTraits.SetIfAllOf(AssetTraits.AssetPath, _inputPathTraits, InputPathTraits.AssetPath);
                assetTraits.SetIfAllOf(AssetTraits.Extensions, _inputPathTraits, InputPathTraits.Extensions);
                assetTraits.SetIfAllOf(AssetTraits.AbsolutePath, _inputPathTraits, InputPathTraits.AbsolutePath);
                assetTraits.SetIfAllOf(AssetTraits.RelativePath, _inputPathTraits, InputPathTraits.RelativePath);
                assetTraits.SetIfAllOf(AssetTraits.PackagePath, _inputPathTraits, InputPathTraits.PackagePath);
                var assetDetails = AssetDetails.Query(assetTraits, UnpackedPath);
                Asset = assetDetails.Asset;
                if (Asset == null)
                    return false;

                AssetPath = assetDetails.AssetPath;
                Extension = assetDetails.Extensions;
                AbsolutePath = assetDetails.AbsolutePath;
                RelativePath = assetDetails.RelativePath;
                PackagePath = assetDetails.PackagePath;
                return true;
            }

            void GetAbsolutePath() {
                if (UnpackedPath == null) {
                    AbsolutePath = null;
                    return;
                }

                if (UnpackedPath == "") {
                    AbsolutePath = UnityPathExtensions.ProjectPath;
                    return;
                }

                var expandedPath = UnpackedPath;

                if (_inputPathTraits.Has(InputPathTraits.ExpandTilde))
                    expandedPath = ExpandTilde(expandedPath);

                if (_inputPathTraits.Has(InputPathTraits.ExpandEnvVariables))
                    expandedPath = ExpandEnvironmentVariables(expandedPath);

                if (_inputPathTraits.Has(InputPathTraits.ExpandSymlinks))
                    expandedPath = ExpandSymlinks(expandedPath);

                AbsolutePath = GetFullPath(expandedPath);
                return;

                static string ExpandTilde(string path) {
                    if (path == null)
                        return null;

                    if (!path.StartsWith("~/") && path != "~")
                        return path;

                    var userProfile = GetPath(Environment.SpecialFolder.UserProfile);
                    if (userProfile == null)
                        return path;

                    var pathWithoutTilde = path[1..];
                    if (pathWithoutTilde == "")
                        return userProfile;

                    return userProfile + pathWithoutTilde;

                    // Returns the path to the specified special folder or null if the folder is not available.
                    // Note: not all special folders are available on all platforms.
                    static string GetPath(Environment.SpecialFolder folder) {
                        try {
                            var path = Environment.GetFolderPath(folder).UnifySeparators();
                            return path == "" ? null : path;
                        }
                        catch {
                            return null;
                        }
                    }
                }

                static string ExpandEnvironmentVariables(string path) {
                    if (string.IsNullOrEmpty(path))
                        return path;

                    try {
                        return Environment.ExpandEnvironmentVariables(path).UnifySeparators();
                    }
                    catch {
                        return path;
                    }
                }

                static string ExpandSymlinks(string path) {
                    // TODO: expand symlinks
                    return path;
                }

                static string GetFullPath(string path) {
                    try {
                        if (path == null)
                            return null;

#if UNITY_EDITOR_WIN
                        return Path.GetFullPath(path, UnityPathExtensions.ProjectPath).UnifySeparators();
#else
                        try {
                            return Path.GetFullPath(path, UnityPathExtensions.ProjectPath).UnifySeparators();
                        }
                        catch (ArgumentException e) {
                            // On non-Windows platforms, non-existent UNC paths throw
                            // while existing UNC paths are considered UNIX paths.
                            // The code below converts a non-existent UNC path into
                            // a UNIX path and runs Path.GetFullPath on it again.
                            if (!e.Message.Contains("UNC"))
                                throw;

                            if (path.Length < 2)
                                throw;

                            if (path[0] is not '/')
                                throw;

                            if (path[1] is not '/')
                                throw;

                            path = path.Remove(startIndex: 0, count: 1);

                            return Path.GetFullPath(path, UnityPathExtensions.ProjectPath).UnifySeparators();
                        }
#endif
                    }
                    catch {
                        return path;
                    }
                }
            }

            void GetRelativePath() {
                RelativePath = GetRelativePath(AbsolutePath);
                return;

                // ReSharper disable once LocalFunctionHidesMethod because I don't want to rename
                string GetRelativePath(string path) {
                    if (path == null)
                        return null;

                    try {
                        return Path.GetRelativePath(UnityPathExtensions.ProjectPath, path)
                            .UnifySeparators()
                            .CollapseSeparators();
                    }
                    catch {
                        return path;
                    }
                }
            }

            bool TryEmptyForRelativePath() {
                if (RelativePath != "")
                    return false;

                AbsolutePath = UnityPathExtensions.ProjectPath;
                Extension = Array.Empty<string>();
                return true;
            }

            bool TryAssetForRelativePath() {
                var assetTraits = AssetTraits.Asset;
                assetTraits.SetIfAllOf(AssetTraits.AssetPath, _inputPathTraits, InputPathTraits.AssetPath);
                assetTraits.SetIfAllOf(AssetTraits.Extensions, _inputPathTraits, InputPathTraits.Extensions);
                assetTraits.SetIfAllOf(AssetTraits.AbsolutePath, _inputPathTraits, InputPathTraits.AbsolutePath);
                assetTraits.SetIfAllOf(AssetTraits.PackagePath, _inputPathTraits, InputPathTraits.PackagePath);
                var assetDetails = AssetDetails.Query(assetTraits, RelativePath);
                Asset = assetDetails.Asset;
                if (Asset == null)
                    return false;

                AssetPath = assetDetails.AssetPath;
                Extension = assetDetails.Extensions;
                AbsolutePath = assetDetails.AbsolutePath;
                PackagePath = assetDetails.PackagePath;
                return true;
            }

            void GetPackagePathFromAbsolutePath() {
                if (_inputPathTraits.HasNo(InputPathTraits.PackagePath))
                    return;

                PackagePath = FileUtil.GetLogicalPath(AbsolutePath);

                if (Path.IsPathRooted(PackagePath))
                    PackagePath = null;
            }

            bool TryAssetForPackagePath() {
                var assetTraits = AssetTraits.Asset;
                assetTraits.SetIfAllOf(AssetTraits.AssetPath, _inputPathTraits, InputPathTraits.AssetPath);
                assetTraits.SetIfAllOf(AssetTraits.Extensions, _inputPathTraits, InputPathTraits.Extensions);
                var assetDetails = AssetDetails.Query(assetTraits, PackagePath);
                Asset = assetDetails.Asset;
                if (Asset == null)
                    return false;

                AssetPath = assetDetails.AssetPath;
                Extension = assetDetails.Extensions;
                return true;
            }
        }

        public static InputPathDetails Query(
            int traits, string packedInputPath) =>
                new(traits, packedInputPath);

        public string PackedInputPath { get; }
        public string UnpackedInputPath { get; }
        public string[] Extensions { get; }
        public string AbsolutePath { get; }
        public string RelativePath { get; }
        public string AssetPath { get; }
        public UnityObject Asset { get; }
        public string PackagePath { get; }

        InputPathDetails(int inputPathTraits, string packedInputPath) {
            var parser = new Parser();
            parser.Parse(inputPathTraits, packedInputPath);

            PackedInputPath = parser.PackedPath;
            UnpackedInputPath = parser.UnpackedPath;
            Extensions = parser.Extension;
            AbsolutePath = parser.AbsolutePath;
            RelativePath = parser.RelativePath;
            AssetPath = parser.AssetPath;
            Asset = parser.Asset;
            PackagePath = parser.PackagePath;
        }
    }
}

#endif