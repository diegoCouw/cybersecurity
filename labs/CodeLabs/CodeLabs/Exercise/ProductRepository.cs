using Microsoft.Data.Sqlite;

namespace CodeLabs;

/// <summary>
/// OEFENING 1: SQL injection herstellen.
/// Zoekt productnamen van uitgebrachte producten. De functie werkt, maar is kwetsbaar.
/// Opdracht: herstel de kwetsbaarheid zonder het gedrag voor gewone zoektermen te veranderen.
/// Tip: bekijk de hints in de Academy pas als je vastzit.
/// </summary>
public sealed class ProductRepository(SqliteConnection connection)
{
    public IReadOnlyList<string> SearchNames(string term)
    {
        // TODO oefening 1: deze query is kwetsbaar.
        var sql = "SELECT name FROM products WHERE released = 1 AND name LIKE '%" + term + "%'";

        using var command = new SqliteCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var names = new List<string>();
        while (reader.Read())
            names.Add(reader.GetString(0));
        return names;
    }
}
