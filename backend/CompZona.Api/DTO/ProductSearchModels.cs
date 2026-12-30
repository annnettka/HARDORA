using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CompZona.Api.DTO
{
    public sealed class PriceDto
    {
        public decimal? from { get; set; }
        public decimal? to { get; set; }
    }

    public sealed class SearchRequest
    {
        [StringLength(64)] public string? productType { get; set; }
        [StringLength(120)] public string? category { get; set; }

        [StringLength(120)] public string? peripheralKind { get; set; }
        [StringLength(120)] public string? partKind { get; set; }

        public PriceDto? price { get; set; }

        public Dictionary<string, List<string>>? filters { get; set; }

        [StringLength(32)] public string? sort { get; set; } = "recommended";
        [StringLength(150)] public string? search { get; set; }

        [Range(1, 10000)] public int page { get; set; } = 1;
        [Range(1, 60)] public int pageSize { get; set; } = 12;
        public bool includeFacets { get; set; } = true;
    }

    public sealed class FacetValueDto
    {
        public string value { get; set; } = "";
        public int count { get; set; }

        public FacetValueDto() { }

        public FacetValueDto(string value, int count)
        {
            this.value = value;
            this.count = count;
        }
    }

    public sealed class SearchResponse
    {
        public required IReadOnlyList<ProductSearchResponse> items { get; set; }
        public required int total { get; set; }
        public required int page { get; set; }
        public required int pages { get; set; }
        public required Dictionary<string, List<FacetValueDto>> facets { get; set; }
        public bool facetsOmitted { get; set; }
    }
}
