namespace VulnerableShop;

/// <summary>
/// The flags of the SQL injection labs. They are public here so the tests can check that the
/// hashes in the Academy catalogue match. Do not read this file before you solved the labs.
/// </summary>
public static class LabFlags
{
    public const string HiddenProduct = "CYBER{or-1-eq-1-hidden-item}";
    public const string StaffPassword = "CYBER{union-select-staff-table}";
}
