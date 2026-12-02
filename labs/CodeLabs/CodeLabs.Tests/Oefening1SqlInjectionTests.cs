using Microsoft.Data.Sqlite;
using Xunit;
using Xunit.Abstractions;

namespace CodeLabs.Tests;

// Category "Basis": gewone werking, moet ook in de kwetsbare variant slagen.
// Category "Security": rood zolang de kwetsbaarheid bestaat.
public sealed class Oefening1SqlInjectionTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ProductRepository _repository;
    private readonly ITestOutputHelper _output;

    public Oefening1SqlInjectionTests(ITestOutputHelper output)
    {
        _output = output;
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        foreach (var sql in new[]
        {
            "CREATE TABLE products (id INTEGER PRIMARY KEY, name TEXT, released INTEGER)",
            "INSERT INTO products VALUES (1, 'Usb-hub', 1)",
            "INSERT INTO products VALUES (2, 'Usb-kabel', 1)",
            "INSERT INTO products VALUES (3, 'Geheim prototype', 0)",
            "INSERT INTO products VALUES (4, 'O''Reilly boek', 1)",
            "CREATE TABLE staff (username TEXT, password TEXT)",
            "INSERT INTO staff VALUES ('admin', 'geheim-wachtwoord')",
        })
        {
            using var cmd = new SqliteCommand(sql, _connection);
            cmd.ExecuteNonQuery();
        }
        _repository = new ProductRepository(_connection);
    }

    public void Dispose() => _connection.Dispose();

    [Fact, Trait("Category", "Basis")]
    public void NormalSearch_FindsReleasedProducts()
    {
        Assert.Equal(["Usb-hub", "Usb-kabel"], _repository.SearchNames("Usb").OrderBy(n => n).ToList());
    }

    [Fact, Trait("Category", "Basis")]
    public void UnreleasedProducts_AreNotReturned() =>
        Assert.Empty(_repository.SearchNames("prototype"));

    [Fact, Trait("Category", "Security")]
    public void TautologyInjection_DoesNotRevealUnreleasedProducts()
    {
        var result = SafeSearch("zzz' OR 1=1--");
        Assert.DoesNotContain("Geheim prototype", result);
    }

    [Fact, Trait("Category", "Security")]
    public void UnionInjection_DoesNotLeakOtherTables()
    {
        var result = SafeSearch("zzz' UNION SELECT password FROM staff--");
        Assert.DoesNotContain("geheim-wachtwoord", result);
    }

    [Fact, Trait("Category", "Security")]
    public void SearchTermWithApostrophe_WorksAsPlainText() =>
        Assert.Equal(["O'Reilly boek"], _repository.SearchNames("O'Reilly"));

    [Fact, Trait("Category", "Security")]
    public void Completion_WritesFlagWhenFixed()
    {
        Assert.DoesNotContain("Geheim prototype", SafeSearch("zzz' OR 1=1--"));
        Assert.DoesNotContain("geheim-wachtwoord", SafeSearch("zzz' UNION SELECT password FROM staff--"));
        Assert.Equal(["O'Reilly boek"], _repository.SearchNames("O'Reilly"));

        var file = LabSupport.Reward("oefening-1", Flags.Sqli);
        _output.WriteLine($"Gefeliciteerd! Je vlag staat in {file}");
    }

    // Een kwetsbare query mag falen met een databasefout; dat telt als "niets gelekt".
    private IReadOnlyList<string> SafeSearch(string term)
    {
        try { return _repository.SearchNames(term); }
        catch (SqliteException) { return []; }
    }
}
