using FluentAssertions;
using NUnit.Framework;
using PetStoreApiFramework.Enums;
using PetStoreApiFramework.Helpers;
using PetStoreApiFramework.Models;
using PetStoreApiFramework.Services;
using System.Net;

namespace PetStoreApiFramework.Tests
{
    [TestFixture]
    public class PetApiTests
    {
        private PetService _petService;

        [SetUp]
        public void Setup()
        {
            _petService = new PetService();
        }

        [Test]
        public async Task GetPet_ShouldReturn200()
        {
            var randomId = RandomGenerator.GenerateRandomId();
            var pet = new Pet { id = randomId, name = "Tiger", status = "available" };

            var responsePost = await _petService.CreatePet(pet);
            var response = await _petService.GetPet(randomId);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Content.Should().NotBeNullOrWhiteSpace();
        }

        [TestCase("Available")]
        [TestCase("Pending")]
        [TestCase("Sold")]
        public async Task GetPetByStatus_ShouldReturn200(string key)
        {
            var status = PetStatus.Status[key]; // Convert to "available", "pending", "sold"
            var response = await _petService.FindPet(status);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Content.Should().Contain(status);
        }

        [Test]
        public async Task CreatePet_ShouldCreateSuccessfully()
        {
            var pet = new Pet { id = RandomGenerator.GenerateRandomId(), name = "Tiger", status = "available" };

            var response = await _petService.CreatePet(pet);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
            response.Content.Should().Contain("Tiger");
        }

        [Test]
        public async Task DeletePet_ShouldReturn200()
        {
            var randomId = RandomGenerator.GenerateRandomId();
            var pet = new Pet { id = randomId, name = "Tiger", status = "available" };

            var responsePost = await _petService.CreatePet(pet);
            var response = await _petService.DeletePet(randomId);

            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}
