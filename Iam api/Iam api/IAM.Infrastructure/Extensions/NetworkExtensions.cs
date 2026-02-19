namespace IAM.Infrastructure.Extensions
{
    public static class NetworkExtensions
    {
        public static HttpClient SetUpClient(this HttpClient client, string apimKey, string baseAdress)
        {
            client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", apimKey);

            if (string.IsNullOrWhiteSpace(baseAdress))
            {
                throw new Exception("Base URL is not configured.");
            }

            client.BaseAddress = new Uri(baseAdress);

            return client;
        }
    }
}
