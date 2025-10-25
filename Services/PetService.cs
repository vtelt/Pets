using RestSharp;
using PetStoreApiFramework.Models;
using PetStoreApiFramework.Clients;

namespace PetStoreApiFramework.Services
{
    public class PetService : ApiClient
    {
        public async Task<RestResponse> GetPet(long petId)
        {
            var request = new RestRequest($"/pet/{petId}", Method.Get);
            return await ExecuteAsync(request);
        }

        public async Task<RestResponse> CreatePet(Pet pet)
        {
            var request = new RestRequest("/pet", Method.Post);
            request.AddJsonBody(pet);
            return await ExecuteAsync(request);
        }

        public async Task<RestResponse> DeletePet(long petId)
        {
            var request = new RestRequest($"/pet/{petId}", Method.Delete);
            return await ExecuteAsync(request);
        }

        public async Task<RestResponse> FindPet(string status)
        {
            var request = new RestRequest($"/pet/findByStatus", Method.Get);
            request.AddQueryParameter("status", status);
            return await ExecuteAsync(request);
        }


    }
}
