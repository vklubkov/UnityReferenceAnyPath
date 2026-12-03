#if UNITY_EDITOR

using System.IO;
using UnityEditor;
using UnityObject = UnityEngine.Object;

namespace ReferenceAnyPath {
    public static class Details {
        public static string GetAbsolutePath(this string packedInputPath) =>
            InputPathDetails.Query(InputPathTraits.AbsolutePath, packedInputPath).AbsolutePath;

        public static string GetRelativePath(this string packedInputPath) =>
            InputPathDetails.Query(InputPathTraits.RelativePath, packedInputPath).RelativePath;

        public static string GetAssetPath(this string packedInputPath) =>
            InputPathDetails.Query(InputPathTraits.AssetPath, packedInputPath).AssetPath;

        public static string GetPackagePath(this string packedInputPath) =>
            InputPathDetails.Query(InputPathTraits.PackagePath, packedInputPath).PackagePath;


        public static string GetAbsolutePath(this UnityObject asset) =>
            AssetDetails.Query(AssetTraits.AbsolutePath, asset).AbsolutePath;

        public static string GetRelativePath(this UnityObject asset) =>
            AssetDetails.Query(AssetTraits.RelativePath, asset).RelativePath;

        public static string GetAssetPath(this UnityObject asset) =>
            AssetDetails.Query(AssetTraits.AssetPath, asset).AssetPath;

        public static string GetPackagePath(this UnityObject asset) =>
            AssetDetails.Query(AssetTraits.PackagePath, asset).PackagePath;



        public static string GetAbsolutePath(this string packedInputPath, int pathTraits) {
            var absolutePath = InputPathDetails.Query(InputPathTraits.AbsolutePath, packedInputPath).AbsolutePath;
            return absolutePath.DoesAbsolutePathExist(pathTraits) ? absolutePath : null;
        }

        public static string GetRelativePath(this string packedInputPath, int pathTraits) {
            const int traits = InputPathTraits.AbsolutePath | InputPathTraits.RelativePath;
            var details = InputPathDetails.Query(traits, packedInputPath);
            return details.AbsolutePath.DoesAbsolutePathExist(pathTraits) ? details.RelativePath : null;
        }

        public static string GetAssetPath(this string packedInputPath, int pathTraits) {
            var assetPath = InputPathDetails.Query(InputPathTraits.AssetPath, packedInputPath).AssetPath;
            return assetPath.DoesAssetPathExist(pathTraits) ? assetPath : null;
        }

        public static string GetPackagePath(this string packedInputPath, int pathTraits) {
            const int traits = InputPathTraits.AbsolutePath |
                               InputPathTraits.AssetPath |
                               InputPathTraits.PackagePath;

            var details = InputPathDetails.Query(traits, packedInputPath);

            var absolutePath = details.AbsolutePath;
            var assetPath = details.AssetPath;
            var packagePath = details.PackagePath;

            return assetPath.DoesAssetPathExist(pathTraits) ||
                   absolutePath.DoesAbsolutePathExist(pathTraits)
                        ? packagePath
                        : null;
        }

        public static T? GetValue<T>(this string packedInputPath, int pathTraits, T value) where T : struct {
            const int traits = InputPathTraits.AbsolutePath | InputPathTraits.AssetPath;
            var details = InputPathDetails.Query(traits, packedInputPath);

            var absolutePath = details.AbsolutePath;
            var assetPath = details.AssetPath;

            return assetPath.DoesAssetPathExist(pathTraits) ||
                   absolutePath.DoesAbsolutePathExist(pathTraits)
                ? value
                : null;
        }

        static bool DoesAbsolutePathExist(this string absolutePath, int pathTraits) {
            if (string.IsNullOrEmpty(absolutePath))
                return false;

            if (pathTraits.Has(PathTraits.Folder) && Directory.Exists(absolutePath))
                return true;

            if (pathTraits.Has(PathTraits.File) && File.Exists(absolutePath))
                return true;

            return false;
        }



        public static string GetAbsolutePath(this UnityObject asset, int pathTraits) {
            var details = AssetDetails.Query(AssetTraits.AssetPath | AssetTraits.AbsolutePath, asset);
            return details.AssetPath.DoesAssetPathExist(pathTraits) ? details.AbsolutePath : null;
        }

        public static string GetRelativePath(this UnityObject asset, int pathTraits) {
            var details = AssetDetails.Query(AssetTraits.AssetPath | AssetTraits.RelativePath, asset);
            return details.AssetPath.DoesAssetPathExist(pathTraits) ? details.RelativePath : null;
        }

        public static string GetAssetPath(this UnityObject asset, int pathTraits) {
            var assetPath = AssetDetails.Query(AssetTraits.AssetPath, asset).AssetPath;
            return assetPath.DoesAssetPathExist(pathTraits) ? assetPath : null;
        }

        public static string GetPackagePath(this UnityObject asset, int pathTraits) {
            var details = AssetDetails.Query(AssetTraits.AssetPath | AssetTraits.PackagePath, asset);
            return details.AssetPath.DoesAssetPathExist(pathTraits) ? details.PackagePath : null;
        }

        public static string GetPath(this UnityObject asset, int pathTraits, string path) {
            var assetPath = AssetDetails.Query(AssetTraits.AssetPath, asset).AssetPath;
            return assetPath.DoesAssetPathExist(pathTraits) ? path : null;
        }

        public static T? GetValue<T>(this UnityObject asset, int pathTraits, T value) where T : struct {
            var assetPath = AssetDetails.Query(AssetTraits.AssetPath, asset).AssetPath;
            return assetPath.DoesAssetPathExist(pathTraits) ? value : null;
        }

        static bool DoesAssetPathExist(this string assetPath, int pathTraits) {
            if (string.IsNullOrEmpty(assetPath))
                return false;

            if (!AssetDatabase.AssetPathExists(assetPath))
                return false;

            if (pathTraits.Has(PathTraits.Folder) && AssetDatabase.IsValidFolder(assetPath))
                return true;

            if (pathTraits.Has(PathTraits.File) && !AssetDatabase.IsValidFolder(assetPath))
                return true;

            return false;
        }
    }
}

#endif