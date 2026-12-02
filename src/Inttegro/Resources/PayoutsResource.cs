using Inttegro.Http;
using Inttegro;
using Inttegro.Validation;

namespace Inttegro.Resources;

public class PayoutsResource
{
    private readonly ApiClient _client;

    internal PayoutsResource(ApiClient client) => _client = client;

    public Task<PayoutSettingsMutation> SetDestinationsAsync(PayoutDestinations destinations, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PayoutSettingsMutation>("/payouts/set_destinations", "settings", new { destinations }, cancellationToken);

    public Task<PayoutSettingsMutation> SetDestinationsAsync(PayoutSetDestinationsRequest payload, CancellationToken cancellationToken = default)
    {
        RequestValidator.Require(payload.Destinations, "destinations");
        return _client.PostResourceAsync<PayoutSettingsMutation>("/payouts/set_destinations", "settings", payload, cancellationToken);
    }

    /// <summary>Updates the inclusive payout amount range for GHS.</summary>
    /// <remarks>
    /// Amounts are integral minor units, so <c>25000</c> represents GHS 250.00.
    /// The minimum must not exceed the maximum, and both values must be permitted
    /// by the application's operating policy.
    /// </remarks>
    /// <param name="payload">The typed currency-specific payout limits to apply.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>The effective payout settings after the update.</returns>
    public Task<PayoutSettingsMutation> SetLimitsAsync(SetPayoutLimitsRequest payload, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PayoutSettingsMutation>("/payouts/set_limits", "settings", payload, cancellationToken);

    /// <summary>Selects when balance transactions become eligible for future payouts.</summary>
    /// <remarks>
    /// The selected rule must be permitted by the application's operating policy.
    /// Changing the rule does not rewrite payouts that have already been created.
    /// </remarks>
    /// <param name="payload">The canonical balance-transaction aging rule to apply.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    /// <returns>The effective payout settings after the update.</returns>
    public Task<PayoutSettingsMutation> SetBTAgingSpecAsync(SetPayoutBTAgingSpecRequest payload, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PayoutSettingsMutation>("/payouts/set_bt_aging_spec", "settings", payload, cancellationToken);

    public Task<PayoutSettingsLookup> SettingsAsync(CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PayoutSettingsLookup>("/payouts/settings", "settings", new { }, cancellationToken);

    public Task<PayoutSettingsMutation> DisableAutomaticAsync(CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PayoutSettingsMutation>("/payouts/disable", "settings", new { }, cancellationToken);

    public Task<PayoutSettingsMutation> EnableAutomaticAsync(CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PayoutSettingsMutation>("/payouts/enable", "settings", new { }, cancellationToken);

    public Task<PayoutSettingsMutation> EnableFXAsync(CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PayoutSettingsMutation>("/payouts/enable_fx", "settings", new { }, cancellationToken);

    public Task<PayoutSettingsMutation> DisableFXAsync(CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PayoutSettingsMutation>("/payouts/disable_fx", "settings", new { }, cancellationToken);

    public Task<PayoutPage> PageAsync(PayoutPageRequest payload, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PayoutPage>("/payouts/page", "page", payload, cancellationToken);

    public Task<ResourceSearchPage> SearchAsync(ResourceSearchRequest payload, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<ResourceSearchPage>("/payouts/search", "search", payload, cancellationToken);

    public Task<Payout> LookupAsync(string payoutId, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<Payout>("/payouts/lookup", "payout", new { payout_id = payoutId }, cancellationToken);

    public Task<Payout> ScheduleAsync(SchedulePayoutRequest payload, CancellationToken cancellationToken = default)
    {
        RequestValidator.Require(payload.DestinationId, "destination_id");
        RequestValidator.Require(payload.Reference, "reference");
        return _client.PostResourceAsync<Payout>("/payouts/schedule", "payout", payload, cancellationToken);
    }

    public Task<Payout> CancelAsync(string payoutId, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<Payout>("/payouts/cancel", "payout", new { payout_id = payoutId }, cancellationToken);

    public Task<Payout> CancelAsync(CancelPayoutRequest payload, CancellationToken cancellationToken = default)
    {
        RequestValidator.Require(payload.PayoutId, "payout_id");
        return _client.PostResourceAsync<Payout>("/payouts/cancel", "payout", payload, cancellationToken);
    }
}
