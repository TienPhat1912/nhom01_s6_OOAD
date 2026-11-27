using ClinicBooking.Infrastructure;
using Xunit;

namespace ClinicBooking.Tests;

public class ConfigurationTests
{
    [Fact]
    public void MissingRuntimeConfigurationNamesRequiredVariable()
    {
        const string key = "CLINICBOOKING_SQLSERVER";
        var old = Environment.GetEnvironmentVariable(key);
        try
        {
            Environment.SetEnvironmentVariable(key, null);
            Assert.Contains(key, Assert.Throws<InvalidOperationException>(() => Database.FromEnvironment()).Message);
        }
        finally { Environment.SetEnvironmentVariable(key, old); }
    }
}
