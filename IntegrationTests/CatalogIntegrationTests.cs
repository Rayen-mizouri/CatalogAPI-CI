
using CatalogAPI.IntegrationTests.Fixtures;
using IntegrationTests.Fixtures;
using Microsoft.Data.SqlClient;
using Respawn;
using System.Data.Common;
using System.Net.Http;
using Xunit;

namespace IntegrationTests
{
    public class CatalogIntegrationTests :
        IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
    {
        private readonly HttpClient _client;
        private readonly CustomWebApplicationFactory _factory;

        private DbConnection _dbConnection = default!;
        private Respawner _respawner = default!;

        public CatalogIntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        // Executed BEFORE each test
        public async Task InitializeAsync()
        {
            _dbConnection = new SqlConnection(
                CustomWebApplicationFactory.TestConnectionString);

            await _dbConnection.OpenAsync();

            _respawner = await Respawner.CreateAsync(
                _dbConnection,
                new RespawnerOptions
                {
                    TablesToIgnore = new Respawn.Graph.Table[]
                    {
                        "__EFMigrationsHistory"
                    },
                    DbAdapter = DbAdapter.SqlServer
                });

            // Clean all tables before each test
            await _respawner.ResetAsync(_dbConnection);
        }

        // Executed AFTER each test
        public async Task DisposeAsync()
        {
            await _dbConnection.CloseAsync();
            await _dbConnection.DisposeAsync();
        }
    }
}
