
using CatalogAPI_X.Models;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace IntegrationTests;

public class CatalogDbIntegrationTests
{
    private readonly HttpClient _client;

    public CatalogDbIntegrationTests()
    {
        // Initialize _client using your WebApplicationFactory
    }

    [Fact]
    public async Task CreateProduct_ValidPayload_InsertsInSqlServerAndReturnsCreated()
    {
        // Arrange
        var newProduct = new Product
        {
            Name = "Clavier Mecanique",
            Price = 129.500m
        };

        // Act: POST HTTP request
        var response = await _client.PostAsJsonAsync(
            "/api/CatalogDb/create",
            newProduct);

        // Assert 1: HTTP response
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var createdProduct =
            await response.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(createdProduct);
        Assert.True(createdProduct.Id > 0,
            "L'Id doit être généré par SQL Server.");

        Assert.Equal("Clavier Mecanique", createdProduct.Name);

        // Assert 2: GET HTTP request
        var getResponse = await _client.GetAsync(
            $"/api/CatalogDb/get-by-id/{createdProduct.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var fetchedProduct =
            await getResponse.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(fetchedProduct);
        Assert.Equal(129.500m, fetchedProduct.Price);
    }

    [Fact]
    public async Task Product_Lifecycle_CrudFlow_Succeeds()
    {
        // 1. CREATE (POST)
        var product = new Product
        {
            Name = "Souris Pro",
            Price = 75.000m
        };

        var postResponse = await _client.PostAsJsonAsync(
            "/api/CatalogDb/create",
            product);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var created = await postResponse.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(created);

        // 2. UPDATE (PUT)
        created.Name = "Souris Pro V2";
        created.Price = 85.000m;

        var putResponse = await _client.PutAsJsonAsync(
            $"/api/CatalogDb/edit/{created.Id}",
            created);

        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);

        // 3. READ (GET by ID)
        var getResponse = await _client.GetAsync(
            $"/api/CatalogDb/get-by-id/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updated = await getResponse.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(updated);
        Assert.Equal("Souris Pro V2", updated.Name);
        Assert.Equal(85.000m, updated.Price);

        // 4. DELETE
        var deleteResponse = await _client.DeleteAsync(
            $"/api/CatalogDb/delete/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // 5. VERIFY DELETION (GET by ID -> 404)
        var verifyResponse = await _client.GetAsync(
            $"/api/CatalogDb/get-by-id/{created.Id}");

        Assert.Equal(HttpStatusCode.NotFound, verifyResponse.StatusCode);
    }
}
