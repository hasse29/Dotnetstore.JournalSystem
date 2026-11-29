using Dotnetstore.IntegrationFlow;
using Dotnetstore.IntegrationFlow.SqlServer;
using Dotnetstore.IntegrationFlow.Testing.Xunit;
using Microsoft.Data.SqlClient;

namespace Dotnetstore.JournalSystem.Integration.Tests.Fixtures;

public sealed class IntegrationFlowSqlServerFixture : IntegrationEnvironmentFixture
{
    /// <summary>A connection string for a database of its own, which the caller creates.</summary>
    public string CreateDatabaseConnectionString() =>
        new SqlConnectionStringBuilder(Environment.GetResource<SqlServerResource>().ConnectionString)
        {
            InitialCatalog = "test_" + Guid.NewGuid().ToString("N")
        }.ConnectionString;

    protected override void Configure(IIntegrationEnvironmentBuilder builder) =>
        builder
            .WithTimeout(TimeSpan.FromMinutes(10))
            .WithSqlServer(options =>
            {
                options.AcceptEula = true;
                options.Image = "mcr.microsoft.com/mssql/server:2022-latest";
            });
}
