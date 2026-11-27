namespace MyApp.Tests.Architecture;

/// <summary>
/// A folder of the code with its files and subfolders, so the folder rules can be checked on the
/// real code and on folder trees written in the tests.
/// </summary>
/// <param name="Name">The name of the folder, without its path.</param>
/// <param name="FileNames">The names of the files directly in the folder.</param>
/// <param name="Subfolders">The folders directly in the folder.</param>
internal sealed record Folder(
    string Name,
    IReadOnlyList<string> FileNames,
    IReadOnlyList<Folder> Subfolders
)
{
    private static readonly string[] _ignoredFolderNames = ["bin", "obj"];

    public static Folder Load(DirectoryInfo directory)
    {
        string[] fileNames = [.. directory.EnumerateFiles().Select(file => file.Name)];
        Folder[] subfolders =
        [
            .. directory
                .EnumerateDirectories()
                .Where(subdirectory => !IsIgnored(subdirectory.Name))
                .Select(Load),
        ];

        return new Folder(directory.Name, fileNames, subfolders);
    }

    /// <summary>
    /// Build outputs and hidden folders, such as .vs, are not code.
    /// </summary>
    /// <param name="folderName">The name of the folder, without its path.</param>
    private static bool IsIgnored(string folderName)
    {
        return folderName.StartsWith('.')
            || _ignoredFolderNames.Contains(folderName, StringComparer.OrdinalIgnoreCase);
    }
}
