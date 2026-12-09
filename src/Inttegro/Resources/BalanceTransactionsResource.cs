using System.Text.Json;
using System.Text.Json.Nodes;
using Inttegro.Http;

namespace Inttegro.Resources;

public class BalanceTransactionsResource
{
    private readonly ApiClient _client;

    internal BalanceTransactionsResource(ApiClient client) => _client = client;

    public Task<BalanceTransaction> LookupAsync(string transactionId, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<BalanceTransaction>("/balance_transactions/lookup", "transaction", new { transaction_id = transactionId }, cancellationToken);

    public Task<BalanceTransactionPage> PageAsync(object? payload = null, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<BalanceTransactionPage>("/balance_transactions/page", "page", WithPaginationDefaults(payload), cancellationToken);

    private static JsonObject WithPaginationDefaults(object? payload)
    {
        var pagination = JsonSerializer.SerializeToNode(payload ?? new { })?.AsObject() ?? new JsonObject();
        // The API requires both keys. Nullish defaults preserve an explicit page
        // number of zero, which requests an empty page.
        if (!pagination.TryGetPropertyValue("page_number", out var number) || number is null)
            pagination["page_number"] = 1;
        if (!pagination.TryGetPropertyValue("page_size", out var size) || size is null)
            pagination["page_size"] = 20;
        return pagination;
    }
}
