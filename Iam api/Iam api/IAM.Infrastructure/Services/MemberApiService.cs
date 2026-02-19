using IAM.Application.Constants;
using IAM.Application.Interfaces.Services;
using IAM.Application.Models;
using IAM.Application.Models.MembersApi;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System.Text;

namespace IAM.Infrastructure.Services
{
    public class MemberApiService(IHttpClientFactory httpClientFactory, IDistributedCache cache) : IMemberApiService
    {
        private const string CachePrefix = "IAM:MemberApi:";
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

        public async Task<MemberApiDto> GetMemberAsync(long customerNumber)
        {

            var member = await TryGetCachedItemAsync(customerNumber);
            if (member is not null)
            {
                return member;
            }

            using var client = _httpClientFactory.CreateClient(HttpClientConstants.Members);
            using var response = await client.GetAsync($"v2/standard/{customerNumber}");

            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var memberApiDto = JsonConvert.DeserializeObject<MemberApiDto>(responseContent);

                CacheItemAsync(customerNumber, memberApiDto);
                
                return memberApiDto;
            }

            throw new Exception($"Members API returned status code {response.StatusCode} with content: {responseContent}");
        }

        private async Task CacheItemAsync(long customerNumber, MemberApiDto member)
        {
            var requestJson = JsonConvert.SerializeObject(member);
            var requestBytes = Encoding.UTF8.GetBytes(requestJson);

            // Store for 5 minutes only
            var options = new DistributedCacheEntryOptions()
                .SetAbsoluteExpiration(DateTime.Now.AddMinutes(10));

            await cache.SetAsync($"{CachePrefix}{customerNumber.ToString()}", requestBytes, options);
        }

        private async Task<MemberApiDto> TryGetCachedItemAsync(long customerNumber)
        {
            var requestBytes = await cache.GetAsync($"{CachePrefix}{customerNumber.ToString()}");
            if (requestBytes is null)
            {
                return null;
            }

            var requestJson = Encoding.UTF8.GetString(requestBytes);
            var member = JsonConvert.DeserializeObject<MemberApiDto>(requestJson);
            if (member is null)
            {
                return null;
            }

            return member;
        }
    }
}