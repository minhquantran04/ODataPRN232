using JobAPI.DTOs;

namespace JobMVC.APIService
{
    public class ODataJobResponse
    {
        public List<JobReadDto> Jobs { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;
    }

    public class ODataRawResponse
    {
        public List<JobReadDto>? Value { get; set; } = new();

        [System.Text.Json.Serialization.JsonPropertyName("@odata.count")]
        public int OdataCount { get; set; }
    }
}
