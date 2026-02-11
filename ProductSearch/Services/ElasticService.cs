using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.QueryDsl;
using ProductSearchAPI.Models;

public class ElasticService
{
    private readonly ElasticsearchClient _client;
    private const string IndexName = "products";

    public ElasticService(ElasticsearchClient client)
    {
        _client = client;
    }
    public async Task IndexProductsAsync(IEnumerable<Product> products)
    {
        await _client.BulkAsync(b => b
            .Index(IndexName)
            .IndexMany(products));
    }

    public async Task<SearchResponse<Product>> SearchAsync(ProductSearchRequest req)
    {
        var filters = new List<Query>();

        if (!string.IsNullOrEmpty(req.Category))
        {
            filters.Add(new TermQuery
            {
                Field = "category.keyword",
                Value = req.Category
            });
        }

        if (req.MinPrice.HasValue || req.MaxPrice.HasValue)
        {
            filters.Add(new NumberRangeQuery
            {
                Field = "price",
                Gte = (Number?)(req.MinPrice.HasValue ? req.MinPrice.Value : 0),
                Lte = (Number?)(req.MaxPrice.HasValue ? req.MaxPrice.Value : 0)
            });
        }

        Query searchQuery;

        if (string.IsNullOrEmpty(req.Search))
        {
            searchQuery = new MatchAllQuery();
        }
        else
        {
            searchQuery = new MultiMatchQuery
            {
                Query = req.Search,
                Fields = new Field[]
                {
                "name",
                "description"
                }
            };
        }

        return await _client.SearchAsync<Product>(s => s
            .Index(IndexName)
            .From((req.Page - 1) * req.PageSize)
            .Size(req.PageSize)
            .Query(q => q.Bool(b => b
                .Must(searchQuery)
                .Filter(filters)
            ))
        );
    }
    // Auto-complete
    public async Task<SearchResponse<Product>> SuggestAsync(string text)
    {
        return await _client.SearchAsync<Product>(s => s
            .Index(IndexName)
            .Size(5)
            .Query(q => q
                .Prefix(p => p
                    .Field(f => f.Name)
                    .Value(text)
                )
            )
        );
    }


}
