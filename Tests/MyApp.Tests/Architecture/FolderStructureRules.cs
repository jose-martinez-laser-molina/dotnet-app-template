using System.Globalization;

namespace MyApp.Tests.Architecture;

/// <summary>
/// The folder rules of the screaming architecture described in AGENTS.md. They are checked in
/// every Domain, Application and Adapters folder, so they apply to each application and to Core.
/// </summary>
internal static class FolderStructureRules
{
    private const int _maxFilesPerFolder = 15;
    private const string _domainLayer = "Domain";
    private const string _applicationLayer = "Application";
    private const string _adaptersLayer = "Adapters";

    public static IReadOnlyList<string> FindViolations(Folder source)
    {
        List<string> violations = [];
        foreach ((string path, Folder layer) in FindLayers(source.Name, source))
        {
            violations.AddRange(FindLayerViolations(path, layer));
        }

        return violations;
    }

    private static IEnumerable<(string Path, Folder Folder)> FindLayers(string path, Folder folder)
    {
        foreach (Folder subfolder in folder.Subfolders)
        {
            string subfolderPath = $"{path}/{subfolder.Name}";
            if (IsLayer(subfolder))
            {
                yield return (subfolderPath, subfolder);
            }
            else
            {
                foreach ((string, Folder) layer in FindLayers(subfolderPath, subfolder))
                {
                    yield return layer;
                }
            }
        }
    }

    private static bool IsLayer(Folder folder)
    {
        return IsNamed(folder, _domainLayer)
            || IsNamed(folder, _applicationLayer)
            || IsNamed(folder, _adaptersLayer);
    }

    private static IEnumerable<string> FindLayerViolations(string layerPath, Folder layer)
    {
        // Every layer is always split: into categories, or into adapters
        string[] rootFileNames = [.. CountedFileNames(layer)];
        if (rootFileNames.Length > 0)
        {
            string fileList = string.Join(", ", rootFileNames);

            yield return $"{layerPath} must contain only folders, but it contains: {fileList}.";
        }

        foreach ((string path, Folder folder) in FindLimitedFolders(layerPath, layer))
        {
            int fileCount = CountedFileNames(folder).Count();
            if (fileCount > _maxFilesPerFolder)
            {
                yield return string.Create(
                    CultureInfo.InvariantCulture,
                    $"{path} has {fileCount} files and the limit is {_maxFilesPerFolder}: split it into folders."
                );
            }
        }
    }

    /// <summary>
    /// The folders that must be split above the limit: the categories of Application, which are
    /// split into use cases, and the adapters, which are split into categories that are in turn
    /// split into use cases. The categories of Domain and the use case folders have no limit.
    /// </summary>
    /// <param name="layerPath">The path of the layer, used in the violations.</param>
    /// <param name="layer">The layer whose folders are returned.</param>
    private static IEnumerable<(string Path, Folder Folder)> FindLimitedFolders(
        string layerPath,
        Folder layer
    )
    {
        if (IsNamed(layer, _domainLayer))
        {
            yield break;
        }

        foreach (Folder folder in layer.Subfolders)
        {
            string folderPath = $"{layerPath}/{folder.Name}";

            yield return (folderPath, folder);

            if (IsNamed(layer, _adaptersLayer))
            {
                foreach (Folder category in folder.Subfolders)
                {
                    yield return ($"{folderPath}/{category.Name}", category);
                }
            }
        }
    }

    /// <summary>
    /// The files that count towards the limit: files that share the name before the first dot,
    /// such as OfferList.razor and OfferList.razor.cs, count as one, and dotfiles such as .gitkeep
    /// do not count.
    /// </summary>
    /// <param name="folder">The folder whose direct files are counted.</param>
    private static IEnumerable<string> CountedFileNames(Folder folder)
    {
        return folder
            .FileNames.Where(fileName => !fileName.StartsWith('.'))
            .DistinctBy(BaseName, StringComparer.OrdinalIgnoreCase);
    }

    private static string BaseName(string fileName)
    {
        int firstDot = fileName.IndexOf('.', StringComparison.Ordinal);

        return firstDot < 0 ? fileName : fileName[..firstDot];
    }

    private static bool IsNamed(Folder folder, string name)
    {
        return string.Equals(folder.Name, name, StringComparison.OrdinalIgnoreCase);
    }
}
