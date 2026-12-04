using Inttegro.Http;

namespace Inttegro.Resources;

public class CouponsResource
{
    private readonly ApiClient _client;
    internal CouponsResource(ApiClient client) => _client = client;

    public Task<Coupon> CreateAsync(object payload, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        WriteAsync("/coupons/create", payload, idempotencyKey, cancellationToken);
    public Task<Coupon> CreateAsync(CreateCouponRequest payload, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CreateAsync((object)payload, idempotencyKey, cancellationToken);
    public Task<Coupon> LookupAsync(string couponId, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<Coupon>("/coupons/lookup", "coupon", new { coupon_id = couponId }, cancellationToken);
    public Task<Coupon> UpdateAsync(UpdateCouponRequest payload, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        WriteAsync("/coupons/update", payload, idempotencyKey, cancellationToken);
    public Task<CouponPage> PageAsync(CouponPageRequest payload, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<CouponPage>("/coupons/page", "page", payload, cancellationToken);
    public Task<Coupon> ArchiveAsync(string couponId, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        WriteAsync("/coupons/archive", new { coupon_id = couponId }, idempotencyKey, cancellationToken);

    private Task<Coupon> WriteAsync(string path, object payload, string? key, CancellationToken token) =>
        _client.PostResourceWithHeadersAsync<Coupon>(path, "coupon", payload, Headers(key), token);
    private static Dictionary<string, string> Headers(string? key) =>
        key is null ? [] : new() { ["Idempotency-Key"] = key };
}

public class DiscountsResource
{
    private readonly ApiClient _client;
    internal DiscountsResource(ApiClient client) => _client = client;

    public Task<Discount> CreateAsync(object payload, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        WriteAsync("/discounts/create", payload, idempotencyKey, cancellationToken);
    public Task<Discount> CreateAsync(CreateDiscountRequest payload, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CreateAsync((object)payload, idempotencyKey, cancellationToken);
    public Task<Discount> LookupAsync(string discountId, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<Discount>("/discounts/lookup", "discount", new { discount_id = discountId }, cancellationToken);
    public Task<Discount> UpdateAsync(UpdateDiscountRequest payload, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        WriteAsync("/discounts/update", payload, idempotencyKey, cancellationToken);
    public Task<DiscountPage> PageAsync(DiscountPageRequest payload, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<DiscountPage>("/discounts/page", "page", payload, cancellationToken);
    public Task<Discount> ArchiveAsync(string discountId, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        WriteAsync("/discounts/archive", new { discount_id = discountId }, idempotencyKey, cancellationToken);

    private Task<Discount> WriteAsync(string path, object payload, string? key, CancellationToken token) =>
        _client.PostResourceWithHeadersAsync<Discount>(path, "discount", payload, Headers(key), token);
    private static Dictionary<string, string> Headers(string? key) =>
        key is null ? [] : new() { ["Idempotency-Key"] = key };
}

public class PromotionsResource
{
    private readonly ApiClient _client;
    internal PromotionsResource(ApiClient client) => _client = client;

    public Task<Promotion> CreateAsync(object payload, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        WriteAsync("/promos/create", payload, idempotencyKey, cancellationToken);
    public Task<Promotion> CreateAsync(CreatePromotionRequest payload, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        CreateAsync((object)payload, idempotencyKey, cancellationToken);
    public Task<Promotion> LookupAsync(string promoId, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<Promotion>("/promos/lookup", "promo", new { promo_id = promoId }, cancellationToken);
    public Task<Promotion> UpdateAsync(UpdatePromotionRequest payload, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        WriteAsync("/promos/update", payload, idempotencyKey, cancellationToken);
    public Task<PromotionPage> PageAsync(PromotionPageRequest payload, CancellationToken cancellationToken = default) =>
        _client.PostResourceAsync<PromotionPage>("/promos/page", "page", payload, cancellationToken);
    public Task<Promotion> ActivateAsync(string promoId, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        ActionAsync("/promos/activate", promoId, idempotencyKey, cancellationToken);
    public Task<Promotion> DeactivateAsync(string promoId, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        ActionAsync("/promos/deactivate", promoId, idempotencyKey, cancellationToken);
    public Task<Promotion> ArchiveAsync(string promoId, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        ActionAsync("/promos/archive", promoId, idempotencyKey, cancellationToken);
    public Task<Promotion> AdjustScheduleAsync(string promoId, DateTimeOffset endsAt, string? reason = null, string? idempotencyKey = null, CancellationToken cancellationToken = default) =>
        WriteAsync("/promos/adjust_schedule", new { promo_id = promoId, ends_at = endsAt, reason }, idempotencyKey, cancellationToken);

    private Task<Promotion> ActionAsync(string path, string promoId, string? key, CancellationToken token) =>
        WriteAsync(path, new { promo_id = promoId }, key, token);
    private Task<Promotion> WriteAsync(string path, object payload, string? key, CancellationToken token) =>
        _client.PostResourceWithHeadersAsync<Promotion>(path, "promo", payload, Headers(key), token);
    private static Dictionary<string, string> Headers(string? key) =>
        key is null ? [] : new() { ["Idempotency-Key"] = key };
}
