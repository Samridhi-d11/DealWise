using System.Xml.Linq;

namespace DealWise.UnitTests;

public sealed class ProjectBoundaryTests
{
    [Theory]
    [InlineData("Domain", "")]
    [InlineData("Application", "Domain")]
    [InlineData("Infrastructure", "Application,Domain")]
    [InlineData("Api", "Application,Infrastructure")]
    public void Projects_keep_the_approved_reference_direction(string project, string allowed)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "../../../../../src",
            $"DealWise.{project}", $"DealWise.{project}.csproj");
        var document = XDocument.Load(path);
        var expected = allowed.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(name => $"DealWise.{name}").Order();
        var references = document.Descendants("ProjectReference")
            .Select(element => Path.GetFileNameWithoutExtension(
                element.Attribute("Include")!.Value.Replace('\\', '/'))).Order();

        Assert.Equal(expected, references);
        if (project == "Domain")
        {
            Assert.Empty(document.Descendants("PackageReference"));
        }
    }
}
