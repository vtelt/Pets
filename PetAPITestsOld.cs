using RestSharp;
using FluentAssertions;

namespace PetStoreApiTests.Tests
{
    [TestFixture]
    public class PetAPITestsOld
    {
        private RestClient _client;

        [SetUp]
        public void Setup()
        {
            _client = new RestClient("https://petstore.swagger.io/v2");
        }

        [Test]
        public async Task GetPetById_ShouldReturn200AndPetData()
        {
            // Arrange
            long petId = 1;
            var request = new RestRequest($"/pet/{petId}", Method.Get);

            // Act
            var response = await _client.ExecuteAsync(request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Content.Should().NotBeNullOrWhiteSpace();
        }

        [Test]
        public async Task GetPetById_ShouldReturn404_WhenPetNotFound()
        {
            // Arrange
            long petId = 999999999;
            var request = new RestRequest($"/pet/{petId}", Method.Get);

            // Act
            var response = await _client.ExecuteAsync(request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }

        [Test]
        public async Task CreatePet_ShouldReturn200_AndPetIsCreated()
        {
            // Arrange
            var request = new RestRequest("/pet", Method.Post);
            request.AddJsonBody(new
            {
                id = 123456,
                name = "Fluffy",
                status = "available"
            });

            // Act
            var response = await _client.ExecuteAsync(request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Content.Should().Contain("Fluffy");
        }

        [Test]
        public async Task DeletePet_ShouldReturn200_AndPetIsDeleted()
        {
            // Arrange
            long petId = 123456;
            var request = new RestRequest($"/pet/{petId}", Method.Delete);

            // Act
            var response = await _client.ExecuteAsync(request);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
