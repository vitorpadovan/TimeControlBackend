using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TimeControl.Model;

namespace TimeControl.Service
{
    public class AzureDevOpsService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _baseUrl;
        private readonly string _organization;
        private readonly string _project;

        public AzureDevOpsService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            _organization = _configuration["AzureDevOps:Organization"];
            _project = _configuration["AzureDevOps:Project"];
            var pat = _configuration["AzureDevOps:PersonalAccessToken"];

            _baseUrl = $"https://dev.azure.com/{_organization}/{_project}/_apis";

            // Configurar autenticação
            var authToken = Convert.ToBase64String(Encoding.ASCII.GetBytes($":{pat}"));
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", authToken);
        }

        public async Task<List<WorkItem>> GetMyWorkItemsAsync(string userEmail)
        {
            var wiql = new
            {
                query = $@"
                SELECT [System.Id], [System.Title], [System.State], 
                       [System.AssignedTo], [System.WorkItemType],
                       [System.CreatedDate], [System.ChangedDate]
                FROM WorkItems
                WHERE [System.AssignedTo] = '{userEmail}'
                AND [System.State] <> 'Closed'
                AND [System.State] <> 'Removed'
                ORDER BY [System.ChangedDate] DESC"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(wiql),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                $"{_baseUrl}/wit/wiql?api-version=7.0",
                content);

            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var wiqlResult = JsonSerializer.Deserialize<WiqlResult>(jsonResponse,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (wiqlResult?.WorkItems == null || !wiqlResult.WorkItems.Any())
                return new List<WorkItem>();

            // Buscar detalhes dos work items
            var ids = string.Join(",", wiqlResult.WorkItems.Select(w => w.Id));
            var detailsResponse = await _httpClient.GetAsync(
                $"{_baseUrl}/wit/workitems?ids={ids}&api-version=7.0");

            detailsResponse.EnsureSuccessStatusCode();

            var detailsJson = await detailsResponse.Content.ReadAsStringAsync();
            var workItemsResult = JsonSerializer.Deserialize<WorkItemsResult>(detailsJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return workItemsResult?.Value?.Select(wi => new WorkItem
            {
                Id = wi.Id,
                Title = wi.Fields.GetValueOrDefault("System.Title")?.ToString(),
                State = wi.Fields.GetValueOrDefault("System.State")?.ToString(),
                AssignedTo = wi.Fields.GetValueOrDefault("System.AssignedTo")?.ToString(),
                WorkItemType = wi.Fields.GetValueOrDefault("System.WorkItemType")?.ToString(),
                CreatedDate = ParseDate(wi.Fields.GetValueOrDefault("System.CreatedDate")),
                ChangedDate = ParseDate(wi.Fields.GetValueOrDefault("System.ChangedDate"))
            }).ToList() ?? new List<WorkItem>();
        }

        public async Task<List<WorkItem>> GetWorkItemsByStateAsync(string state)
        {
            var wiql = new
            {
                query = $@"
                SELECT [System.Id], [System.Title], [System.State], 
                       [System.AssignedTo], [System.WorkItemType]
                FROM WorkItems
                WHERE [System.State] = '{state}'
                ORDER BY [System.ChangedDate] DESC"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(wiql),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                $"{_baseUrl}/wit/wiql?api-version=7.0",
                content);

            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var wiqlResult = JsonSerializer.Deserialize<WiqlResult>(jsonResponse,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (wiqlResult?.WorkItems == null || !wiqlResult.WorkItems.Any())
                return new List<WorkItem>();

            var ids = string.Join(",", wiqlResult.WorkItems.Select(w => w.Id));
            var detailsResponse = await _httpClient.GetAsync(
                $"{_baseUrl}/wit/workitems?ids={ids}&api-version=7.0");

            detailsResponse.EnsureSuccessStatusCode();

            var detailsJson = await detailsResponse.Content.ReadAsStringAsync();
            var workItemsResult = JsonSerializer.Deserialize<WorkItemsResult>(detailsJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return workItemsResult?.Value?.Select(wi => new WorkItem
            {
                Id = wi.Id,
                Title = wi.Fields.GetValueOrDefault("System.Title")?.ToString(),
                State = wi.Fields.GetValueOrDefault("System.State")?.ToString(),
                AssignedTo = wi.Fields.GetValueOrDefault("System.AssignedTo")?.ToString(),
                WorkItemType = wi.Fields.GetValueOrDefault("System.WorkItemType")?.ToString(),
                CreatedDate = ParseDate(wi.Fields.GetValueOrDefault("System.CreatedDate")),
                ChangedDate = ParseDate(wi.Fields.GetValueOrDefault("System.ChangedDate"))
            }).ToList() ?? new List<WorkItem>();
        }

        public async Task<List<WorkItem>> GetActiveWorkItemsAsync(string userEmail)
        {
            var wiql = new
            {
                query = $@"
                SELECT [System.Id], [System.Title], [System.State], 
                       [System.AssignedTo], [System.WorkItemType],
                       [System.CreatedDate], [System.ChangedDate]
                FROM WorkItems
                WHERE [System.State] IN ('Active', 'In Progress', 'To Do', 'Doing', 'Ready', 'Committed')
                and [System.AssignedTo] = '{userEmail}'
                ORDER BY [System.ChangedDate] DESC"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(wiql),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync(
                $"{_baseUrl}/wit/wiql?api-version=7.0",
                content);

            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var wiqlResult = JsonSerializer.Deserialize<WiqlResult>(jsonResponse,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (wiqlResult?.WorkItems == null || !wiqlResult.WorkItems.Any())
                return new List<WorkItem>();

            // Buscar detalhes dos work items
            var ids = string.Join(",", wiqlResult.WorkItems.Select(w => w.Id));
            var detailsResponse = await _httpClient.GetAsync(
                $"{_baseUrl}/wit/workitems?ids={ids}&api-version=7.0");

            detailsResponse.EnsureSuccessStatusCode();

            var detailsJson = await detailsResponse.Content.ReadAsStringAsync();
            var workItemsResult = JsonSerializer.Deserialize<WorkItemsResult>(detailsJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return workItemsResult?.Value?.Select(wi => new WorkItem
            {
                Id = wi.Id,
                Title = wi.Fields.GetValueOrDefault("System.Title")?.ToString(),
                State = wi.Fields.GetValueOrDefault("System.State")?.ToString(),
                AssignedTo = wi.Fields.GetValueOrDefault("System.AssignedTo")?.ToString(),
                WorkItemType = wi.Fields.GetValueOrDefault("System.WorkItemType")?.ToString(),
                CreatedDate = ParseDate(wi.Fields.GetValueOrDefault("System.CreatedDate")),
                ChangedDate = ParseDate(wi.Fields.GetValueOrDefault("System.ChangedDate"))
            }).ToList() ?? new List<WorkItem>();
        }

        public async Task<bool> UpdateWorkItemStateAsync(int workItemId, string newState)
        {
            try
            {
                var patchDocument = new[]
                {
                    new
                    {
                        op = "add",
                        path = "/fields/System.State",
                        value = newState
                    }
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(patchDocument),
                    Encoding.UTF8,
                    "application/json-patch+json");

                var response = await _httpClient.PatchAsync(
                    $"{_baseUrl}/wit/workitems/{workItemId}?api-version=7.0",
                    content);

                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<WorkItem> UpdateWorkItemStateAndReturnAsync(int workItemId, string newState)
        {
            try
            {
                var patchDocument = new[]
                {
                    new
                    {
                        op = "add",
                        path = "/fields/System.State",
                        value = newState
                    }
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(patchDocument),
                    Encoding.UTF8,
                    "application/json-patch+json");

                var response = await _httpClient.PatchAsync(
                    $"{_baseUrl}/wit/workitems/{workItemId}?api-version=7.0",
                    content);

                response.EnsureSuccessStatusCode();

                // Get the updated work item details
                var detailsResponse = await _httpClient.GetAsync(
                    $"{_baseUrl}/wit/workitems/{workItemId}?api-version=7.0");

                detailsResponse.EnsureSuccessStatusCode();

                var detailsJson = await detailsResponse.Content.ReadAsStringAsync();
                var workItemResult = JsonSerializer.Deserialize<JsonElement>(detailsJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var fields = workItemResult.GetProperty("fields");
                var workItem = new WorkItem();
                workItem.Id = workItemResult.GetProperty("id").GetInt32();
                workItem.Title = fields.TryGetProperty("System.Title", out var title) ? title.GetString() : null;
                workItem.State = fields.TryGetProperty("System.State", out var state) ? state.GetString() : null;
                //workItem.AssignedTo = fields.TryGetProperty("System.AssignedTo", out var assignedTo) ? assignedTo.GetString() : null;
                workItem.WorkItemType = fields.TryGetProperty("System.WorkItemType", out var workItemType) ? workItemType.GetString() : null;
                workItem.CreatedDate = ParseDateFromJsonElement(fields, "System.CreatedDate");
                workItem.ChangedDate = ParseDateFromJsonElement(fields, "System.ChangedDate");

                return workItem;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private DateTime? ParseDate(object dateValue)
        {
            if (dateValue == null) return null;

            var dateElement = (JsonElement)dateValue;
            if (dateElement.ValueKind == JsonValueKind.String)
            {
                if (DateTime.TryParse(dateElement.GetString(), out var date))
                    return date;
            }
            return null;
        }

        private DateTime? ParseDateFromJsonElement(JsonElement fields, string propertyName)
        {
            if (fields.TryGetProperty(propertyName, out var dateElement))
            {
                return ParseDate(dateElement);
            }
            return null;
        }
    }
}
