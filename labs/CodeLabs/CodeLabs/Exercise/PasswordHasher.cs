using System.Security.Cryptography;
using System.Text;

namespace CodeLabs;

/// <summary>
/// OEFENING 2: wachtwoordopslag herstellen.
/// Nu wordt een wachtwoord opgeslagen als SHA-256 zonder salt. Dat is snel te kraken.
/// Opdracht: sla wachtwoorden op met PBKDF2 (HMAC-SHA256), een unieke willekeurige salt en voldoende iteraties.
///
/// Gevraagd formaat van de opgeslagen waarde (vier delen gescheiden door punten):
///     v1.{iteraties}.{salt in Base64}.{hash in Base64}
/// Eisen: minstens 600000 iteraties, een salt van minstens 16 bytes, een hash van 32 bytes.
/// Verify moet bij een ongeldige of beschadigde opgeslagen waarde false teruggeven (geen exception)
/// en moet de hashes in constante tijd vergelijken.
/// </summary>
public static class PasswordHasher
{
    public static string Hash(string password) =>
        // TODO oefening 2: vervang dit door een veilige variant.
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

    public static bool Verify(string password, string stored) =>
        // TODO oefening 2: lees het opgeslagen formaat en vergelijk in constante tijd.
        Hash(password) == stored;
}
