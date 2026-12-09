## [Unreleased]

## [15.0.0] - 2026-12-09

- **Breaking:** renamed redundant bank-account and wallet type prefixes.
- **Breaking:** aligned balance-transaction models to the public contract, including payment amount partitions.

## [14.2.0] - 2026-12-04

- Added typed coupon, discount, and promotion resources covering their complete
  public operation sets.

## [14.1.0] - 2026-12-02

- Added strongly typed payout settings operations for configuring GHS amount
  limits and selecting the balance-transaction aging specification.

## [14.0.0] - 2026-11-23

- **Breaking:** removed provider-specific Chime delivery-event fields and the
  internal email-event ingestion model from the public SDK.
- **Breaking:** removed private document-delivery failure details and response
  fields the API does not return.
- Replaced known dictionary-shaped response data with typed application
  capability and document-delivery models.
- Added typed lookup of effective, non-secret Chime delivery settings.

## [13.1.0] - 2026-11-07

- Added typed response-projection metadata with resource-level `Pick` and
  `Omit` selections.
- Restricted idempotency keys to request metadata and the `Idempotency-Key`
  header.

## [13.0.0] - 2026-11-06

- **Breaking:** renamed the children-policy and operating-policy
  balance-transaction aging identifier from `public_id` to `id` to match the
  public API contract.
- Added active children-policy projections to typed application create, lookup,
  and update responses.
- Added immutable version lookup and page history for children and operating
  policies.
- Added typed payout balance-transaction allocation statuses.

## [12.1.0] - 2026-11-05

- Added typed private-beta children-policy lookup and operating-policy create,
  lookup, and versioned update endpoints.
- Added typed operating-policy selection to application create and update,
  together with gated operating-policy projections on application responses.

## [12.0.0] - 2026-10-14

- **Breaking:** replaced the legacy flat payout minimum with typed
  `Limits.Amount.Min` and `Limits.Amount.Max` values.
- **Breaking:** reshaped application placement relationships around a typed
  parent identity.
- Added typed payment and payout capability lookup for the authenticated app.
- Added payment receipt data separately from invoice data.

## [11.0.0] - 2026-10-05

- **Breaking:** replaced the payout status `invalid` with `failed`.
- Added typed payout failure details with a stable reason, caller-safe detail,
  retry guidance, and a separate lifecycle timestamp.
- Added the application-scoped financial-account fingerprint to typed
  responses.

## [10.3.0] - 2026-10-03

- Added typed hosted Buy-page text overrides to Purchase Intent create,
  update, and response models, including explicit default restoration through
  the wire-shaped update overload.

## [10.2.0] - 2026-10-01

- Added typed fixed and customer-selected catalog price definitions, suggested
  contribution amounts, and order line items that couple a catalog price with
  the amount selected by the customer.

## [10.1.0] - 2026-09-27

- Added the required application-scoped customer fingerprint to typed customer
  responses for possible duplicate-record detection.

## [10.0.0] - 2026-09-23

- Breaking: replaced payout `BalanceTransactions` ID strings with typed
  contribution objects containing the source transaction's original amount and
  the exact amount allocated to the payout.
- Added complete payment balance-transaction allocation history together with
  available, pending, and spent amount partitions.

## [9.1.0] - 2026-09-21

- Added typed search across customers, financial accounts, orders, payouts, and
  products, including filters, facets, sorting, cursor pagination, totals, and
  freshness metadata.
- Added typed verification purposes for OTP initiation requests.

## [9.0.0] - 2026-09-16

- Breaking: customer create requests now expose native `Address` properties
  for billing and shipping addresses instead of untyped JSON objects.
- Standardized customer custom data on the validated `CustomDataInput` value
  while retaining open-ended JSON serialization.

## [8.0.0] - 2026-09-14

- Breaking: replaced payout dictionaries and anonymous payloads with named
  request, response, settings, page, error, and destination models.
- Made `Ghs` the explicit supported payout-destination property and exposed
  payout timestamps as `DateTimeOffset` values.
- Removed server-internal purchase-intent activity response models and exposed
  refund order and cancellation context.

## [7.1.0] - 2026-09-12

- Added opt-in response envelopes that expose status, headers, request IDs,
  retry hints, and response metadata without changing existing resource return
  values.
- Added fluent domain helpers for common resource state and actionability checks.

## [7.0.0] - 2026-09-10

- Breaking: replaced generic dictionaries with named models for balances, purchase intents, products, payment methods, payments, and orders.
- Breaking: exposed API timestamps as `DateTimeOffset` values and accepted them in timestamp request objects.

## [6.2.0] - 2026-09-06

- Added opt-in, typed error reporting to application-owned collectors with privacy-safe payloads, stable fingerprints, isolated reporter failures, and no reporting work when unconfigured.

## [6.1.0] - 2026-09-04

- Added vendor-neutral `ActivitySource` spans for logical SDK operations, HTTP attempts, response receipt, decoding, and safe failure categories.
- Added W3C trace-context propagation and per-client telemetry disabling without a runtime package dependency.
- Kept request bodies, credentials, resource identifiers, dynamic URLs, and exception details out of telemetry.

## [6.0.0] - 2026-09-03

- Breaking: moved wallet types into the `Inttegro.Wallets` namespace.
- Breaking: moved financial-account bank types into the `Inttegro.BankAccounts` namespace.
- Kept financial-account lifecycle types in the root `Inttegro` namespace.

## [5.0.0] - 2026-09-03

- Breaking: replaced the catch-all `ApiEnums` constant container with native top-level domain enum types.
- Added exact wire-value JSON serialization for the new domain enums.

## [4.0.0] - 2026-09-03

- Breaking: replaced order-prefixed payment models with semantic `Payment`, `PaymentAttempt`, `PaymentNextAction`, and payout-configuration types.
- Added native payment enums with exact wire-value serialization and removed their duplicate `ApiEnums` constants.
- Separated request and response amount, price, and order line-item types.

## [3.0.1] - 2026-09-03

- Corrected the transport user agent and README to match the direct domain return API.

## [3.0.0] - 2026-09-03

- Breaking: resource methods now return concrete domain objects and pages instead of the generic transport response.
- Breaking: removed the public response wrapper and renamed payment result status constants to `PaymentResultStatus`.

## [2.0.0] - 2026-09-02

- Breaking: moved public request, response, enum, and domain types from `Inttegro.Models` to `Inttegro`.

## [1.0.0] - 2026-09-01

- Breaking: renamed the package, namespaces, client, response, and exception types to `Inttegro`.
- Aligned package metadata, examples, and the transport user agent with the public Inttegro service name.
