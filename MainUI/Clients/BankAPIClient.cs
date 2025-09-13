using System.Text;
using System.Text.Json;
using MainUI.Models;

namespace MainUI.Clients
{
    public interface IBankAPIClient
    {
        Task<List<Account>> GetAllAccounts(CancellationToken cancellationToken);
        Task<List<User>> GetAllUsers(CancellationToken cancellationToken);
        Task<Account> GetAllTransactions(int accountId, CancellationToken cancellationToken);
        Task PostTransaction(PostTransactionRequest request, CancellationToken cancellationToken);

        Task<Account> PostAccount(PostAccountRequest request, CancellationToken cancellationToken);
    }

    public class BankAPIClient : IBankAPIClient
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true // Optional: for pretty-printed JSON
        };

        public BankAPIClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Account>> GetAllAccounts(CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetAsync("api/accounts");

            var jsonString = await response.Content.ReadAsStringAsync();

            var content = JsonSerializer.Deserialize<List<Account>>(jsonString, _options);

            return content;
        }

        public async Task<List<User>> GetAllUsers(CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetAsync("api/user");

            var jsonString = await response.Content.ReadAsStringAsync();

            var content = JsonSerializer.Deserialize<List<User>>(jsonString, _options);

            return content;
        }

        public async Task<Account> GetAllTransactions(int accountId, CancellationToken cancellationToken)
        {

            var response = await _httpClient.GetAsync($"api/accounts/{accountId}", cancellationToken);

            var jsonString = await response.Content.ReadAsStringAsync();

            var content = JsonSerializer.Deserialize<Account>(jsonString, _options);

            return content;
        }

        public async Task PostTransaction(PostTransactionRequest request, CancellationToken cancellationToken)
        {
             var content = JsonSerializer.Serialize(request);
            StringContent requsetBody = new StringContent(content, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/transactions", requsetBody, cancellationToken);

        }

        public async Task<Account> PostAccount(PostAccountRequest request, CancellationToken cancellationToken)
        {
            var payload = JsonSerializer.Serialize(request, _options);
            using var body = new StringContent(payload, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/accounts", body, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new InvalidOperationException($"POST /api/accounts -> {(int)response.StatusCode} {response.ReasonPhrase}. Body: {err}");
            }

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var created = JsonSerializer.Deserialize<Account>(json, _options);
            return created!;
        }
    }
}
