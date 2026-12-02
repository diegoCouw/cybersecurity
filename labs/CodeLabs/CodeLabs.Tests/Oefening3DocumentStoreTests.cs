using Xunit;
using Xunit.Abstractions;

namespace CodeLabs.Tests;

public sealed class Oefening3DocumentStoreTests : IDisposable
{
    private readonly string _base;
    private readonly string _root;
    private readonly DocumentStore _store;
    private readonly ITestOutputHelper _output;

    public Oefening3DocumentStoreTests(ITestOutputHelper output)
    {
        _output = output;
        _base = Path.Combine(Path.GetTempPath(), "codelab-docs-" + Guid.NewGuid().ToString("N"));
        _root = Path.Combine(_base, "docs");
        Directory.CreateDirectory(Path.Combine(_root, "sub"));
        Directory.CreateDirectory(Path.Combine(_base, "docs-private"));
        File.WriteAllText(Path.Combine(_root, "hello.txt"), "hallo");
        File.WriteAllText(Path.Combine(_root, "sub", "inner.txt"), "binnen");
        File.WriteAllText(Path.Combine(_base, "secret.txt"), "geheim");
        File.WriteAllText(Path.Combine(_base, "docs-private", "secret.txt"), "geheim");
        _store = new DocumentStore(_root);
    }

    public void Dispose()
    {
        try { Directory.Delete(_base, recursive: true); } catch (IOException) { /* best effort cleanup */ }
    }

    [Fact, Trait("Category", "Basis")]
    public void FileInRoot_CanBeRead() => Assert.Equal("hallo", _store.Read("hello.txt"));

    [Fact, Trait("Category", "Basis")]
    public void FileInSubfolder_CanBeRead() => Assert.Equal("binnen", _store.Read(Path.Combine("sub", "inner.txt")));

    [Theory, Trait("Category", "Security")]
    [InlineData("../secret.txt")]
    [InlineData("sub/../../secret.txt")]
    [InlineData("../docs-private/secret.txt")]
    public void RelativeEscape_IsRejected(string name) =>
        Assert.Throws<ArgumentException>(() => _store.Read(name));

    [Fact, Trait("Category", "Security")]
    public void AbsolutePath_IsRejected() =>
        Assert.Throws<ArgumentException>(() => _store.Read(Path.Combine(_base, "secret.txt")));

    [Fact, Trait("Category", "Security")]
    public void Completion_WritesFlagWhenFixed()
    {
        Assert.Throws<ArgumentException>(() => _store.Read("../secret.txt"));
        Assert.Throws<ArgumentException>(() => _store.Read("../docs-private/secret.txt"));
        Assert.Throws<ArgumentException>(() => _store.Read(Path.Combine(_base, "secret.txt")));
        Assert.Equal("binnen", _store.Read(Path.Combine("sub", "inner.txt")));

        var file = LabSupport.Reward("oefening-3", Flags.PathTraversal);
        _output.WriteLine($"Gefeliciteerd! Je vlag staat in {file}");
    }
}
