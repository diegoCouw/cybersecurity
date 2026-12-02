using System.Net;
using System.Text;
using Microsoft.Data.Sqlite;
using VulnerableShop;

// ============================================================================
//  VULNERABLESHOP: BEWUST KWETSBAAR. Alleen voor lokaal gebruik in Docker.
//  Nooit publiceren, nooit op een netwerk of in Azure zetten.
//  Wil je de oefeningen zelf oplossen? Lees dan eerst de challenge, daarna pas de code.
// ============================================================================

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// In-memory database: de data verdwijnt bij een herstart en raakt het bestandssysteem niet.
using var keepAlive = new SqliteConnection(Consts.ConnectionString);
keepAlive.Open();
Seed(keepAlive);

// Extra vangnet: alleen verkeer dat via localhost binnenkomt wordt beantwoord (tegen per ongeluk delen en DNS-rebinding).
app.Use(async (context, next) =>
{
    var host = context.Request.Host.Host;
    if (host is not ("localhost" or "127.0.0.1"))
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        await context.Response.WriteAsync("VulnerableShop antwoordt alleen op localhost.");
        return;
    }
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Cache-Control"] = "no-store";
    await next();
});

app.MapGet("/health", () => Results.Ok("ok"));

app.MapGet("/", (string? category) => Results.Content(RenderProducts(category), "text/html; charset=utf-8"));

app.MapGet("/search", (string? q) => Results.Content(RenderSearch(q), "text/html; charset=utf-8"));

app.Run();

static string RenderProducts(string? category)
{
    category ??= "Gadgets";
    var rows = new StringBuilder();
    string? error = null;
    try
    {
        using var conn = OpenReadOnly();
        // KWETSBAAR (lab 1): de categorie wordt rechtstreeks in de query geplakt.
        var sql = $"SELECT id, name, description FROM products WHERE category = '{category}' AND released = 1";
        using var cmd = new SqliteCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            rows.Append($"<li><strong>{Html(reader.GetValue(1))}</strong>: {Html(reader.GetValue(2))}</li>");
    }
    catch (SqliteException ex)
    {
        // Uitgebreide foutmeldingen tonen is zelf ook een zwakte (information disclosure).
        error = ex.Message;
    }
    return Page("Producten",
        $"""
        <form method="get" action="/"><label>Categorie <input name="category" value="{Html(category)}"></label> <button>Toon</button></form>
        <p>Categorieën: <a href="/?category=Gadgets">Gadgets</a> | <a href="/?category=Books">Books</a> | <a href="/search">Zoeken</a></p>
        {(error is null ? "" : $"<p class='err'>Databasefout: {Html(error)}</p>")}
        <ul>{rows}</ul>
        """);
}

static string RenderSearch(string? term)
{
    var rows = new StringBuilder();
    string? error = null;
    if (!string.IsNullOrEmpty(term))
    {
        try
        {
            using var conn = OpenReadOnly();
            // KWETSBAAR (lab 2): zoekterm in de query geplakt, resultaat met 3 kolommen getoond.
            var sql = $"SELECT id, name, category FROM products WHERE released = 1 AND name LIKE '%{term}%'";
            using var cmd = new SqliteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                rows.Append($"<tr><td>{Html(reader.GetValue(0))}</td><td>{Html(reader.GetValue(1))}</td><td>{Html(reader.GetValue(2))}</td></tr>");
        }
        catch (SqliteException ex)
        {
            error = ex.Message;
        }
    }
    return Page("Zoeken",
        $"""
        <form method="get" action="/search"><label>Zoek op naam <input name="q" value="{Html(term)}"></label> <button>Zoek</button></form>
        {(error is null ? "" : $"<p class='err'>Databasefout: {Html(error)}</p>")}
        <table><tr><th>Id</th><th>Naam</th><th>Categorie</th></tr>{rows}</table>
        <p><a href="/">Terug naar de producten</a></p>
        """);
}

static SqliteConnection OpenReadOnly()
{
    var conn = new SqliteConnection(Consts.ConnectionString);
    conn.Open();
    // Zelfs een geslaagde injectie kan de data niet wijzigen of weggooien.
    using var pragma = new SqliteCommand("PRAGMA query_only = ON;", conn);
    pragma.ExecuteNonQuery();
    return conn;
}

static void Seed(SqliteConnection conn)
{
    var statements = new[]
    {
        "CREATE TABLE products (id INTEGER PRIMARY KEY, name TEXT, description TEXT, category TEXT, released INTEGER)",
        "INSERT INTO products VALUES (1, 'Usb-hub', 'Vier poorten, geen drivers nodig.', 'Gadgets', 1)",
        "INSERT INTO products VALUES (2, 'Webcamklepje', 'Voor wie het zeker wil weten.', 'Gadgets', 1)",
        "INSERT INTO products VALUES (3, 'Kabelbinders', 'Honderd stuks.', 'Gadgets', 1)",
        "INSERT INTO products VALUES (4, 'Clean Code', 'Klassieker over leesbare code.', 'Books', 1)",
        "INSERT INTO products VALUES (5, 'The Web Application Hacker''s Handbook', 'Naslagwerk over webaanvallen.', 'Books', 1)",
        $"INSERT INTO products VALUES (6, 'Project Aurora (nog niet uitbrengen)', 'Intern: {LabFlags.HiddenProduct}', 'Gadgets', 0)",
        "CREATE TABLE staff (id INTEGER PRIMARY KEY, username TEXT, password TEXT)",
        "INSERT INTO staff VALUES (1, 'jan', 'welkom123')",
        $"INSERT INTO staff VALUES (2, 'admin', '{LabFlags.StaffPassword}')",
    };
    foreach (var sql in statements)
    {
        using var cmd = new SqliteCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}

static string Html(object? value) => WebUtility.HtmlEncode(Convert.ToString(value) ?? "");

static string Page(string title, string body) => $"""
    <!doctype html>
    <html lang="nl"><head><meta charset="utf-8"><title>{title} | VulnerableShop</title>
    <style>{Consts.Css}</style></head>
    <body><p class="warn">VulnerableShop is bewust kwetsbaar. Alleen voor lokale oefening.</p><h1>{title}</h1>{body}</body></html>
    """;

public partial class Program;

internal static class Consts
{
    public const string ConnectionString = "Data Source=vulnerableshop;Mode=Memory;Cache=Shared";
    public const string Css = "body{font-family:sans-serif;max-width:46rem;margin:2rem auto;padding:0 1rem}.warn{background:#fff3cd;padding:.5rem 1rem;border-radius:.3rem}.err{color:#a00}td,th{padding:.2rem .6rem;text-align:left}";
}
