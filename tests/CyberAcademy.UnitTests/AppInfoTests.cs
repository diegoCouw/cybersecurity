using CyberAcademy.Application;
using Xunit;

namespace CyberAcademy.UnitTests;

public class AppInfoTests
{
    [Fact]
    public void Name_IsNotEmpty() => Assert.False(string.IsNullOrWhiteSpace(AppInfo.Name));
}
