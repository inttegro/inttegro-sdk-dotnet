using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using Inttegro.Money;

namespace Inttegro;

public sealed class OfferProfile
{
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("about")] public string? About { get; set; }
}

public sealed class OfferDuration
{
    [JsonPropertyName("value")] public int? Value { get; set; }
    [JsonPropertyName("unit")] public string? Unit { get; set; }
}

public sealed class CouponPromoDefaults
{
    [JsonPropertyName("duration")] public OfferDuration? Duration { get; set; }
}

public sealed class CouponBenefit
{
    [JsonPropertyName("type")] public string? Type { get; set; }
    [JsonPropertyName("percent_off")] public Dictionary<string, object?>? PercentOff { get; set; }
    [JsonPropertyName("amount_off")] public Dictionary<string, object?>? AmountOff { get; set; }
}

public sealed class Coupon
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("code")] public string? Code { get; set; }
    [JsonPropertyName("profile")] public OfferProfile? Profile { get; set; }
    [JsonPropertyName("reference")] public string? Reference { get; set; }
    [JsonPropertyName("active")] public bool Active { get; set; }
    [JsonPropertyName("benefits")] public List<CouponBenefit>? Benefits { get; set; }
    [JsonPropertyName("promo_defaults")] public CouponPromoDefaults? PromoDefaults { get; set; }
    [JsonPropertyName("custom_data")] public Dictionary<string, string>? CustomData { get; set; }
    [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
    [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }
    [JsonPropertyName("archived_at")] public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class CreateCouponRequest
{
    [JsonPropertyName("code")] public string? Code { get; set; }
    [JsonPropertyName("profile")] public OfferProfile? Profile { get; set; }
    [JsonPropertyName("benefits")] public List<CouponBenefit>? Benefits { get; set; }
    [JsonPropertyName("promo_defaults")] public CouponPromoDefaults? PromoDefaults { get; set; }
    [JsonPropertyName("reference")] public string? Reference { get; set; }
    [JsonPropertyName("custom_data")] public Dictionary<string, object?>? CustomData { get; set; }
}

public sealed class UpdateCouponRequest
{
    [JsonPropertyName("coupon_id")] public string? CouponId { get; set; }
    [JsonPropertyName("profile")] public OfferProfile? Profile { get; set; }
    [JsonPropertyName("reference")] public string? Reference { get; set; }
    [JsonPropertyName("promo_defaults")] public CouponPromoDefaults? PromoDefaults { get; set; }
}

public sealed class CouponPageRequest
{
    [JsonPropertyName("page_number")] public int? PageNumber { get; set; }
    [JsonPropertyName("page_size")] public int? PageSize { get; set; }
}

public sealed class CouponPage
{
    [JsonPropertyName("number")] public int? Number { get; set; }
    [JsonPropertyName("size")] public int? Size { get; set; }
    [JsonPropertyName("coupons")] public List<Coupon>? Coupons { get; set; }
}

public sealed class Discount
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("profile")] public OfferProfile? Profile { get; set; }
    [JsonPropertyName("reference")] public string? Reference { get; set; }
    [JsonPropertyName("conditions")] public List<Dictionary<string, object?>>? Conditions { get; set; }
    [JsonPropertyName("applies_to")] public List<Dictionary<string, object?>>? AppliesTo { get; set; }
    [JsonPropertyName("benefit")] public Dictionary<string, object?>? Benefit { get; set; }
    [JsonPropertyName("active")] public bool Active { get; set; }
    [JsonPropertyName("custom_data")] public Dictionary<string, string>? CustomData { get; set; }
    [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
    [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }
    [JsonPropertyName("archived_at")] public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class CreateDiscountRequest
{
    [JsonPropertyName("profile")] public OfferProfile? Profile { get; set; }
    [JsonPropertyName("conditions")] public List<Dictionary<string, object?>>? Conditions { get; set; }
    [JsonPropertyName("applies_to")] public List<Dictionary<string, object?>>? AppliesTo { get; set; }
    [JsonPropertyName("benefit")] public Dictionary<string, object?>? Benefit { get; set; }
    [JsonPropertyName("reference")] public string? Reference { get; set; }
    [JsonPropertyName("custom_data")] public Dictionary<string, object?>? CustomData { get; set; }
}

public sealed class DiscountCatalogTarget
{
    [JsonPropertyName("type")] public string? Type { get; set; }
    [JsonPropertyName("id")] public string? Id { get; set; }
}

public sealed class UpdateDiscountRequest
{
    [JsonPropertyName("discount_id")] public string? DiscountId { get; set; }
    [JsonPropertyName("profile")] public OfferProfile? Profile { get; set; }
    [JsonPropertyName("reference")] public string? Reference { get; set; }
    [JsonPropertyName("assign_catalog_target")] public DiscountCatalogTarget? AssignCatalogTarget { get; set; }
}

public sealed class DiscountPageRequest
{
    [JsonPropertyName("page_number")] public int? PageNumber { get; set; }
    [JsonPropertyName("page_size")] public int? PageSize { get; set; }
}

public sealed class DiscountPage
{
    [JsonPropertyName("number")] public int? Number { get; set; }
    [JsonPropertyName("size")] public int? Size { get; set; }
    [JsonPropertyName("discounts")] public List<Discount>? Discounts { get; set; }
}

public sealed class PromotionSchedule
{
    [JsonPropertyName("starts_at")] public DateTimeOffset? StartsAt { get; set; }
    [JsonPropertyName("ends_at")] public DateTimeOffset? EndsAt { get; set; }
    [JsonPropertyName("visibility")] public string? Visibility { get; set; }
}

public sealed class Promotion
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("type")] public string? Type { get; set; }
    [JsonPropertyName("coupon")] public Dictionary<string, string>? Coupon { get; set; }
    [JsonPropertyName("discount")] public Dictionary<string, string>? Discount { get; set; }
    [JsonPropertyName("profile")] public OfferProfile? Profile { get; set; }
    [JsonPropertyName("schedule")] public PromotionSchedule? Schedule { get; set; }
    [JsonPropertyName("activation")] public Dictionary<string, string>? Activation { get; set; }
    [JsonPropertyName("priority")] public int Priority { get; set; }
    [JsonPropertyName("status")] public string? Status { get; set; }
    [JsonPropertyName("custom_data")] public Dictionary<string, string>? CustomData { get; set; }
    [JsonPropertyName("schedule_adjustments")] public List<Dictionary<string, object?>>? ScheduleAdjustments { get; set; }
    [JsonPropertyName("created_at")] public DateTimeOffset? CreatedAt { get; set; }
    [JsonPropertyName("updated_at")] public DateTimeOffset? UpdatedAt { get; set; }
    [JsonPropertyName("first_activated_at")] public DateTimeOffset? FirstActivatedAt { get; set; }
    [JsonPropertyName("activated_at")] public DateTimeOffset? ActivatedAt { get; set; }
    [JsonPropertyName("deactivated_at")] public DateTimeOffset? DeactivatedAt { get; set; }
    [JsonPropertyName("archived_at")] public DateTimeOffset? ArchivedAt { get; set; }
}

