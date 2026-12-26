namespace Nameless.InfoPhoenix.Tray;

public class ProgramTests {
    [Theory]
    [InlineData(new[] { "--updated", "1.2.0" }, "1.2.0")]
    [InlineData(new string[0], null)]
    [InlineData(new[] { "--updated" }, null)]
    public void UpdatedVersion_ThenReadsWhatTheTrayOfThePreviousVersionGave(string[] args, string? expected) {
        Assert.Equal(expected, Program.UpdatedVersion(args));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public void ResolveWebPath_WhenNotConfigured_ThenUsesTheWebNextToTheTray(string? configuredPath) {
        Assert.Equal(Path.Combine(AppContext.BaseDirectory, "Nameless.InfoPhoenix.Web.exe"),
                     Program.ResolveWebPath(configuredPath));
    }

    [Fact]
    public void ResolveWebPath_WhenRelative_ThenResolvesAgainstTheTrayFolder() {
        Assert.Equal(Path.Combine(AppContext.BaseDirectory, "other", "web.exe"),
                     Program.ResolveWebPath(@"other\web.exe"));
    }

    [Fact]
    public void ResolveWebPath_WhenAbsolute_ThenKeepsIt() {
        Assert.Equal(@"C:\somewhere\web.exe", Program.ResolveWebPath(@"C:\somewhere\web.exe"));
    }
}
