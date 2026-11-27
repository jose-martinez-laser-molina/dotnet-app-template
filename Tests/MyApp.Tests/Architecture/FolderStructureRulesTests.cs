using System.Globalization;

namespace MyApp.Tests.Architecture;

public sealed class FolderStructureRulesTests
{
    [Fact]
    public void FindViolations_DomainRootHasFile_ReturnsViolation()
    {
        Folder source = Source(new Folder("Domain", ["Money.cs"], []));

        Assert.Equal(
            ["Source/Domain must contain only folders, but it contains: Money.cs."],
            FolderStructureRules.FindViolations(source)
        );
    }

    [Fact]
    public void FindViolations_ApplicationRootHasFile_ReturnsViolation()
    {
        Folder source = Source(new Folder("Application", ["CreateOfferUseCase.cs"], []));

        Assert.Equal(
            [
                "Source/Application must contain only folders, but it contains: CreateOfferUseCase.cs.",
            ],
            FolderStructureRules.FindViolations(source)
        );
    }

    [Fact]
    public void FindViolations_AdaptersRootHasFile_ReturnsViolation()
    {
        Folder source = Source(new Folder("Adapters", ["SqlOfferRepository.cs"], []));

        Assert.Equal(
            ["Source/Adapters must contain only folders, but it contains: SqlOfferRepository.cs."],
            FolderStructureRules.FindViolations(source)
        );
    }

    [Fact]
    public void FindViolations_LayerRootHasOnlyDotfile_ReturnsNone()
    {
        Folder source = Source(new Folder("Domain", [".gitkeep"], []));

        Assert.Empty(FolderStructureRules.FindViolations(source));
    }

    [Fact]
    public void FindViolations_ApplicationCategoryHas16Files_ReturnsViolation()
    {
        Folder source = Source(Layer("Application", FolderWithFiles("Offers", 16)));

        Assert.Equal(
            ["Source/Application/Offers has 16 files and the limit is 15: split it into folders."],
            FolderStructureRules.FindViolations(source)
        );
    }

    [Fact]
    public void FindViolations_ApplicationCategoryHas15Files_ReturnsNone()
    {
        Folder source = Source(Layer("Application", FolderWithFiles("Offers", 15)));

        Assert.Empty(FolderStructureRules.FindViolations(source));
    }

    [Fact]
    public void FindViolations_AdapterHas16Files_ReturnsViolation()
    {
        Folder source = Source(Layer("Adapters", FolderWithFiles("Sql", 16)));

        Assert.Equal(
            ["Source/Adapters/Sql has 16 files and the limit is 15: split it into folders."],
            FolderStructureRules.FindViolations(source)
        );
    }

    [Fact]
    public void FindViolations_AdapterCategoryHas16Files_ReturnsViolation()
    {
        Folder sql = new("Sql", ["SqlSettings.cs"], [FolderWithFiles("Offers", 16)]);
        Folder source = Source(Layer("Adapters", sql));

        Assert.Equal(
            ["Source/Adapters/Sql/Offers has 16 files and the limit is 15: split it into folders."],
            FolderStructureRules.FindViolations(source)
        );
    }

    [Fact]
    public void FindViolations_DomainCategoryHas16Files_ReturnsNone()
    {
        Folder source = Source(Layer("Domain", FolderWithFiles("Offers", 16)));

        Assert.Empty(FolderStructureRules.FindViolations(source));
    }

    [Fact]
    public void FindViolations_UseCaseFolderHas16Files_ReturnsNone()
    {
        Folder offers = new("Offers", [], [FolderWithFiles("CreateOffer", 16)]);
        Folder source = Source(Layer("Application", offers));

        Assert.Empty(FolderStructureRules.FindViolations(source));
    }

    [Fact]
    public void FindViolations_FilesShareBaseName_CountAsOneFile()
    {
        string[] fileNames =
        [
            .. FileNames("OfferPage", 14),
            "OfferList.razor",
            "OfferList.razor.cs",
            "OfferList.razor.css",
        ];
        Folder source = Source(Layer("Adapters", new Folder("Web", fileNames, [])));

        Assert.Empty(FolderStructureRules.FindViolations(source));
    }

    [Fact]
    public void FindViolations_CategorySplitBelowLimitKeepsSharedFile_ReturnsNone()
    {
        Folder offers = new(
            "Offers",
            ["OfferRepository.cs"],
            [FolderWithFiles("CreateOffer", 2), FolderWithFiles("DeleteOffer", 1)]
        );
        Folder source = Source(Layer("Application", offers));

        Assert.Empty(FolderStructureRules.FindViolations(source));
    }

    [Fact]
    public void FindViolations_SeveralApplications_ChecksTheLayersOfEach()
    {
        Folder core = new("Core", [], [new Folder("Domain", ["Money.cs"], [])]);
        Folder sales = new("Sales", [], [Layer("Application", FolderWithFiles("Offers", 16))]);
        Folder source = Source(core, sales);

        Assert.Equal(
            [
                "Source/Core/Domain must contain only folders, but it contains: Money.cs.",
                "Source/Sales/Application/Offers has 16 files and the limit is 15: split it into folders.",
            ],
            FolderStructureRules.FindViolations(source)
        );
    }

    [Fact]
    public void FindViolations_LayerNameInLowercase_ChecksTheLayer()
    {
        Folder source = Source(new Folder("domain", ["Money.cs"], []));

        Assert.Equal(
            ["Source/domain must contain only folders, but it contains: Money.cs."],
            FolderStructureRules.FindViolations(source)
        );
    }

    [Fact]
    public void FindViolations_FolderOutsideTheLayers_IsNotChecked()
    {
        Folder source = Source(FolderWithFiles("CompositionRoot", 16));

        Assert.Empty(FolderStructureRules.FindViolations(source));
    }

    private static Folder Source(params Folder[] subfolders)
    {
        return new Folder("Source", [], subfolders);
    }

    private static Folder Layer(string name, Folder category)
    {
        return new Folder(name, [], [category]);
    }

    private static Folder FolderWithFiles(string name, int fileCount)
    {
        return new Folder(name, FileNames(name, fileCount), []);
    }

    private static string[] FileNames(string prefix, int count)
    {
        return
        [
            .. Enumerable
                .Range(1, count)
                .Select(number =>
                    string.Create(CultureInfo.InvariantCulture, $"{prefix}{number}.cs")
                ),
        ];
    }
}