public sealed class CreatePromotionRequest
{
    [JsonPropertyName("type")] public string? Type { get; set; }
    [JsonPropertyName("coupon")] public Dictionary<string, string>? Coupon { get; set; }
    [JsonPropertyName("discount")] public Dictionary<string, string>? Discount { get; set; }
    [JsonPropertyName("profile")] public OfferProfile? Profile { get; set; }
    [JsonPropertyName("schedule")] public PromotionSchedule? Schedule { get; set; }
    [JsonPropertyName("activation")] public Dictionary<string, string>? Activation { get; set; }
    [JsonPropertyName("priority")] public int? Priority { get; set; }
    [JsonPropertyName("custom_data")] public Dictionary<string, object?>? CustomData { get; set; }
}

public sealed class UpdatePromotionRequest
{
    [JsonPropertyName("promo_id")] public string? PromoId { get; set; }
    [JsonPropertyName("profile")] public OfferProfile? Profile { get; set; }
    [JsonPropertyName("schedule")] public PromotionSchedule? Schedule { get; set; }
    [JsonPropertyName("activation")] public Dictionary<string, string>? Activation { get; set; }
    [JsonPropertyName("priority")] public int? Priority { get; set; }
    [JsonPropertyName("custom_data")] public Dictionary<string, object?>? CustomData { get; set; }
}

public sealed class PromotionPageRequest
{
    [JsonPropertyName("page_number")] public int? PageNumber { get; set; }
    [JsonPropertyName("page_size")] public int? PageSize { get; set; }
    [JsonPropertyName("include_targets")] public bool? IncludeTargets { get; set; }
    [JsonPropertyName("target_type")] public string? TargetType { get; set; }
    [JsonPropertyName("target_id")] public string? TargetId { get; set; }
}

public sealed class PromotionPage
{
    [JsonPropertyName("number")] public int? Number { get; set; }
    [JsonPropertyName("size")] public int? Size { get; set; }
    [JsonPropertyName("promos")] public List<Promotion>? Promotions { get; set; }
    [JsonPropertyName("coupons")] public List<Coupon>? Coupons { get; set; }
    [JsonPropertyName("discounts")] public List<Discount>? Discounts { get; set; }
}
