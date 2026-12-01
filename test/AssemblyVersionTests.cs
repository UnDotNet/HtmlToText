namespace UnDotNet.HtmlToText.Tests;

[TestClass]
public class AssemblyVersionTests
{
    [TestMethod]
    public void ShouldNeverBeLowerThanAnAlreadyShippedAssemblyVersion()
    {
        // 1.1.0 shipped as 1.1.0.0; apps built against it fail to load a lower AssemblyVersion
        var version = typeof(HtmlToTextConverter).Assembly.GetName().Version!;
        version.ShouldBeGreaterThanOrEqualTo(new Version(1, 1, 0, 0));
    }
}
