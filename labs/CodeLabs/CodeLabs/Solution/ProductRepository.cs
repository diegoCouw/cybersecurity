using Microsoft.Data.Sqlite;

namespace CodeLabs;

/// <summary>Referentieoplossing oefening 1: de zoekterm gaat als parameter mee en nooit als SQL-tekst.</summary>
public sealed class ProductRepository(SqliteConnection connection)
{
    public IReadOnlyList<string> SearchNames(string term)
    {
        using var command = new SqliteCommand("SELECT name FROM products WHERE released = 1 AND name LIKE @pattern", connection);
        command.Parameters.AddWithValue("@pattern", "%" + term + "%");
        using var reader = command.ExecuteReader();
        var names = new List<string>();
        while (reader.Read())
            names.Add(reader.GetString(0));
        return names;
    }
}
