using JobMVC.DTOs;
using SharedLibrary.Formatters;
using SharedLibrary.Services;
using System.Text.Json;

namespace JobMVC.APIService
{
    public interface IJobApiService : IBaseApiService<JobReadDto, JobCreateDto, JobUpdateDto>
    {
        Task<ODataJobResponse> GetJobsWithODataAsync(
            int pageIndex = 1,
            int pageSize = 10,
            string searchTerm = "",
            string sortBy = "CreatedAt",
            string sortOrder = "desc");
    }

    public class JobApiService(HttpClient httpClient)
        : BaseApiService<JobReadDto, JobCreateDto, JobUpdateDto>(httpClient), IJobApiService
    {
        protected override string Endpoint => "api/job";
        protected override IValueFormatter ValueFormatter => CsvFormatter.Instance;

        public async Task<ODataJobResponse> GetJobsWithODataAsync(
            int pageIndex = 1,
            int pageSize = 10,
            string searchTerm = "",
            string sortBy = "CreatedAt",
            string sortOrder = "desc")
        {
            var skip = (pageIndex - 1) * pageSize;

            var url = $"odata/Jobs?$top={pageSize}&$skip={skip}&$count=true&$orderby={sortBy} {sortOrder}";

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var encodedSearch = Uri.EscapeDataString(searchTerm);
                url += $"&$filter=contains(Title,'{encodedSearch}') or contains(Company,'{encodedSearch}')";
            }

            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var odataResult = JsonSerializer.Deserialize<ODataRawResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return new ODataJobResponse
            {
                Jobs = odataResult?.Value ?? [],
                TotalCount = odataResult?.OdataCount ?? 0,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }
    }
}
