namespace MyApp.Tests.Architecture;

public sealed class SourceFolderStructureTests
{
    [Fact]
    public void FindViolations_RepositorySourceFolder_ReturnsNone()
    {
        var source = Folder.Load(FindSourceDirectory());

        Assert.Empty(FolderStructureRules.FindViolations(source));
    }

    /// <summary>
    /// The tests run from their build folder, so the Source folder is found next to the solution
    /// file.
    /// </summary>
    /// <exception cref="DirectoryNotFoundException">No solution file is above the build folder.</exception>
    private static DirectoryInfo FindSourceDirectory()
    {
        for (
            DirectoryInfo? directory = new(AppContext.BaseDirectory);
            directory is not null;
            directory = directory.Parent
        )
        {
            if (directory.EnumerateFiles("*.slnx").Any())
            {
                return new DirectoryInfo(Path.Combine(directory.FullName, "Source"));
            }
        }

        throw new DirectoryNotFoundException(
            $"No solution file was found above {AppContext.BaseDirectory}."
        );
    }
}
