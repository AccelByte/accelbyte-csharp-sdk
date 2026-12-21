// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Platform.Models
{
    /// <summary>Achievement information linked to an item or entitlement.</summary>
    public class AchievementInfo
    {
        /// <summary>Achievement id</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Achievement display name</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Achievement progress</summary>
        [JsonProperty("progressState")]
        public string? ProgressState { get; set; }
        /// <summary>Achievement progression</summary>
        [JsonProperty("progression")]
        public Dictionary<string, object>? Progression { get; set; }
        /// <summary>Unique identifier for the service configuration.</summary>
        [JsonProperty("serviceConfigId")]
        public string? ServiceConfigId { get; set; }
    }

    /// <summary>Chained trade action with status tracking for a user.</summary>
    public class Action
    {
        /// <summary>List of trade operations executed as part of this action.</summary>
        [JsonProperty("operations")]
        public List<Operation>? Operations { get; set; }
        /// <summary>Current status of the action. Valid values: FAILED, INIT, SKIPPED, SUCCESS.</summary>
        [JsonProperty("status")]
        public ActionStatus? Status { get; set; }
        /// <summary>Reason for the current action status, if applicable.</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ActionStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "SKIPPED")]
        SKIPPED,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Represents the request to commit a chained trade action.</summary>
    public class ActionRequest
    {
        /// <summary>List of operations to execute as part of this action.</summary>
        [JsonProperty("operations")]
        public List<OperationRequest>? Operations { get; set; }
        /// <summary>AccelByte user ID submitting the action.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>Additional metadata associated with a payment transaction.</summary>
    public class AdditionalData
    {
        /// <summary>Masked card details shown as a payment summary.</summary>
        [JsonProperty("cardSummary")]
        public string? CardSummary { get; set; }
    }

    /// <summary>Additional data attached to an entitlement transaction.</summary>
    public class AdditionalDataEntitlement
    {
        /// <summary>Client-provided transaction reference for this entitlement.</summary>
        [JsonProperty("clientTransaction")]
        public List<ClientTransaction>? ClientTransaction { get; set; }
        /// <summary>Unique identifier for the associated entitlement.</summary>
        [JsonProperty("entitlementId")]
        public string? EntitlementId { get; set; }
        /// <summary>Number of uses consumed from this entitlement.</summary>
        [JsonProperty("usageCount")]
        public int? UsageCount { get; set; }
    }

    /// <summary>A DTO object for admin entitlement decrement.</summary>
    public class AdminEntitlementDecrement
    {
        /// <summary>Arbitrary metadata forwarded to AGS events; not stored in the database.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Options for OPTIONBOX entitlements specifying which box item to select.</summary>
        [JsonProperty("options")]
        public List<string>? Options { get; set; }
        /// <summary>User platform</summary>
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        /// <summary>Optional unique request ID for idempotent decrement operations.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>The count to decrease, 1 for default, option box entitlement only allow 1</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    /// <summary>A DTO object for sell entitlement.</summary>
    public class AdminEntitlementSoldRequest
    {
        /// <summary>User platform</summary>
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        /// <summary>Optional unique request ID for idempotent sell operations.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>The use count to sell, 1 for default, durable entitlement only allow 1</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    /// <summary>Order creation request for administrative use.</summary>
    public class AdminOrderCreate
    {
        /// <summary>Currency code, should match currency code in item region data</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Namespace for the currency; required when skipPriceValidation is active in options.</summary>
        [JsonProperty("currencyNamespace")]
        public string? CurrencyNamespace { get; set; }
        /// <summary>Discount codes to apply to the order; 1 to 10 codes per request.</summary>
        [JsonProperty("discountCodes")]
        public List<string>? DiscountCodes { get; set; }
        /// <summary>Discounted price of order, this should match (item_discounted_price * quantity) ifitem discounted price is available, otherwise it should equal to (item_price * quantity) if item is not flexible bundle, if item is flexible bundle, item discounted price should equal estimate discounted price.</summary>
        [JsonProperty("discountedPrice")]
        public int DiscountedPrice { get; set; }
        /// <summary>Platform the user is playing on, used to grant platform-specific entitlements.</summary>
        [JsonProperty("entitlementPlatform")]
        public AdminOrderCreateEntitlementPlatform? EntitlementPlatform { get; set; }
        /// <summary>Extra field to store external order information</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Unique identifier for the item to order.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Language tag for localized content (e.g., en, en-US).</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Creation options</summary>
        [JsonProperty("options")]
        public OrderCreationOptions? Options { get; set; }
        /// <summary>Platform the user is playing on, used to process payment.</summary>
        [JsonProperty("platform")]
        public AdminOrderCreatePlatform? Platform { get; set; }
        /// <summary>Price of order, should match (item_price * quantity) if item is not flexible bundle, should use flexible estimate price if item is flexible bundle</summary>
        [JsonProperty("price")]
        public int? Price { get; set; }
        /// <summary>Quantity of item, min is 1, and will default use 1 and ignore this quantity field if item is flexible bundle</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>URL to redirect the user to after completing real payment.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Whether this is a sandbox order that skips real payment processing.</summary>
        [JsonProperty("sandbox")]
        public bool? Sandbox { get; set; }
        /// <summary>Section Id, required if order consists of section item</summary>
        [JsonProperty("sectionId")]
        public string? SectionId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AdminOrderCreateEntitlementPlatform
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AdminOrderCreatePlatform
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>A DTO object for updating adyen config.</summary>
    public class AdyenConfig
    {
        /// <summary>Payment methods allowed to appear in the Adyen payment widget.</summary>
        [JsonProperty("allowedPaymentMethods")]
        public List<string>? AllowedPaymentMethods { get; set; }
        /// <summary>Api key, max length is 4096</summary>
        [JsonProperty("apiKey")]
        public string? ApiKey { get; set; }
        /// <summary>Authorise as capture means no separated capture event</summary>
        [JsonProperty("authoriseAsCapture")]
        public bool? AuthoriseAsCapture { get; set; }
        /// <summary>Payment methods blocked from appearing in the Adyen payment widget.</summary>
        [JsonProperty("blockedPaymentMethods")]
        public List<string>? BlockedPaymentMethods { get; set; }
        /// <summary>Client key, max length is 4096</summary>
        [JsonProperty("clientKey")]
        public string? ClientKey { get; set; }
        /// <summary>Adyen drop in settings json string</summary>
        [JsonProperty("dropInSettings")]
        public string? DropInSettings { get; set; }
        /// <summary>Provide the unique live url prefix from the "API URLs and Response" menu in the Adyen Customer Area. Under sandbox env, please input random words.</summary>
        [JsonProperty("liveEndpointUrlPrefix")]
        public string? LiveEndpointUrlPrefix { get; set; }
        /// <summary>Merchant account, max length is 255</summary>
        [JsonProperty("merchantAccount")]
        public string? MerchantAccount { get; set; }
        /// <summary>Notification hmac key, max length is 4096</summary>
        [JsonProperty("notificationHmacKey")]
        public string? NotificationHmacKey { get; set; }
        /// <summary>Notification password, max length is 255</summary>
        [JsonProperty("notificationPassword")]
        public string? NotificationPassword { get; set; }
        /// <summary>Notification username, max length is 255</summary>
        [JsonProperty("notificationUsername")]
        public string? NotificationUsername { get; set; }
        /// <summary>Return url, max length is 2000</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Adyen settings json string(Deprecated, please use dropInSettings field) adyen settings docs: https://docs.adyen.com/checkout/web-sdk/customization/settings/</summary>
        [JsonProperty("settings")]
        public string? Settings { get; set; }
    }

    /// <summary>A DTO object for updating alipay config.</summary>
    public class AliPayConfig
    {
        /// <summary>Alipay application ID.</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>RSA private key for signing Alipay API requests.</summary>
        [JsonProperty("privateKey")]
        public string? PrivateKey { get; set; }
        /// <summary>Alipay public key for verifying API responses.</summary>
        [JsonProperty("publicKey")]
        public string? PublicKey { get; set; }
        /// <summary>URL to redirect the user to after Alipay payment completion.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
    }

    /// <summary>Configuration for an app's publish settings, including its display name.</summary>
    public class AppConfig
    {
        /// <summary>Extend app name</summary>
        [JsonProperty("appName")]
        public string AppName { get; set; }
    }

    /// <summary>App-type entitlement details for a user, including app ID, type, item snapshot, and grant information.</summary>
    public class AppEntitlementInfo
    {
        /// <summary>AppId for APP type entitlement</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>AppType for APP type entitlement</summary>
        [JsonProperty("appType")]
        public AppEntitlementInfoAppType? AppType { get; set; }
        /// <summary>Unique identifier for the collection this entitlement belongs to.</summary>
        [JsonProperty("collectionId")]
        public string? CollectionId { get; set; }
        /// <summary>Entitlement end date</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Entitlement granted at</summary>
        [JsonProperty("grantedAt")]
        public string GrantedAt { get; set; }
        /// <summary>Unique identifier for the item associated with this entitlement.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Snapshot of the item as it existed when this entitlement was granted.</summary>
        [JsonProperty("itemSnapshot")]
        public ItemSnapshot? ItemSnapshot { get; set; }
        /// <summary>Entitlement namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Whether entitlement have origin</summary>
        [JsonProperty("noOrigin")]
        public bool? NoOrigin { get; set; }
        /// <summary>Entitlement origin</summary>
        [JsonProperty("origin")]
        public AppEntitlementInfoOrigin? Origin { get; set; }
        /// <summary>Unique sku no for item</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Entitlement start date</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>Entitlement status</summary>
        [JsonProperty("status")]
        public AppEntitlementInfoStatus Status { get; set; }
        /// <summary>Item store id, null if published store</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
        /// <summary>Entitlement owner</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppEntitlementInfoAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppEntitlementInfoOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppEntitlementInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "CONSUMED")]
        CONSUMED,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "SOLD")]
        SOLD
    }

    /// <summary>Paginated list of app entitlements for a user.</summary>
    public class AppEntitlementPagingSlicedResult
    {
        /// <summary>List of app entitlements in this page of results.</summary>
        [JsonProperty("data")]
        public List<AppEntitlementInfo>? Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>App metadata for a published item, including genre, localization, platform requirements, and media.</summary>
    public class AppInfo
    {
        /// <summary>Announcement text displayed on the app's store page.</summary>
        [JsonProperty("announcement")]
        public string? Announcement { get; set; }
        /// <summary>Ordered list of slides shown in the app's store carousel.</summary>
        [JsonProperty("carousel")]
        public List<Slide>? Carousel { get; set; }
        /// <summary>Name of the developer or studio that created the app.</summary>
        [JsonProperty("developer")]
        public string? Developer { get; set; }
        /// <summary>URL of the official community or support forum for the app.</summary>
        [JsonProperty("forumUrl")]
        public string? ForumUrl { get; set; }
        /// <summary>List of genres that classify the app.</summary>
        [JsonProperty("genres")]
        public List<AppInfoGenres>? Genres { get; set; }
        /// <summary>Unique identifier for the item this app info belongs to.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Language code for this localization.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Namespace the app belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Hardware requirements keyed by platform name.</summary>
        [JsonProperty("platformRequirements")]
        public Dictionary<string, List<Requirement>>? PlatformRequirements { get; set; }
        /// <summary>Supported platforms</summary>
        [JsonProperty("platforms")]
        public List<AppInfoPlatforms>? Platforms { get; set; }
        /// <summary>Supported player modes for the app.</summary>
        [JsonProperty("players")]
        public List<AppInfoPlayers>? Players { get; set; }
        /// <summary>Primary genre that classifies the app.</summary>
        [JsonProperty("primaryGenre")]
        public AppInfoPrimaryGenre? PrimaryGenre { get; set; }
        /// <summary>Name of the publisher who distributes the app.</summary>
        [JsonProperty("publisher")]
        public string? Publisher { get; set; }
        /// <summary>Region for which this app info applies.</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Date the app launched. Format: ISO 8601.</summary>
        [JsonProperty("releaseDate")]
        public string? ReleaseDate { get; set; }
        /// <summary>Short tagline or marketing phrase for the app.</summary>
        [JsonProperty("slogan")]
        public string? Slogan { get; set; }
        /// <summary>URL of the official website for the app.</summary>
        [JsonProperty("websiteUrl")]
        public string? WebsiteUrl { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppInfoGenres
    {
        [EnumMember(Value = "Action")]
        Action,
        [EnumMember(Value = "Adventure")]
        Adventure,
        [EnumMember(Value = "Casual")]
        Casual,
        [EnumMember(Value = "FreeToPlay")]
        FreeToPlay,
        [EnumMember(Value = "Indie")]
        Indie,
        [EnumMember(Value = "MassivelyMultiplayer")]
        MassivelyMultiplayer,
        [EnumMember(Value = "RPG")]
        RPG,
        [EnumMember(Value = "Racing")]
        Racing,
        [EnumMember(Value = "Simulation")]
        Simulation,
        [EnumMember(Value = "Sports")]
        Sports,
        [EnumMember(Value = "Strategy")]
        Strategy
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppInfoPlatforms
    {
        [EnumMember(Value = "Android")]
        Android,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Linux")]
        Linux,
        [EnumMember(Value = "MacOS")]
        MacOS,
        [EnumMember(Value = "Windows")]
        Windows
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppInfoPlayers
    {
        [EnumMember(Value = "Coop")]
        Coop,
        [EnumMember(Value = "CrossPlatformMulti")]
        CrossPlatformMulti,
        [EnumMember(Value = "LocalCoop")]
        LocalCoop,
        [EnumMember(Value = "MMO")]
        MMO,
        [EnumMember(Value = "Multi")]
        Multi,
        [EnumMember(Value = "Single")]
        Single
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppInfoPrimaryGenre
    {
        [EnumMember(Value = "Action")]
        Action,
        [EnumMember(Value = "Adventure")]
        Adventure,
        [EnumMember(Value = "Casual")]
        Casual,
        [EnumMember(Value = "FreeToPlay")]
        FreeToPlay,
        [EnumMember(Value = "Indie")]
        Indie,
        [EnumMember(Value = "MassivelyMultiplayer")]
        MassivelyMultiplayer,
        [EnumMember(Value = "RPG")]
        RPG,
        [EnumMember(Value = "Racing")]
        Racing,
        [EnumMember(Value = "Simulation")]
        Simulation,
        [EnumMember(Value = "Sports")]
        Sports,
        [EnumMember(Value = "Strategy")]
        Strategy
    }

    /// <summary>Apple IAP configuration for a namespace, including app credentials and API version.</summary>
    public class AppleIAPConfigInfo
    {
        /// <summary>Numeric app identifier as listed in App Store Connect.</summary>
        [JsonProperty("appAppleId")]
        public long? AppAppleId { get; set; }
        /// <summary>Filename of the private key file used to authenticate Apple IAP API requests.</summary>
        [JsonProperty("authKeyFileName")]
        public string? AuthKeyFileName { get; set; }
        /// <summary>Apple app bundle identifier.</summary>
        [JsonProperty("bundleId")]
        public string? BundleId { get; set; }
        /// <summary>Apple issuer id</summary>
        [JsonProperty("issuerId")]
        public string? IssuerId { get; set; }
        /// <summary>Apple key id</summary>
        [JsonProperty("keyId")]
        public string? KeyId { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>App-specific shared secret for validating receipt notifications from Apple.</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>Apple IAP API version. V2 supports subscription validation; V1 does not.</summary>
        [JsonProperty("version")]
        public AppleIAPConfigInfoVersion? Version { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppleIAPConfigInfoVersion
    {
        [EnumMember(Value = "V1")]
        V1,
        [EnumMember(Value = "V2")]
        V2
    }

    /// <summary>Request body for creating or updating the Apple IAP configuration.</summary>
    public class AppleIAPConfigRequest
    {
        /// <summary>Numeric app identifier as listed in App Store Connect.</summary>
        [JsonProperty("appAppleId")]
        public long? AppAppleId { get; set; }
        /// <summary>Apple app bundle identifier.</summary>
        [JsonProperty("bundleId")]
        public string BundleId { get; set; }
        /// <summary>Apple issuer ID used for authenticating IAP API requests.</summary>
        [JsonProperty("issuerId")]
        public string? IssuerId { get; set; }
        /// <summary>Apple key identifier paired with the authentication key file.</summary>
        [JsonProperty("keyId")]
        public string? KeyId { get; set; }
        /// <summary>App-specific shared secret for validating Apple IAP receipt notifications.</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>Apple IAP API version to use. Valid values: V1, V2.</summary>
        [JsonProperty("version")]
        public AppleIAPConfigRequestVersion? Version { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppleIAPConfigRequestVersion
    {
        [EnumMember(Value = "V1")]
        V1,
        [EnumMember(Value = "V2")]
        V2
    }

    /// <summary>Current Apple IAP API version configured for the namespace.</summary>
    public class AppleIAPConfigVersionInfo
    {
        /// <summary>Apple IAP API version. V2 supports subscription validation; V1 does not.</summary>
        [JsonProperty("version")]
        public AppleIAPConfigVersionInfoVersion? Version { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppleIAPConfigVersionInfoVersion
    {
        [EnumMember(Value = "V1")]
        V1,
        [EnumMember(Value = "V2")]
        V2
    }

    /// <summary>Apple App Store receipt submitted for IAP validation.</summary>
    public class AppleIAPReceipt
    {
        /// <summary>Only used for iOS7 style app receipts that contain auto-renewable or non-renewing subscriptions. If value is true, response includes only the latest renewal transaction for any subscriptions.</summary>
        [JsonProperty("excludeOldTransactions")]
        public bool? ExcludeOldTransactions { get; set; }
        /// <summary>Language code for this request. Format: IETF language tag (e.g., en, en-US).</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Identifier of the purchased product.</summary>
        [JsonProperty("productId")]
        public string ProductId { get; set; }
        /// <summary>The base64 encoded receipt data</summary>
        [JsonProperty("receiptData")]
        public string ReceiptData { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Identifier of the purchase transaction.</summary>
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
    }

    /// <summary>Apple IAP receipt data containing the transaction identifier.</summary>
    public class AppleIAPRequest
    {
        /// <summary>Identifier of the purchase transaction.</summary>
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
    }

    /// <summary>Localized marketing text for an app in a specific language.</summary>
    public class AppLocalization
    {
        /// <summary>Localized announcement text for this language.</summary>
        [JsonProperty("announcement")]
        public string? Announcement { get; set; }
        /// <summary>Localized tagline or marketing phrase for this language.</summary>
        [JsonProperty("slogan")]
        public string? Slogan { get; set; }
    }

    /// <summary>Fields for updating an app item's metadata and store information.</summary>
    public class AppUpdate
    {
        /// <summary>Updated list of slides for the app's store carousel.</summary>
        [JsonProperty("carousel")]
        public List<Slide>? Carousel { get; set; }
        /// <summary>Developer, it should starts and ends with alphabets uppercase/lowercase or numeric, allowed separators, these symbols ',.-, and white-space, max length is 48</summary>
        [JsonProperty("developer")]
        public string? Developer { get; set; }
        /// <summary>Forum url, max length 2000</summary>
        [JsonProperty("forumUrl")]
        public string? ForumUrl { get; set; }
        /// <summary>Updated list of genres that classify the app.</summary>
        [JsonProperty("genres")]
        public List<AppUpdateGenres>? Genres { get; set; }
        /// <summary>Localized marketing content keyed by language code.</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, AppLocalization>? Localizations { get; set; }
        /// <summary>Updated hardware requirements keyed by platform name.</summary>
        [JsonProperty("platformRequirements")]
        public Dictionary<string, List<Requirement>>? PlatformRequirements { get; set; }
        /// <summary>Supported platforms</summary>
        [JsonProperty("platforms")]
        public List<AppUpdatePlatforms>? Platforms { get; set; }
        /// <summary>Updated supported player modes for the app.</summary>
        [JsonProperty("players")]
        public List<AppUpdatePlayers>? Players { get; set; }
        /// <summary>Updated primary genre that classifies the app.</summary>
        [JsonProperty("primaryGenre")]
        public AppUpdatePrimaryGenre? PrimaryGenre { get; set; }
        /// <summary>Publisher, it should starts and ends with alphabets uppercase/lowercase or numeric, allowed separators, these symbols ',.-, and white-space, max length is 48</summary>
        [JsonProperty("publisher")]
        public string? Publisher { get; set; }
        /// <summary>Release date in format yyyy-MM-dd'T'HH:mm:ss.SSS'Z'</summary>
        [JsonProperty("releaseDate")]
        public string? ReleaseDate { get; set; }
        /// <summary>Website url, max length is 2000</summary>
        [JsonProperty("websiteUrl")]
        public string? WebsiteUrl { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppUpdateGenres
    {
        [EnumMember(Value = "Action")]
        Action,
        [EnumMember(Value = "Adventure")]
        Adventure,
        [EnumMember(Value = "Casual")]
        Casual,
        [EnumMember(Value = "FreeToPlay")]
        FreeToPlay,
        [EnumMember(Value = "Indie")]
        Indie,
        [EnumMember(Value = "MassivelyMultiplayer")]
        MassivelyMultiplayer,
        [EnumMember(Value = "RPG")]
        RPG,
        [EnumMember(Value = "Racing")]
        Racing,
        [EnumMember(Value = "Simulation")]
        Simulation,
        [EnumMember(Value = "Sports")]
        Sports,
        [EnumMember(Value = "Strategy")]
        Strategy
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppUpdatePlatforms
    {
        [EnumMember(Value = "Android")]
        Android,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Linux")]
        Linux,
        [EnumMember(Value = "MacOS")]
        MacOS,
        [EnumMember(Value = "Windows")]
        Windows
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppUpdatePlayers
    {
        [EnumMember(Value = "Coop")]
        Coop,
        [EnumMember(Value = "CrossPlatformMulti")]
        CrossPlatformMulti,
        [EnumMember(Value = "LocalCoop")]
        LocalCoop,
        [EnumMember(Value = "MMO")]
        MMO,
        [EnumMember(Value = "Multi")]
        Multi,
        [EnumMember(Value = "Single")]
        Single
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AppUpdatePrimaryGenre
    {
        [EnumMember(Value = "Action")]
        Action,
        [EnumMember(Value = "Adventure")]
        Adventure,
        [EnumMember(Value = "Casual")]
        Casual,
        [EnumMember(Value = "FreeToPlay")]
        FreeToPlay,
        [EnumMember(Value = "Indie")]
        Indie,
        [EnumMember(Value = "MassivelyMultiplayer")]
        MassivelyMultiplayer,
        [EnumMember(Value = "RPG")]
        RPG,
        [EnumMember(Value = "Racing")]
        Racing,
        [EnumMember(Value = "Simulation")]
        Simulation,
        [EnumMember(Value = "Sports")]
        Sports,
        [EnumMember(Value = "Strategy")]
        Strategy
    }

    /// <summary>Comparison operator and its display text for use in predicate evaluation.</summary>
    public class AvailableComparison
    {
        /// <summary>Available comparison</summary>
        [JsonProperty("comparison")]
        public AvailableComparisonComparison? Comparison { get; set; }
        /// <summary>Comparison text</summary>
        [JsonProperty("text")]
        public string? Text { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AvailableComparisonComparison
    {
        [EnumMember(Value = "excludes")]
        Excludes,
        [EnumMember(Value = "includes")]
        Includes,
        [EnumMember(Value = "is")]
        Is,
        [EnumMember(Value = "isGreaterThan")]
        IsGreaterThan,
        [EnumMember(Value = "isGreaterThanOrEqual")]
        IsGreaterThanOrEqual,
        [EnumMember(Value = "isLessThan")]
        IsLessThan,
        [EnumMember(Value = "isLessThanOrEqual")]
        IsLessThanOrEqual,
        [EnumMember(Value = "isNot")]
        IsNot
    }

    /// <summary>Predicate type with the comparisons and value types available for condition evaluation.</summary>
    public class AvailablePredicate
    {
        /// <summary>Available comparison list</summary>
        [JsonProperty("availableComparisons")]
        public List<AvailableComparison>? AvailableComparisons { get; set; }
        /// <summary>Available predicate type</summary>
        [JsonProperty("predicateType")]
        public AvailablePredicatePredicateType? PredicateType { get; set; }
        /// <summary>Whether show any of on config page</summary>
        [JsonProperty("showAnyOf")]
        public bool? ShowAnyOf { get; set; }
        /// <summary>Predicate value type</summary>
        [JsonProperty("valueType")]
        public AvailablePredicateValueType? ValueType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AvailablePredicatePredicateType
    {
        [EnumMember(Value = "EntitlementPredicate")]
        EntitlementPredicate,
        [EnumMember(Value = "SeasonPassPredicate")]
        SeasonPassPredicate,
        [EnumMember(Value = "SeasonTierPredicate")]
        SeasonTierPredicate,
        [EnumMember(Value = "StatisticCodePredicate")]
        StatisticCodePredicate
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum AvailablePredicateValueType
    {
        [EnumMember(Value = "List")]
        List,
        [EnumMember(Value = "Number")]
        Number,
        [EnumMember(Value = "String")]
        String
    }

    /// <summary>Current effective price for an item, including discounted price and applicable currency.</summary>
    public class AvailablePrice
    {
        /// <summary>ISO 4217 currency code for this price (e.g., USD).</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Namespace of the currency used for this price.</summary>
        [JsonProperty("currencyNamespace")]
        public string CurrencyNamespace { get; set; }
        /// <summary>Discount expire date time</summary>
        [JsonProperty("discountExpireAt")]
        public string? DiscountExpireAt { get; set; }
        /// <summary>Timestamp when the discounted price becomes available for purchase. Format: ISO 8601.</summary>
        [JsonProperty("discountPurchaseAt")]
        public string? DiscountPurchaseAt { get; set; }
        /// <summary>Current available discounted price, only calc total discounted price with un-owned durable items if it's a flexible bundle item.</summary>
        [JsonProperty("discountedPrice")]
        public int DiscountedPrice { get; set; }
        /// <summary>Timestamp when this price expires. Format: ISO 8601.</summary>
        [JsonProperty("expireAt")]
        public string? ExpireAt { get; set; }
        /// <summary>Current full price, only calc total price with un-owned durable items if it's a flexible bundle item.</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>Only have value when item is flexible bundle and the price is within the effective range</summary>
        [JsonProperty("priceDetails")]
        public List<SubItemAvailablePrice>? PriceDetails { get; set; }
        /// <summary>Timestamp when the price becomes available for purchase. Format: ISO 8601.</summary>
        [JsonProperty("purchaseAt")]
        public string? PurchaseAt { get; set; }
    }

    /// <summary>Base configuration for a custom payment gateway, including connection type and gRPC server address.</summary>
    public class BaseCustomConfig
    {
        /// <summary>Connect type: INSECURE, TLS, default is INSECURE</summary>
        [JsonProperty("connectionType")]
        public BaseCustomConfigConnectionType ConnectionType { get; set; }
        /// <summary>Plugin grpc server address: &lt;host&gt;:&lt;port&gt;</summary>
        [JsonProperty("grpcServerAddress")]
        public string GrpcServerAddress { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BaseCustomConfigConnectionType
    {
        [EnumMember(Value = "INSECURE")]
        INSECURE,
        [EnumMember(Value = "TLS")]
        TLS
    }

    /// <summary>TLS configuration specifying the root certificate file for secure connections.</summary>
    public class BaseTLSConfig
    {
        /// <summary>Filename of the root certificate used to verify TLS connections.</summary>
        [JsonProperty("rootCertFileName")]
        public string? RootCertFileName { get; set; }
    }

    /// <summary>Basic category information including the category path, parent path, timestamps, and namespace.</summary>
    public class BasicCategoryInfo
    {
        /// <summary>Hierarchical path identifying this category.</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Category created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Category namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Hierarchical path of the parent category.</summary>
        [JsonProperty("parentCategoryPath")]
        public string ParentCategoryPath { get; set; }
        /// <summary>Whether this is a root category with no parent. Defaults to false.</summary>
        [JsonProperty("root")]
        public bool? Root { get; set; }
        /// <summary>Category updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Basic item metadata including type, entitlement model, SKU, and catalog information.</summary>
    public class BasicItem
    {
        /// <summary>App id, required when itemType is APP</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>App type, required when itemType is APP</summary>
        [JsonProperty("appType")]
        public BasicItemAppType? AppType { get; set; }
        /// <summary>Unique identifier of the base app this item extends.</summary>
        [JsonProperty("baseAppId")]
        public string? BaseAppId { get; set; }
        /// <summary>Timestamp when this item was added to the catalog. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Entitlement model for this item. Valid values: CONSUMABLE, DURABLE.</summary>
        [JsonProperty("entitlementType")]
        public BasicItemEntitlementType EntitlementType { get; set; }
        /// <summary>Feature tags associated with this item.</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Unique identifier for this item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Type of item. Valid values: APP, BUNDLE, CODE, COINS, EXTENSION, INGAMEITEM, LOOTBOX, MEDIA, OPTIONBOX, SEASON, SUBSCRIPTION.</summary>
        [JsonProperty("itemType")]
        public BasicItemItemType ItemType { get; set; }
        /// <summary>Display name of the item.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace this item belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Season type, required while itemType is SEASON</summary>
        [JsonProperty("seasonType")]
        public BasicItemSeasonType? SeasonType { get; set; }
        /// <summary>Stock-keeping unit code for the item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Publication status of the item.</summary>
        [JsonProperty("status")]
        public BasicItemStatus Status { get; set; }
        /// <summary>Tags associated with this item for search and filtering.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when this item was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Item use count, required when entitlement type is consumable or itemType is COINS</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BasicItemAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BasicItemEntitlementType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BasicItemItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BasicItemSeasonType
    {
        [EnumMember(Value = "PASS")]
        PASS,
        [EnumMember(Value = "TIER")]
        TIER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BasicItemStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Payment method and provider details for a subscription billing account.</summary>
    public class BillingAccount
    {
        /// <summary>Additional payment transaction metadata.</summary>
        [JsonProperty("additionalData")]
        public AdditionalData? AdditionalData { get; set; }
        /// <summary>Payment method used (e.g., credit card, digital wallet).</summary>
        [JsonProperty("paymentMethod")]
        public string? PaymentMethod { get; set; }
        /// <summary>Payment provider processing this subscription. Valid values: ADYEN, ALIPAY, CHECKOUT, NEONPAY, PAYPAL, STRIPE, WALLET, WXPAY, XSOLLA.</summary>
        [JsonProperty("paymentProvider")]
        public BillingAccountPaymentProvider? PaymentProvider { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BillingAccountPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    /// <summary>Billing history record for a subscription charge attempt, including status, amounts, and payment details.</summary>
    public class BillingHistoryInfo
    {
        /// <summary>Charge amount</summary>
        [JsonProperty("amount")]
        public int Amount { get; set; }
        /// <summary>Payment account and method used for this billing attempt.</summary>
        [JsonProperty("billingAccount")]
        public BillingAccount? BillingAccount { get; set; }
        /// <summary>Is this payment for billing account change</summary>
        [JsonProperty("changeBillingAccount")]
        public bool? ChangeBillingAccount { get; set; }
        /// <summary>Timestamp when this billing record was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Currency details for this billing transaction.</summary>
        [JsonProperty("currency")]
        public CurrencySummary Currency { get; set; }
        /// <summary>Subscription description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>External transaction id</summary>
        [JsonProperty("extTxId")]
        public string? ExtTxId { get; set; }
        /// <summary>Unique identifier for the item in this billing record.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Payment order number associated with this billing record.</summary>
        [JsonProperty("paymentOrderNo")]
        public string? PaymentOrderNo { get; set; }
        /// <summary>Recurring order No for this billing</summary>
        [JsonProperty("recurringOrderNo")]
        public string RecurringOrderNo { get; set; }
        /// <summary>Already retry attempted No</summary>
        [JsonProperty("retryAttempted")]
        public int? RetryAttempted { get; set; }
        /// <summary>Whether this billing occurred in a sandbox (test) environment. Defaults to false.</summary>
        [JsonProperty("sandbox")]
        public bool Sandbox { get; set; }
        /// <summary>Subscription sku</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Billing history status</summary>
        [JsonProperty("status")]
        public BillingHistoryInfoStatus Status { get; set; }
        /// <summary>Human-readable reason for the current billing status.</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Unique identifier for the subscription this billing belongs to.</summary>
        [JsonProperty("subscriptionId")]
        public string SubscriptionId { get; set; }
        /// <summary>Subtotal amount before tax, in the smallest currency unit.</summary>
        [JsonProperty("subtotalPrice")]
        public int? SubtotalPrice { get; set; }
        /// <summary>Subscription title</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>Total charged amount including tax, in the smallest currency unit.</summary>
        [JsonProperty("totalPrice")]
        public int? TotalPrice { get; set; }
        /// <summary>Total tax amount, in the smallest currency unit.</summary>
        [JsonProperty("totalTax")]
        public int? TotalTax { get; set; }
        /// <summary>Transaction end time</summary>
        [JsonProperty("txEndTime")]
        public string? TxEndTime { get; set; }
        /// <summary>Timestamp when this billing record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BillingHistoryInfoStatus
    {
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CHARGE_FAILED")]
        CHARGEFAILED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED
    }

    /// <summary>Paginated list of subscription billing history records.</summary>
    public class BillingHistoryPagingSlicedResult
    {
        /// <summary>List of billing history records in this page of results.</summary>
        [JsonProperty("data")]
        public List<BillingHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>An item included in an option box or loot box, with optional coin-specific duration and expiry settings.</summary>
    public class BoxItem
    {
        /// <summary>Number of this item the user receives when opening the box.</summary>
        [JsonProperty("count")]
        public int? Count { get; set; }
        /// <summary>Duration in seconds after which this item expires once the user opens the box. Only available for OptionBox; supported item types: COINS.</summary>
        [JsonProperty("duration")]
        public int? Duration { get; set; }
        /// <summary>Expiry datetime after which the user can no longer use this item once opening the box. Only available for OptionBox; supported item types: COINS.</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Unique identifier for the item in this box.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Stock-keeping unit code of the item in this box.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Type of item in this box.</summary>
        [JsonProperty("itemType")]
        public string? ItemType { get; set; }
    }

    /// <summary>Request body for crediting virtual currency to multiple users in a single operation.</summary>
    public class BulkCreditRequest
    {
        [JsonProperty("creditRequest")]
        public CreditRequest? CreditRequest { get; set; }
        /// <summary>ISO 4217 currency code of the virtual currency to credit.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>List of AccelByte user IDs to receive the credit.</summary>
        [JsonProperty("userIds")]
        public List<string>? UserIds { get; set; }
    }

    /// <summary>Result of a bulk currency credit operation, split into succeeded and failed entries.</summary>
    public class BulkCreditResult
    {
        /// <summary>Credit results for users whose credit operation failed.</summary>
        [JsonProperty("failList")]
        public List<CreditResult>? FailList { get; set; }
        /// <summary>Overall status of the bulk operation. Valid values: FAIL, PARTIAL_SUCCESS, SUCCESS.</summary>
        [JsonProperty("status")]
        public BulkCreditResultStatus? Status { get; set; }
        /// <summary>Credit results for users whose credit operation succeeded.</summary>
        [JsonProperty("successList")]
        public List<CreditResult>? SuccessList { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BulkCreditResultStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "PARTIAL_SUCCESS")]
        PARTIALSUCCESS,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Request body for debiting virtual currency from multiple users in a single operation.</summary>
    public class BulkDebitRequest
    {
        /// <summary>ISO 4217 currency code of the virtual currency to debit.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        [JsonProperty("request")]
        public DebitByCurrencyCodeRequest? Request { get; set; }
        /// <summary>List of AccelByte user IDs to debit.</summary>
        [JsonProperty("userIds")]
        public List<string>? UserIds { get; set; }
    }

    /// <summary>Result of a bulk currency debit operation, split into succeeded and failed entries.</summary>
    public class BulkDebitResult
    {
        /// <summary>Debit results for users whose debit operation failed.</summary>
        [JsonProperty("failList")]
        public List<DebitResult>? FailList { get; set; }
        /// <summary>Overall status of the bulk operation. Valid values: FAIL, PARTIAL_SUCCESS, SUCCESS.</summary>
        [JsonProperty("status")]
        public BulkDebitResultStatus? Status { get; set; }
        /// <summary>Debit results for users whose debit operation succeeded.</summary>
        [JsonProperty("successList")]
        public List<DebitResult>? SuccessList { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BulkDebitResultStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "PARTIAL_SUCCESS")]
        PARTIALSUCCESS,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>A DTO object for granting entitlement in bulk</summary>
    public class BulkEntitlementGrantRequest
    {
        /// <summary>List of entitlement grants to apply to all specified users.</summary>
        [JsonProperty("entitlementGrantList")]
        public List<EntitlementGrant>? EntitlementGrantList { get; set; }
        /// <summary>List of AccelByte user IDs to receive the entitlements.</summary>
        [JsonProperty("userIds")]
        public List<string>? UserIds { get; set; }
    }

    /// <summary>Result of a bulk entitlement grant operation, split into succeeded and failed entries.</summary>
    public class BulkEntitlementGrantResult
    {
        /// <summary>Grant results for users whose entitlement grant failed.</summary>
        [JsonProperty("failList")]
        public List<EntitlementGrantResult>? FailList { get; set; }
        /// <summary>Overall status of the bulk operation. Valid values: FAIL, PARTIAL_SUCCESS, SUCCESS.</summary>
        [JsonProperty("status")]
        public BulkEntitlementGrantResultStatus? Status { get; set; }
        /// <summary>Grant results for users whose entitlement grant succeeded.</summary>
        [JsonProperty("successList")]
        public List<EntitlementGrantResult>? SuccessList { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BulkEntitlementGrantResultStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "PARTIAL_SUCCESS")]
        PARTIALSUCCESS,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Result of a bulk entitlement revoke operation, split into succeeded and failed entries.</summary>
    public class BulkEntitlementRevokeResult
    {
        /// <summary>Revoke results for users whose entitlement revoke failed.</summary>
        [JsonProperty("failList")]
        public List<EntitlementRevokeResult>? FailList { get; set; }
        /// <summary>Overall status of the bulk operation. Valid values: FAIL, PARTIAL_SUCCESS, SUCCESS.</summary>
        [JsonProperty("status")]
        public BulkEntitlementRevokeResultStatus? Status { get; set; }
        /// <summary>Revoke results for users whose entitlement revoke succeeded.</summary>
        [JsonProperty("successList")]
        public List<EntitlementRevokeResult>? SuccessList { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BulkEntitlementRevokeResultStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "PARTIAL_SUCCESS")]
        PARTIALSUCCESS,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Result of a bulk data operation, reporting the number of affected records.</summary>
    public class BulkOperationResult
    {
        /// <summary>Number of records affected by the bulk operation.</summary>
        [JsonProperty("affected")]
        public int? Affected { get; set; }
    }

    /// <summary>Request body for applying bulk region pricing data changes to an item.</summary>
    public class BulkRegionDataChangeRequest
    {
        /// <summary>List of region data changes to apply.</summary>
        [JsonProperty("changes")]
        public List<RegionDataChange>? Changes { get; set; }
    }

    /// <summary>Detailed item information for an item included in a bundle, including type, content, pricing, and localization data.</summary>
    public class BundledItemInfo
    {
        /// <summary>App id, required when itemType is APP</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>App type, required when itemType is APP</summary>
        [JsonProperty("appType")]
        public BundledItemInfoAppType? AppType { get; set; }
        /// <summary>Unique identifier of the base app this item extends.</summary>
        [JsonProperty("baseAppId")]
        public string? BaseAppId { get; set; }
        /// <summary>Booth name to get tickets while it's item type is CODE</summary>
        [JsonProperty("boothName")]
        public string? BoothName { get; set; }
        /// <summary>IDs of items this item is linked to.</summary>
        [JsonProperty("boundItemIds")]
        public List<string>? BoundItemIds { get; set; }
        /// <summary>Quantity of this item the user receives when the parent bundle is fulfilled.</summary>
        [JsonProperty("bundledQty")]
        public int? BundledQty { get; set; }
        /// <summary>Category path this item belongs to.</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Customized item clazz</summary>
        [JsonProperty("clazz")]
        public string? Clazz { get; set; }
        /// <summary>Timestamp when this item was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Localized short description for this item.</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Sort order for this item within its category.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Entitlement model for this item. Valid values: CONSUMABLE, DURABLE.</summary>
        [JsonProperty("entitlementType")]
        public BundledItemInfoEntitlementType EntitlementType { get; set; }
        /// <summary>Customized item properties</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Feature tags associated with this item.</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Whether flexible pricing applied, only applied if itemType is BUNDLE</summary>
        [JsonProperty("flexible")]
        public bool? Flexible { get; set; }
        /// <summary>Whether the current user has never purchased this item before.</summary>
        [JsonProperty("fresh")]
        public bool? Fresh { get; set; }
        /// <summary>List of promotional images for this item.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Inventory management settings for this item.</summary>
        [JsonProperty("inventoryConfig")]
        public InventoryConfig? InventoryConfig { get; set; }
        /// <summary>Unique identifier for this item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>ItemIds, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemIds")]
        public List<string>? ItemIds { get; set; }
        /// <summary>ItemQty, the quantity of item in itemIds, default 1, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemQty")]
        public Dictionary<string, int>? ItemQty { get; set; }
        /// <summary>Type of catalog item. Valid values: APP, BUNDLE, CODE, COINS, EXTENSION, INGAMEITEM, LOOTBOX, MEDIA, OPTIONBOX, SEASON, SUBSCRIPTION.</summary>
        [JsonProperty("itemType")]
        public BundledItemInfoItemType ItemType { get; set; }
        /// <summary>Language code for this item's localization.</summary>
        [JsonProperty("language")]
        public string Language { get; set; }
        /// <summary>Whether can be visible in Store for public user</summary>
        [JsonProperty("listable")]
        public bool? Listable { get; set; }
        /// <summary>Locale-specific extension data for this item.</summary>
        [JsonProperty("localExt")]
        public Dictionary<string, object>? LocalExt { get; set; }
        /// <summary>Full-length localized description for this item.</summary>
        [JsonProperty("longDescription")]
        public string? LongDescription { get; set; }
        /// <summary>Loot box reward configuration for this item.</summary>
        [JsonProperty("lootBoxConfig")]
        public LootBoxConfig? LootBoxConfig { get; set; }
        /// <summary>Max count, -1 means UNLIMITED, unset when itemType is CODE</summary>
        [JsonProperty("maxCount")]
        public int? MaxCount { get; set; }
        /// <summary>Max count per user, -1 means UNLIMITED</summary>
        [JsonProperty("maxCountPerUser")]
        public int? MaxCountPerUser { get; set; }
        /// <summary>Display name of the item.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace this item belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Option box selection configuration for this item.</summary>
        [JsonProperty("optionBoxConfig")]
        public OptionBoxConfig? OptionBoxConfig { get; set; }
        /// <summary>Whether this item can be purchased.</summary>
        [JsonProperty("purchasable")]
        public bool? Purchasable { get; set; }
        /// <summary>Conditions a user must meet before purchasing this item.</summary>
        [JsonProperty("purchaseCondition")]
        public PurchaseCondition? PurchaseCondition { get; set; }
        /// <summary>Recurring subscription billing configuration for this item.</summary>
        [JsonProperty("recurring")]
        public Recurring? Recurring { get; set; }
        /// <summary>Region for which this item's data applies.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Pricing and availability data keyed by region.</summary>
        [JsonProperty("regionData")]
        public List<RegionDataItem>? RegionData { get; set; }
        /// <summary>Sale and discount configuration for this item.</summary>
        [JsonProperty("saleConfig")]
        public SaleConfig? SaleConfig { get; set; }
        /// <summary>Season type, required while itemType is SEASON</summary>
        [JsonProperty("seasonType")]
        public BundledItemInfoSeasonType? SeasonType { get; set; }
        /// <summary>Whether this item can only be purchased within a specific store section.</summary>
        [JsonProperty("sectionExclusive")]
        public bool? SectionExclusive { get; set; }
        /// <summary>Whether allow to sell back to store</summary>
        [JsonProperty("sellable")]
        public bool? Sellable { get; set; }
        /// <summary>Stock-keeping unit code for the item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Whether stack the CONSUMABLE entitlement</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Publication status of the item.</summary>
        [JsonProperty("status")]
        public BundledItemInfoStatus Status { get; set; }
        /// <summary>Tags associated with this item for search and filtering.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Target currency code of coin item</summary>
        [JsonProperty("targetCurrencyCode")]
        public string? TargetCurrencyCode { get; set; }
        /// <summary>[Going to deprecate]Target item id if this item is mapping from game namespace.</summary>
        [JsonProperty("targetItemId")]
        public string? TargetItemId { get; set; }
        /// <summary>The target namespace of a cross namespace item</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>URL of the thumbnail image for this item.</summary>
        [JsonProperty("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }
        /// <summary>Display title shown for this item in the store.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>Timestamp when this item was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Item use count, required when entitlement type is consumable or itemType is COINS</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BundledItemInfoAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BundledItemInfoEntitlementType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BundledItemInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BundledItemInfoSeasonType
    {
        [EnumMember(Value = "PASS")]
        PASS,
        [EnumMember(Value = "TIER")]
        TIER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum BundledItemInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>A DTO object for changing campaign batch name.</summary>
    public class CampaignBatchNameChange
    {
        /// <summary>New batch name, can contain special character, should not start or end with whitespaces, min. 3, max. 60 characters</summary>
        [JsonProperty("newName")]
        public string? NewName { get; set; }
        /// <summary>Old batch name</summary>
        [JsonProperty("oldName")]
        public string? OldName { get; set; }
    }

    /// <summary>Name and batch numbers for a code batch within a campaign.</summary>
    public class CampaignBatchNameInfo
    {
        /// <summary>Human-readable name for this code batch.</summary>
        [JsonProperty("batchName")]
        public string BatchName { get; set; }
        /// <summary>List of batch numbers</summary>
        [JsonProperty("batchNos")]
        public List<int> BatchNos { get; set; }
    }

    /// <summary>A DTO object for creating campaign API call.</summary>
    public class CampaignCreate
    {
        /// <summary>The description of the campaign, max length is 1024 characters</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Discount configuration to apply when users redeem codes in this campaign.</summary>
        [JsonProperty("discountConfig")]
        public DiscountConfig? DiscountConfig { get; set; }
        /// <summary>Redeemable items</summary>
        [JsonProperty("items")]
        public List<RedeemableItem>? Items { get; set; }
        /// <summary>Maximum times a single user can redeem codes across this campaign. Must be -1 or greater; -1 means unlimited. Defaults to 1.</summary>
        [JsonProperty("maxRedeemCountPerCampaignPerUser")]
        public int? MaxRedeemCountPerCampaignPerUser { get; set; }
        /// <summary>Maximum times a user can redeem a single code. Must be -1 or greater; -1 means unlimited. Defaults to 1.</summary>
        [JsonProperty("maxRedeemCountPerCode")]
        public int? MaxRedeemCountPerCode { get; set; }
        /// <summary>Maximum times a single user can redeem the same code. Must be -1 or greater; -1 means unlimited. Defaults to 1.</summary>
        [JsonProperty("maxRedeemCountPerCodePerUser")]
        public int? MaxRedeemCountPerCodePerUser { get; set; }
        /// <summary>Max sale count, -1 means UNLIMITED</summary>
        [JsonProperty("maxSaleCount")]
        public int? MaxSaleCount { get; set; }
        /// <summary>The name of the campaign, it should starts and ends with alphabets uppercase/lowercase or numeric Allowed separators ',.- and white-space, max length is 48</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Redeem end time in yyyy-MM-dd'T'HH:mm:ss.SSS'Z'</summary>
        [JsonProperty("redeemEnd")]
        public string? RedeemEnd { get; set; }
        /// <summary>Redeem start time in yyyy-MM-dd'T'HH:mm:ss.SSS'Z'</summary>
        [JsonProperty("redeemStart")]
        public string? RedeemStart { get; set; }
        /// <summary>Redeem Type. Allowed values: ITEM. ITEM for default</summary>
        [JsonProperty("redeemType")]
        public CampaignCreateRedeemType? RedeemType { get; set; }
        /// <summary>The status of the campaign, default ACTIVE</summary>
        [JsonProperty("status")]
        public CampaignCreateStatus? Status { get; set; }
        /// <summary>The tags of the campaign</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Campaign type. Allowed values: REDEMPTION. REDEMPTION for default</summary>
        [JsonProperty("type")]
        public CampaignCreateType? Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CampaignCreateRedeemType
    {
        [EnumMember(Value = "DISCOUNT")]
        DISCOUNT,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CampaignCreateStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CampaignCreateType
    {
        [EnumMember(Value = "REDEMPTION")]
        REDEMPTION
    }

    /// <summary>Real-time statistics for a campaign, including remaining codes and sale progress.</summary>
    public class CampaignDynamicInfo
    {
        /// <summary>The available sale count, -1 means UNLIMITED</summary>
        [JsonProperty("availableSaleCount")]
        public int AvailableSaleCount { get; set; }
        /// <summary>The batch number marks the manually code generation</summary>
        [JsonProperty("lastBatchNo")]
        public int LastBatchNo { get; set; }
        /// <summary>The total quantity of this campaign has</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>Number of codes in this campaign that users have not yet redeemed.</summary>
        [JsonProperty("remainder")]
        public int Remainder { get; set; }
        /// <summary>Total number of codes redeemed so far in this campaign.</summary>
        [JsonProperty("saleCount")]
        public int SaleCount { get; set; }
    }

    /// <summary>Campaign interface with core identification and item data.</summary>
    public class CampaignIfc
    {
        /// <summary>Unique identifier for the campaign.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>List of redeemable items included in this campaign.</summary>
        [JsonProperty("items")]
        public List<RedeemableItem>? Items { get; set; }
        /// <summary>Display name of the campaign.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
    }

    /// <summary>Detailed campaign information including redemption limits, status, and timing.</summary>
    public class CampaignInfo
    {
        /// <summary>Booth name used for ticket generation when item type is CODE.</summary>
        [JsonProperty("boothName")]
        public string BoothName { get; set; }
        /// <summary>Timestamp when this campaign was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Campaign description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Discount configuration applied when users redeem campaign codes.</summary>
        [JsonProperty("discountConfig")]
        public DiscountConfig? DiscountConfig { get; set; }
        /// <summary>Campaign id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Redeem items</summary>
        [JsonProperty("items")]
        public List<RedeemableItem>? Items { get; set; }
        /// <summary>Maximum times a single user can redeem codes across this campaign. -1 means unlimited.</summary>
        [JsonProperty("maxRedeemCountPerCampaignPerUser")]
        public int MaxRedeemCountPerCampaignPerUser { get; set; }
        /// <summary>Maximum times a user can redeem a single code. -1 means unlimited.</summary>
        [JsonProperty("maxRedeemCountPerCode")]
        public int MaxRedeemCountPerCode { get; set; }
        /// <summary>Maximum times a single user can redeem the same code. -1 means unlimited.</summary>
        [JsonProperty("maxRedeemCountPerCodePerUser")]
        public int MaxRedeemCountPerCodePerUser { get; set; }
        /// <summary>Maximum total code redemptions for this campaign. -1 means unlimited.</summary>
        [JsonProperty("maxSaleCount")]
        public int MaxSaleCount { get; set; }
        /// <summary>Campaign name</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Cutoff timestamp after which users can no longer redeem codes. Format: ISO 8601.</summary>
        [JsonProperty("redeemEnd")]
        public string? RedeemEnd { get; set; }
        /// <summary>Timestamp when code redemptions become available. Format: ISO 8601.</summary>
        [JsonProperty("redeemStart")]
        public string? RedeemStart { get; set; }
        /// <summary>Type of reward the user receives when redeeming a code.</summary>
        [JsonProperty("redeemType")]
        public CampaignInfoRedeemType RedeemType { get; set; }
        /// <summary>Campaign status</summary>
        [JsonProperty("status")]
        public CampaignInfoStatus Status { get; set; }
        /// <summary>Campaign tags</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Campaign type</summary>
        [JsonProperty("type")]
        public CampaignInfoType Type { get; set; }
        /// <summary>Update at</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CampaignInfoRedeemType
    {
        [EnumMember(Value = "DISCOUNT")]
        DISCOUNT,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CampaignInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CampaignInfoType
    {
        [EnumMember(Value = "REDEMPTION")]
        REDEMPTION
    }

    /// <summary>Paginated list of campaigns.</summary>
    public class CampaignPagingSlicedResult
    {
        /// <summary>List of campaigns in this page of results.</summary>
        [JsonProperty("data")]
        public List<CampaignInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>A DTO object for updating campaign API call.</summary>
    public class CampaignUpdate
    {
        /// <summary>The description of the campaign, max length is 1024 characters</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Updated discount configuration for the campaign.</summary>
        [JsonProperty("discountConfig")]
        public DiscountConfig? DiscountConfig { get; set; }
        /// <summary>Redeemable Items</summary>
        [JsonProperty("items")]
        public List<RedeemableItem>? Items { get; set; }
        /// <summary>Updated maximum times a single user can redeem codes across this campaign. Must be -1 or greater; -1 means unlimited. Defaults to 1.</summary>
        [JsonProperty("maxRedeemCountPerCampaignPerUser")]
        public int? MaxRedeemCountPerCampaignPerUser { get; set; }
        /// <summary>Updated maximum times a user can redeem a single code. Must be -1 or greater; -1 means unlimited.</summary>
        [JsonProperty("maxRedeemCountPerCode")]
        public int? MaxRedeemCountPerCode { get; set; }
        /// <summary>Updated maximum times a single user can redeem the same code. Must be -1 or greater; -1 means unlimited.</summary>
        [JsonProperty("maxRedeemCountPerCodePerUser")]
        public int? MaxRedeemCountPerCodePerUser { get; set; }
        /// <summary>Max sale count, -1 means UNLIMITED</summary>
        [JsonProperty("maxSaleCount")]
        public int? MaxSaleCount { get; set; }
        /// <summary>The name of the campaign, it should starts and ends with alphabets uppercase/lowercase or numeric Allowed separators ',.- and white-space, max length is 48</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Redeem end time in yyyy-MM-dd'T'HH:mm:ss.SSS'Z', will delete this value if pass null or not pass this field</summary>
        [JsonProperty("redeemEnd")]
        public string? RedeemEnd { get; set; }
        /// <summary>Redeem start time in yyyy-MM-dd'T'HH:mm:ss.SSS'Z', will delete this value if pass null or not pass this field</summary>
        [JsonProperty("redeemStart")]
        public string? RedeemStart { get; set; }
        /// <summary>Redeem Type. Allowed values: ITEM</summary>
        [JsonProperty("redeemType")]
        public CampaignUpdateRedeemType? RedeemType { get; set; }
        /// <summary>The status of the campaign</summary>
        [JsonProperty("status")]
        public CampaignUpdateStatus? Status { get; set; }
        /// <summary>The tags of the campaign</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CampaignUpdateRedeemType
    {
        [EnumMember(Value = "DISCOUNT")]
        DISCOUNT,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CampaignUpdateStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Request body for cancelling an order or subscription, including an optional reason and immediate cancellation flag.</summary>
    public class CancelRequest
    {
        /// <summary>Immediate, default false</summary>
        [JsonProperty("immediate")]
        public bool? Immediate { get; set; }
        /// <summary>Cancel reason</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
    }

    /// <summary>Catalog change record tracking an item, category, or section modification pending publish.</summary>
    public class CatalogChangeInfo
    {
        /// <summary>Change action</summary>
        [JsonProperty("action")]
        public CatalogChangeInfoAction Action { get; set; }
        /// <summary>Category path of the changed item or category.</summary>
        [JsonProperty("categoryPath")]
        public string? CategoryPath { get; set; }
        /// <summary>Unique identifier for this catalog change.</summary>
        [JsonProperty("changeId")]
        public string ChangeId { get; set; }
        /// <summary>Created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>A description if this change is not directly caused by user action. eg: bundle item</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for the changed item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Type of item in this change.</summary>
        [JsonProperty("itemType")]
        public CatalogChangeInfoItemType? ItemType { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Publish time</summary>
        [JsonProperty("publishedAt")]
        public string? PublishedAt { get; set; }
        /// <summary>Section id, only exists when change type is section</summary>
        [JsonProperty("sectionId")]
        public string? SectionId { get; set; }
        /// <summary>Whether this change has been selected for partial publish.</summary>
        [JsonProperty("selected")]
        public bool Selected { get; set; }
        /// <summary>Stock-keeping unit code of the changed item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Change status</summary>
        [JsonProperty("status")]
        public CatalogChangeInfoStatus Status { get; set; }
        /// <summary>Unique identifier of the store this change belongs to.</summary>
        [JsonProperty("storeId")]
        public string StoreId { get; set; }
        /// <summary>Store title or item's name</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }
        /// <summary>Change type</summary>
        [JsonProperty("type")]
        public CatalogChangeInfoType? Type { get; set; }
        /// <summary>Updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>View id, only exists when change type is view</summary>
        [JsonProperty("viewId")]
        public string? ViewId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CatalogChangeInfoAction
    {
        [EnumMember(Value = "CREATE")]
        CREATE,
        [EnumMember(Value = "DELETE")]
        DELETE,
        [EnumMember(Value = "UPDATE")]
        UPDATE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CatalogChangeInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CatalogChangeInfoStatus
    {
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED,
        [EnumMember(Value = "UNPUBLISHED")]
        UNPUBLISHED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CatalogChangeInfoType
    {
        [EnumMember(Value = "CATEGORY")]
        CATEGORY,
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "SECTION")]
        SECTION,
        [EnumMember(Value = "STORE")]
        STORE,
        [EnumMember(Value = "VIEW")]
        VIEW
    }

    /// <summary>Paginated list of catalog changes with a total count.</summary>
    public class CatalogChangePagingResult
    {
        /// <summary>List of catalog changes in this page of results.</summary>
        [JsonProperty("data")]
        public List<CatalogChangeInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
        /// <summary>Total number of matching catalog changes.</summary>
        [JsonProperty("total")]
        public long? Total { get; set; }
    }

    /// <summary>Statistics for catalog changes, including total and selected counts.</summary>
    public class CatalogChangeStatistics
    {
        /// <summary>All change count</summary>
        [JsonProperty("count")]
        public long Count { get; set; }
        /// <summary>Selected change count</summary>
        [JsonProperty("selectedCount")]
        public long SelectedCount { get; set; }
    }

    /// <summary>Catalog configuration settings for a namespace.</summary>
    public class CatalogConfigInfo
    {
        /// <summary>Whether inventory checks run for item purchases.</summary>
        [JsonProperty("enableInventoryCheck")]
        public bool EnableInventoryCheck { get; set; }
        /// <summary>Configuration defining which checks must pass before a user can delete an item.</summary>
        [JsonProperty("itemDeletionCheckConfig")]
        public List<CatalogConfigInfoItemDeletionCheckConfig>? ItemDeletionCheckConfig { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CatalogConfigInfoItemDeletionCheckConfig
    {
        [EnumMember(Value = "CAMPAIGN")]
        CAMPAIGN,
        [EnumMember(Value = "CATALOG")]
        CATALOG,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "REWARD")]
        REWARD
    }

    /// <summary>Request body for updating catalog configuration settings.</summary>
    public class CatalogConfigUpdate
    {
        /// <summary>Whether to enable inventory checks for item purchases.</summary>
        [JsonProperty("enableInventoryCheck")]
        public bool EnableInventoryCheck { get; set; }
        /// <summary>Updated configuration for checks required before item deletion.</summary>
        [JsonProperty("itemDeletionCheckConfig")]
        public List<CatalogConfigUpdateItemDeletionCheckConfig>? ItemDeletionCheckConfig { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CatalogConfigUpdateItemDeletionCheckConfig
    {
        [EnumMember(Value = "CAMPAIGN")]
        CAMPAIGN,
        [EnumMember(Value = "CATALOG")]
        CATALOG,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "REWARD")]
        REWARD
    }

    /// <summary>Definition metadata for a custom catalog field, including type and requirement settings.</summary>
    public class CatalogDefinitionInfo
    {
        /// <summary>Actual field name</summary>
        [JsonProperty("field")]
        public string Field { get; set; }
        /// <summary>Item type, not empty if requesting item and the field is for a specified item type only</summary>
        [JsonProperty("itemType")]
        public CatalogDefinitionInfoItemType? ItemType { get; set; }
        /// <summary>Name of the custom catalog field.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Whether this is a mandatory field</summary>
        [JsonProperty("required")]
        public bool Required { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CatalogDefinitionInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    /// <summary>A DTO object for creating category API call.</summary>
    public class CategoryCreate
    {
        /// <summary>Category Path, A path separated by "/", start with "/" and end with combination of case of letters, numbers and hyphens, max length is 255, min length is 2</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Display name, key is language, value is display name, value max length is 255</summary>
        [JsonProperty("localizationDisplayNames")]
        public Dictionary<string, string> LocalizationDisplayNames { get; set; }
    }

    /// <summary>Category information including path, display name, timestamps, and namespace.</summary>
    public class CategoryInfo
    {
        /// <summary>Hierarchical path identifying this category.</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Category created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Category display name</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Category namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Hierarchical path of the parent category.</summary>
        [JsonProperty("parentCategoryPath")]
        public string ParentCategoryPath { get; set; }
        /// <summary>Whether this is a root category with no parent. Defaults to false.</summary>
        [JsonProperty("root")]
        public bool? Root { get; set; }
        /// <summary>Category updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>A DTO object for updating category API call.</summary>
    public class CategoryUpdate
    {
        /// <summary>Display name, key is language, value is display name, value max length is 255</summary>
        [JsonProperty("localizationDisplayNames")]
        public Dictionary<string, string> LocalizationDisplayNames { get; set; }
    }

    /// <summary>Request body for changing an item's publication status, with optional feature gate checks.</summary>
    public class ChangeStatusItemRequest
    {
        /// <summary>Feature reference to check</summary>
        [JsonProperty("featuresToCheck")]
        public List<ChangeStatusItemRequestFeaturesToCheck>? FeaturesToCheck { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ChangeStatusItemRequestFeaturesToCheck
    {
        [EnumMember(Value = "CAMPAIGN")]
        CAMPAIGN,
        [EnumMember(Value = "CATALOG")]
        CATALOG,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "REWARD")]
        REWARD
    }

    public class CheckBalanceResponse
    {
        [JsonProperty("enoughBalance")]
        public bool? EnoughBalance { get; set; }
    }

    /// <summary>A DTO object for updating checkout.com config.</summary>
    public class CheckoutConfig
    {
        /// <summary>Public key, max length is 4096</summary>
        [JsonProperty("publicKey")]
        public string? PublicKey { get; set; }
        /// <summary>Secret key, max length is 4096</summary>
        [JsonProperty("secretKey")]
        public string? SecretKey { get; set; }
    }

    /// <summary>IAP clawback event record from a third-party platform, including feedback and processing status.</summary>
    public class ClawbackInfo
    {
        /// <summary>Created at time</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Whether this is a dry-run test event that does not trigger actual processing.</summary>
        [JsonProperty("dryRun")]
        public bool? DryRun { get; set; }
        /// <summary>Source event content</summary>
        [JsonProperty("eventContent")]
        public Dictionary<string, object>? EventContent { get; set; }
        /// <summary>Third-party Event id / notification id</summary>
        [JsonProperty("eventId")]
        public string? EventId { get; set; }
        /// <summary>Type of clawback event from the third-party payment platform.</summary>
        [JsonProperty("eventType")]
        public string? EventType { get; set; }
        /// <summary>Third-party order id</summary>
        [JsonProperty("externalOrderId")]
        public string? ExternalOrderId { get; set; }
        /// <summary>Feedback Content to third-party platform</summary>
        [JsonProperty("feedbackContent")]
        public Dictionary<string, object>? FeedbackContent { get; set; }
        /// <summary>Status of the feedback sent to the third-party platform. Valid values: FAIL, INIT, SUCCESS.</summary>
        [JsonProperty("feedbackStatus")]
        public ClawbackInfoFeedbackStatus? FeedbackStatus { get; set; }
        /// <summary>Reason for the feedback status returned to the third-party platform.</summary>
        [JsonProperty("feedbackStatusReason")]
        public string? FeedbackStatusReason { get; set; }
        /// <summary>Unique identifier for this clawback record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Third party platform name, currently only support PLAYSTATION</summary>
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        /// <summary>ProcessId is fulfillment history id if event type is CHARGEBACK REVERSAL, and processId is revocation history id if event type is CHARGEBACK/REFUND</summary>
        [JsonProperty("processId")]
        public string? ProcessId { get; set; }
        /// <summary>Process status</summary>
        [JsonProperty("status")]
        public ClawbackInfoStatus? Status { get; set; }
        /// <summary>Process status reason</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Updated at time</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>AGS user id</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ClawbackInfoFeedbackStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ClawbackInfoStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "IGNORED")]
        IGNORED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Client-side request parameters for an item purchase, including currency, language, and price.</summary>
    public class ClientRequestParameter
    {
        /// <summary>ISO 4217 currency code for the transaction.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Language code for this request.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Item price in the smallest currency unit.</summary>
        [JsonProperty("price")]
        public double? Price { get; set; }
        /// <summary>Region for price and availability selection.</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
    }

    /// <summary>Record of a client-side transaction, tracking the consumed amount and transaction identifier.</summary>
    public class ClientTransaction
    {
        /// <summary>Amount of currency consumed in this transaction, in the smallest currency unit.</summary>
        [JsonProperty("amountConsumed")]
        public int? AmountConsumed { get; set; }
        /// <summary>Unique identifier for this client-side transaction.</summary>
        [JsonProperty("clientTransactionId")]
        public string? ClientTransactionId { get; set; }
    }

    /// <summary>A DTO object for creating codes API call.</summary>
    public class CodeCreate
    {
        /// <summary>Batch name, can contain special character, should not start or end with whitespaces, min. 3, max. 60 characters</summary>
        [JsonProperty("batchName")]
        public string? BatchName { get; set; }
        /// <summary>Custom code value, allowed characters alpha numeric with length range from 6 to 20, only generate one custom code value if this codeValue is not null</summary>
        [JsonProperty("codeValue")]
        public string? CodeValue { get; set; }
        /// <summary>The quantity of codes to generate when not set custom code value.</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
    }

    /// <summary>Result of a batch code generation operation, reporting the number of codes created.</summary>
    public class CodeCreateResult
    {
        /// <summary>Number of redemption codes created in this batch.</summary>
        [JsonProperty("numCreated")]
        public int NumCreated { get; set; }
    }

    /// <summary>Redemption code details including campaign association, usage limits, and redemption history.</summary>
    public class CodeInfo
    {
        /// <summary>Order No. that grant this code</summary>
        [JsonProperty("acquireOrderNo")]
        public string? AcquireOrderNo { get; set; }
        /// <summary>User Id who get this code</summary>
        [JsonProperty("acquireUserId")]
        public string? AcquireUserId { get; set; }
        /// <summary>Name of the code batch this code belongs to.</summary>
        [JsonProperty("batchName")]
        public string? BatchName { get; set; }
        /// <summary>Sequential number of the batch that generated this code.</summary>
        [JsonProperty("batchNo")]
        public int BatchNo { get; set; }
        /// <summary>Summary information for the campaign this code belongs to.</summary>
        [JsonProperty("campaign")]
        public CampaignIfc? Campaign { get; set; }
        /// <summary>Unique identifier of the campaign this code belongs to.</summary>
        [JsonProperty("campaignId")]
        public string CampaignId { get; set; }
        /// <summary>Timestamp when this code was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Discount configuration applied when a user redeems this code.</summary>
        [JsonProperty("discountConfig")]
        public DiscountConfig? DiscountConfig { get; set; }
        /// <summary>Code id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Redeem items</summary>
        [JsonProperty("items")]
        public List<RedeemableItem>? Items { get; set; }
        /// <summary>Maximum times a single user can redeem codes across the campaign. -1 means unlimited.</summary>
        [JsonProperty("maxRedeemCountPerCampaignPerUser")]
        public int MaxRedeemCountPerCampaignPerUser { get; set; }
        /// <summary>Maximum times a user can redeem this code. -1 means unlimited.</summary>
        [JsonProperty("maxRedeemCountPerCode")]
        public int MaxRedeemCountPerCode { get; set; }
        /// <summary>Maximum times a single user can redeem this code. -1 means unlimited.</summary>
        [JsonProperty("maxRedeemCountPerCodePerUser")]
        public int MaxRedeemCountPerCodePerUser { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Cutoff timestamp after which users can no longer redeem this code. Format: ISO 8601.</summary>
        [JsonProperty("redeemEnd")]
        public string? RedeemEnd { get; set; }
        /// <summary>Timestamp when this code becomes available for redemption. Format: ISO 8601.</summary>
        [JsonProperty("redeemStart")]
        public string? RedeemStart { get; set; }
        /// <summary>Type of reward the user receives when redeeming this code.</summary>
        [JsonProperty("redeemType")]
        public CodeInfoRedeemType RedeemType { get; set; }
        /// <summary>Total number of times users have redeemed this code.</summary>
        [JsonProperty("redeemedCount")]
        public int RedeemedCount { get; set; }
        /// <summary>Number of remaining redemptions available for this code. -1 means unlimited.</summary>
        [JsonProperty("remainder")]
        public int Remainder { get; set; }
        /// <summary>Code status</summary>
        [JsonProperty("status")]
        public CodeInfoStatus Status { get; set; }
        /// <summary>Campaign type</summary>
        [JsonProperty("type")]
        public CodeInfoType Type { get; set; }
        /// <summary>Timestamp when this code record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Code value</summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CodeInfoRedeemType
    {
        [EnumMember(Value = "DISCOUNT")]
        DISCOUNT,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CodeInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CodeInfoType
    {
        [EnumMember(Value = "REDEMPTION")]
        REDEMPTION
    }

    /// <summary>Paginated list of redemption codes.</summary>
    public class CodeInfoPagingSlicedResult
    {
        /// <summary>List of redemption codes in this page of results.</summary>
        [JsonProperty("data")]
        public List<CodeInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Group of predicates that combine with a logical operator to form a purchase condition.</summary>
    public class ConditionGroup
    {
        /// <summary>Predicate operator, default is and</summary>
        [JsonProperty("operator")]
        public ConditionGroupOperator? Operator { get; set; }
        /// <summary>Predicate list</summary>
        [JsonProperty("predicates")]
        public List<Predicate>? Predicates { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ConditionGroupOperator
    {
        [EnumMember(Value = "and")]
        And,
        [EnumMember(Value = "or")]
        Or
    }

    /// <summary>Validation result for a condition group, including per-predicate pass/fail details.</summary>
    public class ConditionGroupValidateResult
    {
        /// <summary>Per-predicate validation results for each predicate in the group.</summary>
        [JsonProperty("predicateValidateResults")]
        public List<PredicateValidateResult>? PredicateValidateResults { get; set; }
    }

    /// <summary>Result of evaluating purchase conditions, indicating whether conditions matched and why.</summary>
    public class ConditionMatchResult
    {
        /// <summary>Whether all conditions in the group matched.</summary>
        [JsonProperty("matched")]
        public bool? Matched { get; set; }
        /// <summary>Conditions the user satisfied.</summary>
        [JsonProperty("matchedConditions")]
        public List<object>? MatchedConditions { get; set; }
        /// <summary>Reason why one or more conditions were not met.</summary>
        [JsonProperty("notMatchReason")]
        public string? NotMatchReason { get; set; }
    }

    /// <summary>Configuration controlling how the system handles consumable entitlements during revocation.</summary>
    public class ConsumableEntitlementRevocationConfig
    {
        /// <summary>Will do revocation if enabled, otherwise will skip do revocation.</summary>
        [JsonProperty("enabled")]
        public bool? Enabled { get; set; }
        /// <summary>Consumable entitlement revocation strategy</summary>
        [JsonProperty("strategy")]
        public ConsumableEntitlementRevocationConfigStrategy? Strategy { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ConsumableEntitlementRevocationConfigStrategy
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "REVOKE_OR_REPORT")]
        REVOKEORREPORT
    }

    /// <summary>Item identifier for consuming an inventory item using a third-party ID or AccelByte item identity.</summary>
    public class ConsumeItem
    {
        /// <summary>Third party item sku or def</summary>
        [JsonProperty("extItemDefId")]
        public string? ExtItemDefId { get; set; }
        /// <summary>Third party item/entitlement id</summary>
        [JsonProperty("extItemId")]
        public string? ExtItemId { get; set; }
        /// <summary>AB item identity</summary>
        [JsonProperty("itemIdentity")]
        public string? ItemIdentity { get; set; }
        /// <summary>AB item identity type</summary>
        [JsonProperty("itemIdentityType")]
        public ConsumeItemItemIdentityType? ItemIdentityType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ConsumeItemItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    /// <summary>Payload for a virtual currency credit operation.</summary>
    public class CreditPayload
    {
        /// <summary>Origin of the balance to credit.</summary>
        [JsonProperty("balanceOrigin")]
        public CreditPayloadBalanceOrigin? BalanceOrigin { get; set; }
        /// <summary>Number of currency units to credit.</summary>
        [JsonProperty("count")]
        public long Count { get; set; }
        /// <summary>ISO 4217 currency code of the virtual currency.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Expiry timestamp for the credited balance. Format: ISO 8601.</summary>
        [JsonProperty("expireAt")]
        public string? ExpireAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CreditPayloadBalanceOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>A DTO for wallet's credit</summary>
    public class CreditRequest
    {
        /// <summary>Amount of currency to credit, in the smallest currency unit.</summary>
        [JsonProperty("amount")]
        public long Amount { get; set; }
        /// <summary>This amount expire time, using ISO 8601 format e.g. yyyy-MM-dd'T'HH:mm:ss.SSS'Z'</summary>
        [JsonProperty("expireAt")]
        public string? ExpireAt { get; set; }
        /// <summary>Additional metadata to associate with the credit transaction.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Balance origin, which determines the wallet type. Defaults to System.</summary>
        [JsonProperty("origin")]
        public CreditRequestOrigin? Origin { get; set; }
        /// <summary>Reason, max length is 127</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Source, default is OTHER</summary>
        [JsonProperty("source")]
        public CreditRequestSource? Source { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CreditRequestOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CreditRequestSource
    {
        [EnumMember(Value = "ACHIEVEMENT")]
        ACHIEVEMENT,
        [EnumMember(Value = "CONSUME_ENTITLEMENT")]
        CONSUMEENTITLEMENT,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GIFT")]
        GIFT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "IAP_CHARGEBACK_REVERSED")]
        IAPCHARGEBACKREVERSED,
        [EnumMember(Value = "OTHER")]
        OTHER,
        [EnumMember(Value = "PROMOTION")]
        PROMOTION,
        [EnumMember(Value = "PURCHASE")]
        PURCHASE,
        [EnumMember(Value = "REDEEM_CODE")]
        REDEEMCODE,
        [EnumMember(Value = "REFERRAL_BONUS")]
        REFERRALBONUS,
        [EnumMember(Value = "REFUND")]
        REFUND,
        [EnumMember(Value = "REWARD")]
        REWARD,
        [EnumMember(Value = "SELL_BACK")]
        SELLBACK,
        [EnumMember(Value = "TRADE")]
        TRADE
    }

    /// <summary>Result of a currency credit operation for a single user.</summary>
    public class CreditResult
    {
        [JsonProperty("creditRequest")]
        public CreditRequest? CreditRequest { get; set; }
        /// <summary>ISO 4217 currency code of the credited virtual currency.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Reason for the credit operation.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>Record of a virtual currency credit revocation, tracking the amount, strategy, and outcome.</summary>
    public class CreditRevocation
    {
        /// <summary>Amount revoked, in the smallest currency unit.</summary>
        [JsonProperty("amount")]
        public long? Amount { get; set; }
        /// <summary>Origin of the balance to revoke.</summary>
        [JsonProperty("balanceOrigin")]
        public string? BalanceOrigin { get; set; }
        /// <summary>ISO 4217 currency code of the virtual currency to revoke.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Custom revocation configuration when strategy is CUSTOM.</summary>
        [JsonProperty("customRevocation")]
        public Dictionary<string, object>? CustomRevocation { get; set; }
        /// <summary>Reason for this revocation.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Strategy used to handle the revocation.</summary>
        [JsonProperty("revocationStrategy")]
        public string? RevocationStrategy { get; set; }
        /// <summary>Whether the system skipped this revocation.</summary>
        [JsonProperty("skipped")]
        public bool? Skipped { get; set; }
        /// <summary>Status of the revocation operation.</summary>
        [JsonProperty("status")]
        public CreditRevocationStatus? Status { get; set; }
        /// <summary>Unique identifier of the wallet from which the system revokes currency.</summary>
        [JsonProperty("walletId")]
        public string? WalletId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CreditRevocationStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Summary of a currency credit applied to a user's wallet.</summary>
    public class CreditSummary
    {
        /// <summary>Amount credited, in the smallest currency unit.</summary>
        [JsonProperty("amount")]
        public long Amount { get; set; }
        /// <summary>ISO 4217 currency code of the credited currency.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Unique identifier of the wallet that received the credit.</summary>
        [JsonProperty("walletId")]
        public string WalletId { get; set; }
    }

    /// <summary>Currency configuration for a namespace, including the display symbol.</summary>
    public class CurrencyConfig
    {
        /// <summary>Display symbol for the currency (e.g., $, €).</summary>
        [JsonProperty("currencySymbol")]
        public string CurrencySymbol { get; set; }
    }

    /// <summary>A DTO for creating currency</summary>
    public class CurrencyCreate
    {
        /// <summary>Currency code, accept alphabet uppercase, number, underscore and dash, must starts with alphabet uppercase and end with alphabet uppercase or numeric</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Currency symbol, max length is 8</summary>
        [JsonProperty("currencySymbol")]
        public string? CurrencySymbol { get; set; }
        /// <summary>Type of currency. Valid values: REAL, VIRTUAL.</summary>
        [JsonProperty("currencyType")]
        public CurrencyCreateCurrencyType? CurrencyType { get; set; }
        /// <summary>Decimals, commonly set 2 if real currency or 0 if virtual currency</summary>
        [JsonProperty("decimals")]
        public int? Decimals { get; set; }
        /// <summary>Description, key is language, value is description max length is 255</summary>
        [JsonProperty("localizationDescriptions")]
        public Dictionary<string, string>? LocalizationDescriptions { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CurrencyCreateCurrencyType
    {
        [EnumMember(Value = "REAL")]
        REAL,
        [EnumMember(Value = "VIRTUAL")]
        VIRTUAL
    }

    /// <summary>Full details of a currency defined in the namespace, including type, decimals, and timestamps.</summary>
    public class CurrencyInfo
    {
        /// <summary>Timestamp when this currency was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Currency code, accept alphabet uppercase and number, must start with alphabet uppercase</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Currency symbol, max length is 8</summary>
        [JsonProperty("currencySymbol")]
        public string CurrencySymbol { get; set; }
        /// <summary>Type of currency. Valid values: REAL, VIRTUAL.</summary>
        [JsonProperty("currencyType")]
        public CurrencyInfoCurrencyType CurrencyType { get; set; }
        /// <summary>Number of decimal places. Typically 2 for real currency and 0 for virtual.</summary>
        [JsonProperty("decimals")]
        public int Decimals { get; set; }
        /// <summary>Description, key is language, value is description max length is 255</summary>
        [JsonProperty("localizationDescriptions")]
        public Dictionary<string, string>? LocalizationDescriptions { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Timestamp when this currency was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CurrencyInfoCurrencyType
    {
        [EnumMember(Value = "REAL")]
        REAL,
        [EnumMember(Value = "VIRTUAL")]
        VIRTUAL
    }

    /// <summary>Summary of a currency, including code, symbol, type, decimals, and namespace.</summary>
    public class CurrencySummary
    {
        /// <summary>Currency code, accept alphabet uppercase and number, must start with alphabet uppercase</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Currency symbol, max length is 8</summary>
        [JsonProperty("currencySymbol")]
        public string CurrencySymbol { get; set; }
        /// <summary>Type of currency. Valid values: REAL, VIRTUAL.</summary>
        [JsonProperty("currencyType")]
        public CurrencySummaryCurrencyType CurrencyType { get; set; }
        /// <summary>Number of decimal places for this currency.</summary>
        [JsonProperty("decimals")]
        public int Decimals { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum CurrencySummaryCurrencyType
    {
        [EnumMember(Value = "REAL")]
        REAL,
        [EnumMember(Value = "VIRTUAL")]
        VIRTUAL
    }

    /// <summary>A DTO for update currency</summary>
    public class CurrencyUpdate
    {
        /// <summary>Description, key is language, value is description max length is 255</summary>
        [JsonProperty("localizationDescriptions")]
        public Dictionary<string, string>? LocalizationDescriptions { get; set; }
    }

    /// <summary>User's wallet for a specific virtual currency, including balance and wallet entries.</summary>
    public class CurrencyWallet
    {
        /// <summary>Total balance, include time-limited balance</summary>
        [JsonProperty("balance")]
        public long Balance { get; set; }
        /// <summary>ISO 4217 currency code for this wallet.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Display symbol for the currency.</summary>
        [JsonProperty("currencySymbol")]
        public string CurrencySymbol { get; set; }
        /// <summary>Wallet namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Total non-expiring balance in this wallet, in the smallest currency unit.</summary>
        [JsonProperty("totalPermanentBalance")]
        public long? TotalPermanentBalance { get; set; }
        /// <summary>Total time-limited balance in this wallet, in the smallest currency unit.</summary>
        [JsonProperty("totalTimeLimitedBalance")]
        public long? TotalTimeLimitedBalance { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Wallets balances info</summary>
        [JsonProperty("walletInfos")]
        public List<WalletInfo>? WalletInfos { get; set; }
    }

    /// <summary>A DTO for wallet's debit</summary>
    public class DebitByCurrencyCodeRequest
    {
        /// <summary>Allow to debit wallet balance to negative value</summary>
        [JsonProperty("allowOverdraft")]
        public bool? AllowOverdraft { get; set; }
        /// <summary>Debit amount in the wallet's currency units.</summary>
        [JsonProperty("amount")]
        public long Amount { get; set; }
        /// <summary>Origin of the balance to debit. Determines which balance type the operation affects.</summary>
        [JsonProperty("balanceOrigin")]
        public DebitByCurrencyCodeRequestBalanceOrigin? BalanceOrigin { get; set; }
        /// <summary>Balance source, default is OTHER</summary>
        [JsonProperty("balanceSource")]
        public DebitByCurrencyCodeRequestBalanceSource? BalanceSource { get; set; }
        /// <summary>Additional key-value data for the wallet transaction.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Reason for the debit transaction.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DebitByCurrencyCodeRequestBalanceOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DebitByCurrencyCodeRequestBalanceSource
    {
        [EnumMember(Value = "DLC_REVOCATION")]
        DLCREVOCATION,
        [EnumMember(Value = "EXPIRATION")]
        EXPIRATION,
        [EnumMember(Value = "IAP_REVOCATION")]
        IAPREVOCATION,
        [EnumMember(Value = "ORDER_REVOCATION")]
        ORDERREVOCATION,
        [EnumMember(Value = "OTHER")]
        OTHER,
        [EnumMember(Value = "PAYMENT")]
        PAYMENT,
        [EnumMember(Value = "TRADE")]
        TRADE
    }

    /// <summary>Request to debit a wallet balance associated with a specific gaming platform.</summary>
    public class DebitByWalletPlatformRequest
    {
        /// <summary>Debit amount in the wallet's currency units.</summary>
        [JsonProperty("amount")]
        public long Amount { get; set; }
        /// <summary>Source of the balance to debit. Defaults to OTHER.</summary>
        [JsonProperty("debitBalanceSource")]
        public DebitByWalletPlatformRequestDebitBalanceSource? DebitBalanceSource { get; set; }
        /// <summary>Additional key-value data for the wallet transaction.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Reason for the debit transaction.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>WalletPlatform source, default is OTHER</summary>
        [JsonProperty("walletPlatform")]
        public DebitByWalletPlatformRequestWalletPlatform? WalletPlatform { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DebitByWalletPlatformRequestDebitBalanceSource
    {
        [EnumMember(Value = "DLC_REVOCATION")]
        DLCREVOCATION,
        [EnumMember(Value = "EXPIRATION")]
        EXPIRATION,
        [EnumMember(Value = "IAP_REVOCATION")]
        IAPREVOCATION,
        [EnumMember(Value = "ORDER_REVOCATION")]
        ORDERREVOCATION,
        [EnumMember(Value = "OTHER")]
        OTHER,
        [EnumMember(Value = "PAYMENT")]
        PAYMENT,
        [EnumMember(Value = "TRADE")]
        TRADE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DebitByWalletPlatformRequestWalletPlatform
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>Payload specifying the amount and currency to debit from a platform wallet.</summary>
    public class DebitPayload
    {
        /// <summary>Number of currency units to debit.</summary>
        [JsonProperty("count")]
        public long Count { get; set; }
        /// <summary>Currency code of the amount to debit.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Platform wallet to debit. Valid values: Epic, GooglePlay, IOS, Nintendo, Oculus, Other, Playstation, Steam, Xbox.</summary>
        [JsonProperty("walletPlatform")]
        public DebitPayloadWalletPlatform WalletPlatform { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DebitPayloadWalletPlatform
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>Result of a wallet debit operation, including the applied request details.</summary>
    public class DebitResult
    {
        /// <summary>Currency code of the debited amount.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Reason provided for the debit operation.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        [JsonProperty("request")]
        public DebitByCurrencyCodeRequest? Request { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>Details of a deduction applied to an order, including the type and discount information.</summary>
    public class DeductionDetail
    {
        /// <summary>Deduction type, currently only support discount code</summary>
        [JsonProperty("deductionType")]
        public DeductionDetailDeductionType? DeductionType { get; set; }
        /// <summary>Deduction details specific to the applied discount code.</summary>
        [JsonProperty("discountCodeDeductionDetail")]
        public DiscountCodeDeductionDetail? DiscountCodeDeductionDetail { get; set; }
        /// <summary>Name of the discount provider that issued the code.</summary>
        [JsonProperty("discountProviderName")]
        public string? DiscountProviderName { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DeductionDetailDeductionType
    {
        [EnumMember(Value = "DISCOUNT_CODE")]
        DISCOUNTCODE,
        [EnumMember(Value = "PAYMENT_DISCOUNT_CODE")]
        PAYMENTDISCOUNTCODE
    }

    /// <summary>Request to delete a specific reward condition by name and user.</summary>
    public class DeleteRewardConditionRequest
    {
        /// <summary>Name of the reward condition to delete.</summary>
        [JsonProperty("conditionName")]
        public string? ConditionName { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>Category path and subcategory inclusion settings for a discount restriction.</summary>
    public class DiscountCategory
    {
        /// <summary>The discount category path</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Whether include sub categories, default is false</summary>
        [JsonProperty("includeSubCategories")]
        public bool? IncludeSubCategories { get; set; }
    }

    /// <summary>Breakdown of deductions applied through discount codes, including amount and percentage splits.</summary>
    public class DiscountCodeDeductionDetail
    {
        /// <summary>Used discount amount codes</summary>
        [JsonProperty("discountAmountCodes")]
        public List<DiscountCodeInfo>? DiscountAmountCodes { get; set; }
        /// <summary>Used discount percentage codes</summary>
        [JsonProperty("discountPercentageCodes")]
        public List<DiscountCodeInfo>? DiscountPercentageCodes { get; set; }
        /// <summary>Total deduction by amount</summary>
        [JsonProperty("totalAmountDeduction")]
        public int? TotalAmountDeduction { get; set; }
        /// <summary>Total monetary deduction applied from all discount codes.</summary>
        [JsonProperty("totalDeduction")]
        public int? TotalDeduction { get; set; }
        /// <summary>Total deduction by percentage</summary>
        [JsonProperty("totalPercentageDeduction")]
        public int? TotalPercentageDeduction { get; set; }
    }

    /// <summary>Information about a discount code, including its campaign and configured discount.</summary>
    public class DiscountCodeInfo
    {
        /// <summary>Unique identifier for the campaign this discount code belongs to.</summary>
        [JsonProperty("campaignId")]
        public string? CampaignId { get; set; }
        /// <summary>Name of the campaign this discount code belongs to.</summary>
        [JsonProperty("campaignName")]
        public string? CampaignName { get; set; }
        /// <summary>Discount code string value.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
        /// <summary>Actual deduction</summary>
        [JsonProperty("deduction")]
        public int? Deduction { get; set; }
        /// <summary>Discount configuration applied when a user redeems this code.</summary>
        [JsonProperty("discountConfig")]
        public DiscountConfig? DiscountConfig { get; set; }
    }

    /// <summary>Configuration for a discount, including type, amount, applicable items, and stackability.</summary>
    public class DiscountConfig
    {
        /// <summary>Applicable category paths. The service ignores this when restrictType is NONE.</summary>
        [JsonProperty("categories")]
        public List<DiscountCategory>? Categories { get; set; }
        /// <summary>Currency code for the discount amount.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Namespace of the currency used for the discount amount.</summary>
        [JsonProperty("currencyNamespace")]
        public string? CurrencyNamespace { get; set; }
        /// <summary>Discount percentage</summary>
        [JsonProperty("discountAmount")]
        public int? DiscountAmount { get; set; }
        /// <summary>Discount percentage to apply, as a whole number.</summary>
        [JsonProperty("discountPercentage")]
        public int? DiscountPercentage { get; set; }
        /// <summary>Type of discount to apply. Valid values: AMOUNT, PERCENTAGE.</summary>
        [JsonProperty("discountType")]
        public DiscountConfigDiscountType? DiscountType { get; set; }
        /// <summary>Applicable items. The service ignores this when restrictType is NONE.</summary>
        [JsonProperty("items")]
        public List<DiscountItem>? Items { get; set; }
        /// <summary>Restrict type, default is no restrict</summary>
        [JsonProperty("restrictType")]
        public DiscountConfigRestrictType? RestrictType { get; set; }
        /// <summary>Whether users can combine this discount with other discount codes. Defaults to false.</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DiscountConfigDiscountType
    {
        [EnumMember(Value = "AMOUNT")]
        AMOUNT,
        [EnumMember(Value = "PERCENTAGE")]
        PERCENTAGE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DiscountConfigRestrictType
    {
        [EnumMember(Value = "ITEMS_AND_CATEGORIES")]
        ITEMSANDCATEGORIES,
        [EnumMember(Value = "NONE")]
        NONE
    }

    /// <summary>Item identifier and name for a discount-restricted item.</summary>
    public class DiscountItem
    {
        /// <summary>The discount item id</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>The discount item name</summary>
        [JsonProperty("itemName")]
        public string ItemName { get; set; }
    }

    /// <summary>Short summary of a DLC platform's reward mapping configuration.</summary>
    public class DLCConfigRewardShortInfo
    {
        /// <summary>Reward map, key is third-party platform DLC id, value is specific item sets</summary>
        [JsonProperty("data")]
        public Dictionary<string, object>? Data { get; set; }
        /// <summary>DLC platform type. Valid values: EPICGAMES, OCULUS, PSN, STEAM, XBOX.</summary>
        [JsonProperty("dlcType")]
        public DLCConfigRewardShortInfoDlcType? DlcType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DLCConfigRewardShortInfoDlcType
    {
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PSN")]
        PSN,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    /// <summary>DLC item configuration defining reward mappings and update behavior for a single DLC entry.</summary>
    public class DLCItem
    {
        /// <summary>Whether entitlements automatically update when the DLC updates. Defaults to false when omitted.</summary>
        [JsonProperty("autoUpdate")]
        public bool? AutoUpdate { get; set; }
        /// <summary>Whether to revoke entitlements when autoUpdate activates. Defaults to false when omitted.</summary>
        [JsonProperty("enableRevocation")]
        public bool? EnableRevocation { get; set; }
        /// <summary>Dlc id</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Reward list</summary>
        [JsonProperty("rewards")]
        public List<PlatformReward>? Rewards { get; set; }
        /// <summary>Revision number for optimistic concurrency control.</summary>
        [JsonProperty("rvn")]
        public int? Rvn { get; set; }
    }

    /// <summary>Historical snapshot of a DLC item configuration at a specific point in time.</summary>
    public class DLCItemConfigHistoryInfo
    {
        /// <summary>Whether entitlements automatically updated when the DLC changed in this revision.</summary>
        [JsonProperty("autoUpdate")]
        public bool? AutoUpdate { get; set; }
        /// <summary>Timestamp when this history record was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Unique identifier of the DLC item this history record belongs to.</summary>
        [JsonProperty("dlcId")]
        public string? DlcId { get; set; }
        /// <summary>Whether entitlement revocation applied in this configuration revision.</summary>
        [JsonProperty("enableRevocation")]
        public bool? EnableRevocation { get; set; }
        /// <summary>Unique identifier for this history record.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Reward mapping snapshot for this configuration revision.</summary>
        [JsonProperty("rewards")]
        public List<PlatformReward>? Rewards { get; set; }
        /// <summary>Revision number of the configuration at the time of this snapshot.</summary>
        [JsonProperty("rvn")]
        public int? Rvn { get; set; }
        /// <summary>Timestamp when this history record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>Result containing a list of DLC item configuration history records.</summary>
    public class DLCItemConfigHistoryResult
    {
        /// <summary>List of DLC item configuration history entries.</summary>
        [JsonProperty("data")]
        public List<DLCItemConfigHistoryInfo>? Data { get; set; }
    }

    /// <summary>Current DLC item configuration, including all configured DLC entries.</summary>
    public class DLCItemConfigInfo
    {
        /// <summary>List of DLC item configurations.</summary>
        [JsonProperty("data")]
        public List<DLCItem>? Data { get; set; }
    }

    /// <summary>Request body for updating the DLC item configuration.</summary>
    public class DLCItemConfigUpdate
    {
        /// <summary>Updated list of DLC item configurations.</summary>
        [JsonProperty("data")]
        public List<DLCItem>? Data { get; set; }
    }

    /// <summary>Record of DLC entitlement sync and reward fulfillment status for a user.</summary>
    public class DLCRecord
    {
        /// <summary>Version number of the DLC reward configuration applied.</summary>
        [JsonProperty("dlcRewardVersion")]
        public int? DlcRewardVersion { get; set; }
        /// <summary>Per-platform entitlement origin sync results.</summary>
        [JsonProperty("entitlementOriginSyncResult")]
        public List<EntitlementOriginSyncResult>? EntitlementOriginSyncResult { get; set; }
        /// <summary>Overall sync status of DLC entitlement origins. Valid values: NOT_SYNCED, SYNCED, SYNCED_FAILED.</summary>
        [JsonProperty("entitlementOriginSyncStatus")]
        public DLCRecordEntitlementOriginSyncStatus? EntitlementOriginSyncStatus { get; set; }
        /// <summary>Summaries of entitlements granted from the DLC.</summary>
        [JsonProperty("entitlementSummaries")]
        public List<EntitlementSummary>? EntitlementSummaries { get; set; }
        /// <summary>Unique identifier for the DLC record.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Additional metadata associated with the DLC record.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Timestamp when the user obtained the DLC. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("obtainedAt")]
        public string? ObtainedAt { get; set; }
        [JsonProperty("revocationResult")]
        public RevocationResult? RevocationResult { get; set; }
        /// <summary>Results of individual entitlement revocation attempts.</summary>
        [JsonProperty("revokeResults")]
        public List<RevokeResult>? RevokeResults { get; set; }
        /// <summary>Timestamp when the system revoked the DLC. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("revokedAt")]
        public string? RevokedAt { get; set; }
        /// <summary>Platform rewards granted by the DLC.</summary>
        [JsonProperty("rewards")]
        public List<PlatformReward>? Rewards { get; set; }
        /// <summary>DLC source identifiers associated with this record.</summary>
        [JsonProperty("sources")]
        public List<string>? Sources { get; set; }
        /// <summary>Fulfillment status of the DLC record. Valid values: FULFILLED, REVOKED, REVOKE_FAILED.</summary>
        [JsonProperty("status")]
        public DLCRecordStatus? Status { get; set; }
        /// <summary>Unique identifier for the transaction associated with this DLC record.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>Version number of the DLC record.</summary>
        [JsonProperty("version")]
        public int? Version { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DLCRecordEntitlementOriginSyncStatus
    {
        [EnumMember(Value = "NOT_SYNCED")]
        NOTSYNCED,
        [EnumMember(Value = "SYNCED")]
        SYNCED,
        [EnumMember(Value = "SYNCED_FAILED")]
        SYNCEDFAILED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DLCRecordStatus
    {
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED
    }

    /// <summary>Configuration for revoking durable entitlements, including the revocation strategy and whether revocation applies.</summary>
    public class DurableEntitlementRevocationConfig
    {
        /// <summary>Will do revocation if enabled, otherwise will skip do revocation.</summary>
        [JsonProperty("enabled")]
        public bool? Enabled { get; set; }
        /// <summary>Durable entitlement revocation strategy</summary>
        [JsonProperty("strategy")]
        public DurableEntitlementRevocationConfigStrategy? Strategy { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum DurableEntitlementRevocationConfigStrategy
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "REVOKE_OR_REPORT")]
        REVOKEORREPORT
    }

    /// <summary>Entitlement configuration settings for a namespace.</summary>
    public class EntitlementConfigInfo
    {
        /// <summary>Whether entitlement origin tracking is active for this namespace. Defaults to false when not specified.</summary>
        [JsonProperty("enableEntitlementOriginFeature")]
        public bool? EnableEntitlementOriginFeature { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
    }

    /// <summary>Result of a consumable entitlement decrement operation, including updated entitlement state.</summary>
    public class EntitlementDecrementResult
    {
        /// <summary>AppId if entitlement is an app</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>AppType if entitlement is an app</summary>
        [JsonProperty("appType")]
        public EntitlementDecrementResultAppType? AppType { get; set; }
        /// <summary>Entitlement class</summary>
        [JsonProperty("clazz")]
        public EntitlementDecrementResultClazz Clazz { get; set; }
        /// <summary>Entitlement collection id</summary>
        [JsonProperty("collectionId")]
        public string? CollectionId { get; set; }
        /// <summary>Entitlement created at</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Entitlement end date</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Entitlement features</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Entitlement granted at</summary>
        [JsonProperty("grantedAt")]
        public string? GrantedAt { get; set; }
        /// <summary>GrantedCode, the granted code</summary>
        [JsonProperty("grantedCode")]
        public string? GrantedCode { get; set; }
        /// <summary>Entitlement id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>ItemId of the entitlement</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>ItemNamespace for the purchased item</summary>
        [JsonProperty("itemNamespace")]
        public string ItemNamespace { get; set; }
        /// <summary>Snapshot of the item's catalog data at the time of grant.</summary>
        [JsonProperty("itemSnapshot")]
        public ItemSnapshot? ItemSnapshot { get; set; }
        /// <summary>Entitlement name</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Entitlement namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Whether entitlement have origin</summary>
        [JsonProperty("noOrigin")]
        public bool? NoOrigin { get; set; }
        /// <summary>Entitlement origin</summary>
        [JsonProperty("origin")]
        public EntitlementDecrementResultOrigin? Origin { get; set; }
        /// <summary>Whether the entitlement is available on the current platform.</summary>
        [JsonProperty("platformAvailable")]
        public bool? PlatformAvailable { get; set; }
        /// <summary>Whether this response replays a previous successful response. Only present when a requestId was included.</summary>
        [JsonProperty("replayed")]
        public bool? Replayed { get; set; }
        /// <summary>Client-provided request ID used for idempotency.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>Loot reward, only return when consume a loot box entitlement</summary>
        [JsonProperty("rewards")]
        public List<EntitlementLootBoxReward>? Rewards { get; set; }
        /// <summary>Sku for purchased item</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Entitlement source</summary>
        [JsonProperty("source")]
        public EntitlementDecrementResultSource? Source { get; set; }
        /// <summary>Whether the CONSUMABLE entitlement is stackable</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Entitlement start date</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>Entitlement status</summary>
        [JsonProperty("status")]
        public EntitlementDecrementResultStatus Status { get; set; }
        /// <summary>StoreId of the item, published store if omitted</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
        /// <summary>Entitlement type</summary>
        [JsonProperty("type")]
        public EntitlementDecrementResultType? Type { get; set; }
        /// <summary>Entitlement updated at</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>UseCount for entitlement</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
        /// <summary>UserId for this entitlement</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementDecrementResultAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementDecrementResultClazz
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementDecrementResultOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementDecrementResultSource
    {
        [EnumMember(Value = "ACHIEVEMENT")]
        ACHIEVEMENT,
        [EnumMember(Value = "GIFT")]
        GIFT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "OTHER")]
        OTHER,
        [EnumMember(Value = "PROMOTION")]
        PROMOTION,
        [EnumMember(Value = "PURCHASE")]
        PURCHASE,
        [EnumMember(Value = "REDEEM_CODE")]
        REDEEMCODE,
        [EnumMember(Value = "REFERRAL_BONUS")]
        REFERRALBONUS,
        [EnumMember(Value = "REWARD")]
        REWARD
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementDecrementResultStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "CONSUMED")]
        CONSUMED,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "SOLD")]
        SOLD
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementDecrementResultType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    /// <summary>A DTO object for granting entitlement API call.</summary>
    public class EntitlementGrant
    {
        /// <summary>Entitlement collection id, length 1-128</summary>
        [JsonProperty("collectionId")]
        public string? CollectionId { get; set; }
        /// <summary>Entitlement end date time</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>GrantedCode, the granted code</summary>
        [JsonProperty("grantedCode")]
        public string? GrantedCode { get; set; }
        /// <summary>Unique identifier for the item to grant.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Namespace of the item to grant.</summary>
        [JsonProperty("itemNamespace")]
        public string ItemNamespace { get; set; }
        /// <summary>Language tag for the entitlement. Allowed formats: en, en-US.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Additional key-value data forwarded to AGS events. The system does not store this data in the database.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Entitlement Origin, The platform of the entitlement.</summary>
        [JsonProperty("origin")]
        public EntitlementGrantOrigin? Origin { get; set; }
        /// <summary>Number of entitlement uses to grant.</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Source of the entitlement grant.</summary>
        [JsonProperty("source")]
        public EntitlementGrantSource? Source { get; set; }
        /// <summary>Entitlement start date time</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>Unique identifier for the store from which the user receives the item.</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementGrantOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementGrantSource
    {
        [EnumMember(Value = "ACHIEVEMENT")]
        ACHIEVEMENT,
        [EnumMember(Value = "GIFT")]
        GIFT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "OTHER")]
        OTHER,
        [EnumMember(Value = "PROMOTION")]
        PROMOTION,
        [EnumMember(Value = "PURCHASE")]
        PURCHASE,
        [EnumMember(Value = "REDEEM_CODE")]
        REDEEMCODE,
        [EnumMember(Value = "REFERRAL_BONUS")]
        REFERRALBONUS,
        [EnumMember(Value = "REWARD")]
        REWARD
    }

    /// <summary>Result of an entitlement grant operation, listing the granted entitlements and reason.</summary>
    public class EntitlementGrantResult
    {
        [JsonProperty("entitlementGrants")]
        public EntitlementGrant? EntitlementGrants { get; set; }
        /// <summary>Reason for the grant operation.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>History record of an entitlement action, including the action type, usage count change, and operator.</summary>
    public class EntitlementHistoryInfo
    {
        /// <summary>The action of entitlement, like GRANT, REVOKE</summary>
        [JsonProperty("action")]
        public EntitlementHistoryInfoAction Action { get; set; }
        /// <summary>The clazz of entitlement</summary>
        [JsonProperty("clazz")]
        public EntitlementHistoryInfoClazz? Clazz { get; set; }
        /// <summary>History create time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the entitlement.</summary>
        [JsonProperty("entitlementId")]
        public string EntitlementId { get; set; }
        /// <summary>The item id of entitlement</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>The namespace of entitlement</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>User ID or client ID of the operator who performed the action.</summary>
        [JsonProperty("operator")]
        public string Operator { get; set; }
        /// <summary>Platform that originally granted this entitlement.</summary>
        [JsonProperty("origin")]
        public EntitlementHistoryInfoOrigin? Origin { get; set; }
        /// <summary>Reason for the entitlement action.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>The sku of entitlement</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>History update time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>The reminder use count of a consumable entitlement.</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
        /// <summary>Changed use count.</summary>
        [JsonProperty("useCountChange")]
        public int? UseCountChange { get; set; }
        /// <summary>The owner id of entitlement</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementHistoryInfoAction
    {
        [EnumMember(Value = "DECREMENT")]
        DECREMENT,
        [EnumMember(Value = "DISABLE")]
        DISABLE,
        [EnumMember(Value = "ENABLE")]
        ENABLE,
        [EnumMember(Value = "GRANT")]
        GRANT,
        [EnumMember(Value = "REVOKE")]
        REVOKE,
        [EnumMember(Value = "SELL_BACK")]
        SELLBACK,
        [EnumMember(Value = "UPDATE")]
        UPDATE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementHistoryInfoClazz
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementHistoryInfoOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>Interface representation of an entitlement, including ownership, type, and usage details.</summary>
    public class EntitlementIfc
    {
        /// <summary>Unique identifier for the associated application.</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Type of application associated with the entitlement. Valid values: DEMO, DLC, GAME, SOFTWARE.</summary>
        [JsonProperty("appType")]
        public EntitlementIfcAppType? AppType { get; set; }
        /// <summary>Entitlement class. Valid values: APP, CODE, ENTITLEMENT, LOOTBOX, MEDIA, OPTIONBOX, SUBSCRIPTION.</summary>
        [JsonProperty("clazz")]
        public EntitlementIfcClazz? Clazz { get; set; }
        /// <summary>Unique identifier for the entitlement collection.</summary>
        [JsonProperty("collectionId")]
        public string? CollectionId { get; set; }
        /// <summary>Timestamp when the entitlement was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Date when the entitlement expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>List of feature flags associated with the entitlement.</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Redemption code used to grant this entitlement, if applicable.</summary>
        [JsonProperty("grantedCode")]
        public string? GrantedCode { get; set; }
        /// <summary>Unique identifier for the entitlement.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Unique identifier for the catalog item associated with the entitlement.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Namespace of the catalog item.</summary>
        [JsonProperty("itemNamespace")]
        public string? ItemNamespace { get; set; }
        /// <summary>Display name of the entitlement.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Whether the entitlement has no associated platform origin.</summary>
        [JsonProperty("noOrigin")]
        public bool? NoOrigin { get; set; }
        /// <summary>Platform origin of the entitlement. Valid values: Epic, GooglePlay, IOS, Nintendo, Oculus, Other, Playstation, Steam, System, Twitch, Xbox.</summary>
        [JsonProperty("origin")]
        public EntitlementIfcOrigin? Origin { get; set; }
        /// <summary>Stock-keeping unit identifier for the associated item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Date when the entitlement becomes active. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>Current status of the entitlement. Valid values: ACTIVE, CONSUMED, INACTIVE, REVOKED, SOLD.</summary>
        [JsonProperty("status")]
        public EntitlementIfcStatus? Status { get; set; }
        /// <summary>Unique identifier for the store this entitlement belongs to.</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
        /// <summary>Consumption type of the entitlement. Valid values: CONSUMABLE, DURABLE.</summary>
        [JsonProperty("type")]
        public EntitlementIfcType? Type { get; set; }
        /// <summary>Timestamp when the entitlement was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>Number of remaining uses for consumable entitlements.</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementIfcAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementIfcClazz
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementIfcOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementIfcStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "CONSUMED")]
        CONSUMED,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "SOLD")]
        SOLD
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementIfcType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    /// <summary>Detailed information about an entitlement, including ownership, type, usage, and grant details.</summary>
    public class EntitlementInfo
    {
        /// <summary>AppId if entitlement is an app</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>AppType if entitlement is an app</summary>
        [JsonProperty("appType")]
        public EntitlementInfoAppType? AppType { get; set; }
        /// <summary>Entitlement class</summary>
        [JsonProperty("clazz")]
        public EntitlementInfoClazz Clazz { get; set; }
        /// <summary>Entitlement collection id</summary>
        [JsonProperty("collectionId")]
        public string? CollectionId { get; set; }
        /// <summary>Entitlement created at</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Entitlement end date</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Entitlement features</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Entitlement granted at</summary>
        [JsonProperty("grantedAt")]
        public string? GrantedAt { get; set; }
        /// <summary>GrantedCode, the granted code</summary>
        [JsonProperty("grantedCode")]
        public string? GrantedCode { get; set; }
        /// <summary>Entitlement id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>ItemId of the entitlement</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>ItemNamespace for the purchased item</summary>
        [JsonProperty("itemNamespace")]
        public string ItemNamespace { get; set; }
        /// <summary>Snapshot of the item's catalog data at the time of grant.</summary>
        [JsonProperty("itemSnapshot")]
        public ItemSnapshot? ItemSnapshot { get; set; }
        /// <summary>Entitlement name</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Entitlement namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Whether entitlement have origin</summary>
        [JsonProperty("noOrigin")]
        public bool? NoOrigin { get; set; }
        /// <summary>Entitlement origin</summary>
        [JsonProperty("origin")]
        public EntitlementInfoOrigin? Origin { get; set; }
        /// <summary>Whether the entitlement is available on the current platform.</summary>
        [JsonProperty("platformAvailable")]
        public bool? PlatformAvailable { get; set; }
        /// <summary>Sku for purchased item</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Entitlement source</summary>
        [JsonProperty("source")]
        public EntitlementInfoSource? Source { get; set; }
        /// <summary>Whether the CONSUMABLE entitlement is stackable</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Entitlement start date</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>Entitlement status</summary>
        [JsonProperty("status")]
        public EntitlementInfoStatus Status { get; set; }
        /// <summary>StoreId of the item, published store if omitted</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
        /// <summary>Entitlement type</summary>
        [JsonProperty("type")]
        public EntitlementInfoType? Type { get; set; }
        /// <summary>Entitlement updated at</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>UseCount for entitlement</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
        /// <summary>UserId for this entitlement</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementInfoAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementInfoClazz
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementInfoOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementInfoSource
    {
        [EnumMember(Value = "ACHIEVEMENT")]
        ACHIEVEMENT,
        [EnumMember(Value = "GIFT")]
        GIFT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "OTHER")]
        OTHER,
        [EnumMember(Value = "PROMOTION")]
        PROMOTION,
        [EnumMember(Value = "PURCHASE")]
        PURCHASE,
        [EnumMember(Value = "REDEEM_CODE")]
        REDEEMCODE,
        [EnumMember(Value = "REFERRAL_BONUS")]
        REFERRALBONUS,
        [EnumMember(Value = "REWARD")]
        REWARD
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "CONSUMED")]
        CONSUMED,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "SOLD")]
        SOLD
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementInfoType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    /// <summary>Reward item from a loot box entitlement, including the item and quantity.</summary>
    public class EntitlementLootBoxReward
    {
        /// <summary>Number of items in this loot box reward.</summary>
        [JsonProperty("count")]
        public int? Count { get; set; }
        /// <summary>Unique identifier for the reward item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Stock-keeping unit identifier for the reward item.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
    }

    /// <summary>Outcome of syncing entitlement origins from a DLC platform, including rewards and failure reasons.</summary>
    public class EntitlementOriginSyncResult
    {
        /// <summary>Failure reason, recorded when the item sync fails.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>DLC reward associated with the sync result.</summary>
        [JsonProperty("reward")]
        public PlatformReward? Reward { get; set; }
        /// <summary>Entitlement Origin Sync and compensation result</summary>
        [JsonProperty("summary")]
        public List<RewardMigrationResult>? Summary { get; set; }
    }

    /// <summary>Ownership status of an entitlement for a specific item.</summary>
    public class EntitlementOwnership
    {
        /// <summary>Unique identifier for the item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Ownership</summary>
        [JsonProperty("owned")]
        public bool Owned { get; set; }
    }

    /// <summary>Paged list of entitlements.</summary>
    public class EntitlementPagingSlicedResult
    {
        /// <summary>List of entitlement records.</summary>
        [JsonProperty("data")]
        public List<EntitlementInfo>? Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Entitlement configuration for a specific platform, including allowed origins.</summary>
    public class EntitlementPlatformConfigInfo
    {
        /// <summary>Allowed entitlement origins</summary>
        [JsonProperty("allowedPlatformOrigins")]
        public List<string> AllowedPlatformOrigins { get; set; }
        /// <summary>Timestamp when the configuration was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Unique identifier for the platform configuration.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Platform identifier this configuration applies to.</summary>
        [JsonProperty("platform")]
        public string Platform { get; set; }
        /// <summary>Timestamp when the configuration was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>A DTO object for updating entitlement platform config API call.</summary>
    public class EntitlementPlatformConfigUpdate
    {
        /// <summary>List of platform origins allowed for this entitlement configuration.</summary>
        [JsonProperty("allowedPlatformOrigins")]
        public List<EntitlementPlatformConfigUpdateAllowedPlatformOrigins>? AllowedPlatformOrigins { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementPlatformConfigUpdateAllowedPlatformOrigins
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>Result of an entitlement revocation pre-check.</summary>
    public class EntitlementPrechekResult
    {
        /// <summary>Whether the system can revoke the entitlement. Defaults to false when not specified.</summary>
        [JsonProperty("isRevokePossible")]
        public bool? IsRevokePossible { get; set; }
    }

    /// <summary>Details of a single entitlement revocation, including status, strategy, and reason.</summary>
    public class EntitlementRevocation
    {
        /// <summary>Custom revocation data for non-standard revocation strategies.</summary>
        [JsonProperty("customRevocation")]
        public Dictionary<string, object>? CustomRevocation { get; set; }
        /// <summary>Unique identifier for the entitlement to revoke.</summary>
        [JsonProperty("entitlementId")]
        public string? EntitlementId { get; set; }
        /// <summary>Unique identifier for the item associated with this revocation.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Stock-keeping unit identifier for the revoked item.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Number of uses to revoke.</summary>
        [JsonProperty("quantity")]
        public long? Quantity { get; set; }
        /// <summary>Reason for the revocation.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Strategy used to handle the revocation.</summary>
        [JsonProperty("revocationStrategy")]
        public string? RevocationStrategy { get; set; }
        /// <summary>Whether the system skipped the revocation.</summary>
        [JsonProperty("skipped")]
        public bool? Skipped { get; set; }
        /// <summary>Outcome of the revocation attempt. Valid values: FAIL, SUCCESS.</summary>
        [JsonProperty("status")]
        public EntitlementRevocationStatus? Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementRevocationStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Revocation configuration for consumable and durable entitlements.</summary>
    public class EntitlementRevocationConfig
    {
        /// <summary>Revocation configuration for consumable entitlements.</summary>
        [JsonProperty("consumable")]
        public ConsumableEntitlementRevocationConfig? Consumable { get; set; }
        /// <summary>Revocation configuration for durable entitlements.</summary>
        [JsonProperty("durable")]
        public DurableEntitlementRevocationConfig? Durable { get; set; }
    }

    /// <summary>A DTO object for revoke entitlement API call.</summary>
    public class EntitlementRevokeRequest
    {
        /// <summary>Additional key-value data forwarded to AGS events. The system does not store this data in the database.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
    }

    /// <summary>Result of an entitlement revocation, including status and reason.</summary>
    public class EntitlementRevokeResult
    {
        /// <summary>Unique identifier for the revoked entitlement.</summary>
        [JsonProperty("entitlementId")]
        public string? EntitlementId { get; set; }
        /// <summary>Reason for the revocation.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    /// <summary>A DTO object for sell entitlement.</summary>
    public class EntitlementSoldRequest
    {
        /// <summary>Optional client-provided request ID for idempotent execution. Resubmitting the same ID returns the original successful response.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>The use count to sell, 1 for default, durable entitlement only allow 1</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    /// <summary>Result of selling a consumable entitlement, including updated entitlement state and credit summaries.</summary>
    public class EntitlementSoldResult
    {
        /// <summary>CreditSummaries, The money from the sale</summary>
        [JsonProperty("creditSummaries")]
        public List<CreditSummary>? CreditSummaries { get; set; }
        /// <summary>Updated entitlement state after the sale.</summary>
        [JsonProperty("entitlementInfo")]
        public EntitlementInfo? EntitlementInfo { get; set; }
        /// <summary>Whether this response replays a previous successful response. Only present when a requestId was included.</summary>
        [JsonProperty("replayed")]
        public bool? Replayed { get; set; }
        /// <summary>Client-provided request ID used for idempotency.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
    }

    /// <summary>Request to split a consumable entitlement's uses into a new separate entitlement.</summary>
    public class EntitlementSplitRequest
    {
        /// <summary>Additional key-value data forwarded to AGS events. The system does not store this data in the database.</summary>
        [JsonProperty("metadata")]
        public PublicEntitlementMetadata? Metadata { get; set; }
        /// <summary>Number of uses to split into the new entitlement.</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    /// <summary>Result of splitting a consumable entitlement, including updated source and new target entitlement info.</summary>
    public class EntitlementSplitResult
    {
        /// <summary>Updated source entitlement state after the split.</summary>
        [JsonProperty("source")]
        public EntitlementInfo? Source { get; set; }
        /// <summary>Newly created target entitlement state after the split.</summary>
        [JsonProperty("target")]
        public EntitlementInfo? Target { get; set; }
    }

    /// <summary>Summary of an entitlement, including item, type, usage, and date range.</summary>
    public class EntitlementSummary
    {
        /// <summary>Entitlement class</summary>
        [JsonProperty("clazz")]
        public EntitlementSummaryClazz Clazz { get; set; }
        /// <summary>Unique identifier for the entitlement collection.</summary>
        [JsonProperty("collectionId")]
        public string? CollectionId { get; set; }
        /// <summary>Timestamp when the entitlement was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>End date time</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Redemption code used to grant this entitlement.</summary>
        [JsonProperty("grantedCode")]
        public string? GrantedCode { get; set; }
        /// <summary>Entitlement id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Unique identifier for the catalog item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Entitlement name. Most of the time entitlement name is the same as the item name.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Entitlement namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Whether entitlement have origin</summary>
        [JsonProperty("noOrigin")]
        public bool? NoOrigin { get; set; }
        /// <summary>Entitlement origin</summary>
        [JsonProperty("origin")]
        public EntitlementSummaryOrigin? Origin { get; set; }
        /// <summary>Whether the CONSUMABLE entitlement is stackable</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>CONSUMABLE entitlement stacked use count</summary>
        [JsonProperty("stackedUseCount")]
        public int? StackedUseCount { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>Item store id, null if published store</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
        /// <summary>Entitlement type</summary>
        [JsonProperty("type")]
        public EntitlementSummaryType Type { get; set; }
        /// <summary>Timestamp when the entitlement was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>UserId for this entitlement</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementSummaryClazz
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementSummaryOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementSummaryType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    /// <summary>Request to transfer entitlement uses to another entitlement.</summary>
    public class EntitlementTransferRequest
    {
        /// <summary>Unique identifier for the target entitlement to transfer uses to.</summary>
        [JsonProperty("entitlementId")]
        public string? EntitlementId { get; set; }
        /// <summary>Additional key-value data forwarded to AGS events. The system does not store this data in the database.</summary>
        [JsonProperty("metadata")]
        public PublicEntitlementMetadata? Metadata { get; set; }
        /// <summary>Number of uses to transfer. When omitted, the operation transfers all remaining uses.</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    /// <summary>Result of transferring entitlement uses, including updated source and target entitlement info.</summary>
    public class EntitlementTransferResult
    {
        /// <summary>Updated source entitlement state after the transfer.</summary>
        [JsonProperty("source")]
        public EntitlementInfo? Source { get; set; }
        /// <summary>Target entitlement state after receiving the transferred uses.</summary>
        [JsonProperty("target")]
        public EntitlementInfo? Target { get; set; }
    }

    /// <summary>A DTO object for updating entitlement API call. Leave the field empty if don't want to update.</summary>
    public class EntitlementUpdate
    {
        /// <summary>Entitlement collection id, length 1-128</summary>
        [JsonProperty("collectionId")]
        public string? CollectionId { get; set; }
        /// <summary>End date of the entitlement. yyyy-MM-dd'T'HH:mm:ss.SSS'Z'</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>List of field names to set to null in this update.</summary>
        [JsonProperty("nullFieldList")]
        public List<string>? NullFieldList { get; set; }
        /// <summary>Origin of the entitlement</summary>
        [JsonProperty("origin")]
        public EntitlementUpdateOrigin? Origin { get; set; }
        /// <summary>Update reason</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Start date of the entitlement. yyyy-MM-dd'T'HH:mm:ss.SSS'Z'</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>Updated status for the entitlement. Valid values: ACTIVE, CONSUMED, INACTIVE, REVOKED, SOLD.</summary>
        [JsonProperty("status")]
        public EntitlementUpdateStatus? Status { get; set; }
        /// <summary>UseCount of a consumable entitlement</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementUpdateOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EntitlementUpdateStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "CONSUMED")]
        CONSUMED,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "SOLD")]
        SOLD
    }

    /// <summary>Request to sync DLC entitlements from Epic Games using a JWT token.</summary>
    public class EpicGamesDLCSyncRequest
    {
        /// <summary>JWT token issued by Epic Games for authenticating the DLC sync request.</summary>
        [JsonProperty("epicGamesJwtToken")]
        public string? EpicGamesJwtToken { get; set; }
    }

    /// <summary>Epic Games IAP configuration for a namespace, including the sandbox ID.</summary>
    public class EpicGamesIAPConfigInfo
    {
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Epic games sandbox id</summary>
        [JsonProperty("sandboxId")]
        public string? SandboxId { get; set; }
    }

    /// <summary>Request to configure Epic Games IAP integration with a sandbox ID.</summary>
    public class EpicGamesIAPConfigRequest
    {
        /// <summary>Epic Games sandbox ID for the IAP integration.</summary>
        [JsonProperty("sandboxId")]
        public string SandboxId { get; set; }
    }

    /// <summary>Request to reconcile Epic Games IAP purchases using a JWT token.</summary>
    public class EpicGamesReconcileRequest
    {
        /// <summary>JWT token issued by Epic Games for authenticating the reconcile request.</summary>
        [JsonProperty("epicGamesJwtToken")]
        public string? EpicGamesJwtToken { get; set; }
    }

    /// <summary>Result of reconciling an Epic Games IAP purchase, including fulfillment status and item details.</summary>
    public class EpicGamesReconcileResult
    {
        /// <summary>Unique identifier for the item in Epic Games.</summary>
        [JsonProperty("epicGamesItemId")]
        public string? EpicGamesItemId { get; set; }
        /// <summary>Unique identifier for the platform catalog item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Stock-keeping unit identifier for the reconciled item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Reconciliation status. Valid values: FAILED, FULFILLED, PARTIAL_REVOKED, REVOKED, REVOKE_FAILED, VERIFIED.</summary>
        [JsonProperty("status")]
        public EpicGamesReconcileResultStatus? Status { get; set; }
        /// <summary>Unique identifier for the reconciliation transaction.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum EpicGamesReconcileResultStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "PARTIAL_REVOKED")]
        PARTIALREVOKED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED,
        [EnumMember(Value = "VERIFIED")]
        VERIFIED
    }

    /// <summary>Error response containing an error code, message, and optional debug details.</summary>
    public class ErrorEntity
    {
        /// <summary>Internal server error stack trace in configured environment</summary>
        [JsonProperty("devStackTrace")]
        public string? DevStackTrace { get; set; }
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>Key-value pairs used to populate variables in the error message template.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
        [JsonProperty("requiredPermission")]
        public Permission? RequiredPermission { get; set; }
    }

    /// <summary>Estimated prices for an item in a specific region across available currencies.</summary>
    public class EstimatedPriceInfo
    {
        /// <summary>Estimated prices in different currencies for the region. May be null or empty when no prices are available — for example, if the item is not yet for sale or the region currency is not configured.</summary>
        [JsonProperty("estimatedPrices")]
        public List<AvailablePrice>? EstimatedPrices { get; set; }
        /// <summary>Unique identifier for the item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Price region</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
    }

    /// <summary>Additional contextual data attached to a platform event.</summary>
    public class EventAdditionalData
    {
        /// <summary>Entitlement records associated with the event.</summary>
        [JsonProperty("entitlement")]
        public List<AdditionalDataEntitlement>? Entitlement { get; set; }
        /// <summary>Purpose or context of the event.</summary>
        [JsonProperty("purpose")]
        public string? Purpose { get; set; }
    }

    /// <summary>Wrapper for the event data object.</summary>
    public class EventPayload
    {
        /// <summary>The event data object.</summary>
        [JsonProperty("payload")]
        public Dictionary<string, object>? Payload { get; set; }
    }

    /// <summary>Request to export a store, optionally filtered to specific items.</summary>
    public class ExportStoreRequest
    {
        /// <summary>List of item IDs to include in the export. Exports all items when empty.</summary>
        [JsonProperty("itemIds")]
        public List<string>? ItemIds { get; set; }
    }

    /// <summary>Request to export store catalog data to CSV format.</summary>
    public class ExportStoreToCSVRequest
    {
        /// <summary>Type of catalog to export. Valid values: APP, CATEGORY, ITEM, SECTION, VIEW.</summary>
        [JsonProperty("catalogType")]
        public ExportStoreToCSVRequestCatalogType CatalogType { get; set; }
        /// <summary>Fields to include in the CSV output. When empty, includes all fields.</summary>
        [JsonProperty("fieldsToBeIncluded")]
        public List<string>? FieldsToBeIncluded { get; set; }
        /// <summary>IDs of the catalog entries to export. When empty, exports all entries of the catalog type.</summary>
        [JsonProperty("idsToBeExported")]
        public List<string>? IdsToBeExported { get; set; }
        /// <summary>Store to export. Defaults to the published store when not specified.</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ExportStoreToCSVRequestCatalogType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CATEGORY")]
        CATEGORY,
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "SECTION")]
        SECTION,
        [EnumMember(Value = "VIEW")]
        VIEW
    }

    /// <summary>Summary of an extension item fulfillment, including the item, quantity, and grant details.</summary>
    public class ExtensionFulfillmentSummary
    {
        /// <summary>Timestamp when the system granted the fulfillment. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("grantedAt")]
        public string? GrantedAt { get; set; }
        /// <summary>Customized item sub type</summary>
        [JsonProperty("itemClazz")]
        public string? ItemClazz { get; set; }
        /// <summary>Customized item properties</summary>
        [JsonProperty("itemExt")]
        public Dictionary<string, object>? ItemExt { get; set; }
        /// <summary>Unique identifier for the fulfilled item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Type of the fulfilled item. Valid values: APP, BUNDLE, CODE, COINS, EXTENSION, INGAMEITEM, LOOTBOX, MEDIA, OPTIONBOX, SEASON, SUBSCRIPTION.</summary>
        [JsonProperty("itemType")]
        public ExtensionFulfillmentSummaryItemType? ItemType { get; set; }
        /// <summary>Customized external fulfillment results</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Number of items fulfilled.</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ExtensionFulfillmentSummaryItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    /// <summary>Request to create a payment order for an external payment provider.</summary>
    public class ExternalPaymentOrderCreate
    {
        /// <summary>Currency code, default is USD</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Currency namespace, default is publisher namespace</summary>
        [JsonProperty("currencyNamespace")]
        public string? CurrencyNamespace { get; set; }
        /// <summary>Additional custom parameters to pass to the payment provider.</summary>
        [JsonProperty("customParameters")]
        public Dictionary<string, object>? CustomParameters { get; set; }
        /// <summary>Order desc, max length 2000</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>External order id</summary>
        [JsonProperty("extOrderNo")]
        public string ExtOrderNo { get; set; }
        /// <summary>Optional, external user id, can be the character id</summary>
        [JsonProperty("extUserId")]
        public string? ExtUserId { get; set; }
        /// <summary>Type of item being purchased. Valid values: APP, BUNDLE, CODE, COINS, EXTENSION, INGAMEITEM, LOOTBOX, MEDIA, OPTIONBOX, SEASON, SUBSCRIPTION.</summary>
        [JsonProperty("itemType")]
        public ExternalPaymentOrderCreateItemType? ItemType { get; set; }
        /// <summary>Language tag for the order. Allowed formats: en, en-US.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Additional key-value metadata for the payment order.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, string>? Metadata { get; set; }
        /// <summary>Custom callback URL that receives a notification when the payment completes.</summary>
        [JsonProperty("notifyUrl")]
        public string? NotifyUrl { get; set; }
        /// <summary>TEST PURPOSE, if set it will not send async notification to the API invoker, only can set true while this payment is sandbox</summary>
        [JsonProperty("omitNotification")]
        public bool? OmitNotification { get; set; }
        /// <summary>Platform identifier for the payment.</summary>
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        /// <summary>Price of order</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>Recurring payment order which has recurring token, will do recurring payment if present, otherwise start normal payment flow</summary>
        [JsonProperty("recurringPaymentOrderNo")]
        public string? RecurringPaymentOrderNo { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Custom URL to redirect the user to after the payment completes.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>TEST PURPOSE, sandbox(Active in real currency mode), default is false</summary>
        [JsonProperty("sandbox")]
        public bool? Sandbox { get; set; }
        /// <summary>Optional, unique identity for the item</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Subscription ID used to save the payment token for recurring billing.</summary>
        [JsonProperty("subscriptionId")]
        public string? SubscriptionId { get; set; }
        /// <summary>The game namespace</summary>
        [JsonProperty("targetNamespace")]
        public string TargetNamespace { get; set; }
        /// <summary>The user id in game namespace</summary>
        [JsonProperty("targetUserId")]
        public string TargetUserId { get; set; }
        /// <summary>Order title</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ExternalPaymentOrderCreateItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    /// <summary>Feature flag name and the items that reference it.</summary>
    public class FeatureReference
    {
        /// <summary>Feature flag name.</summary>
        [JsonProperty("feature")]
        public FeatureReferenceFeature? Feature { get; set; }
        /// <summary>List of items referencing this feature flag.</summary>
        [JsonProperty("references")]
        public List<ModuleReference>? References { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FeatureReferenceFeature
    {
        [EnumMember(Value = "CAMPAIGN")]
        CAMPAIGN,
        [EnumMember(Value = "CATALOG")]
        CATALOG,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "REWARD")]
        REWARD
    }

    /// <summary>Validation error for a specific request field, including the error code and message.</summary>
    public class FieldValidationError
    {
        /// <summary>Numeric code identifying the validation error.</summary>
        [JsonProperty("errorCode")]
        public string? ErrorCode { get; set; }
        /// <summary>Name of the field that failed validation.</summary>
        [JsonProperty("errorField")]
        public string? ErrorField { get; set; }
        /// <summary>Human-readable description of the validation failure.</summary>
        [JsonProperty("errorMessage")]
        public string? ErrorMessage { get; set; }
        /// <summary>The value that failed validation.</summary>
        [JsonProperty("errorValue")]
        public string? ErrorValue { get; set; }
        /// <summary>Key-value pairs used to populate variables in the error message template.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
    }

    /// <summary>Configuration for a fixed-period item rotation, including duration, item count, and backfill behavior.</summary>
    public class FixedPeriodRotationConfig
    {
        /// <summary>Backfill type: NONE/CUSTOM, default is NONE</summary>
        [JsonProperty("backfillType")]
        public FixedPeriodRotationConfigBackfillType? BackfillType { get; set; }
        /// <summary>Duration: rotation duration, unit is minutes, min duration is 1</summary>
        [JsonProperty("duration")]
        public int? Duration { get; set; }
        /// <summary>Returned item count, min is 1, default is 1</summary>
        [JsonProperty("itemCount")]
        public int? ItemCount { get; set; }
        /// <summary>Item rotation rule: SEQUENCE/LOOP. default is SEQUENCE</summary>
        [JsonProperty("rule")]
        public FixedPeriodRotationConfigRule? Rule { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FixedPeriodRotationConfigBackfillType
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "NONE")]
        NONE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FixedPeriodRotationConfigRule
    {
        [EnumMember(Value = "LOOP")]
        LOOP,
        [EnumMember(Value = "SEQUENCE")]
        SEQUENCE
    }

    /// <summary>Result of fulfilling a single item in a bundle, including success or error details.</summary>
    public class FulfillBundledItemResult
    {
        /// <summary>Error message if the item fulfillment failed.</summary>
        [JsonProperty("error")]
        public string? Error { get; set; }
        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }
        [JsonProperty("httpStatus")]
        public int? HttpStatus { get; set; }
        /// <summary>Unique identifier for the fulfilled item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Stock-keeping unit identifier for the fulfilled item.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
        /// <summary>Number of items fulfilled.</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
    }

    /// <summary>Request to redeem a fulfillment code on behalf of a user.</summary>
    public class FulfillCodeRequest
    {
        /// <summary>Campaign code</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Language tag for the request. Allowed formats: en, en-US.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
    }

    /// <summary>Payload for fulfilling a single item, including the item identity and entitlement details.</summary>
    public class FulFillItemPayload
    {
        /// <summary>Number of items to fulfill.</summary>
        [JsonProperty("count")]
        public int Count { get; set; }
        /// <summary>Entitlement collection id, length 1-128</summary>
        [JsonProperty("entitlementCollectionId")]
        public string? EntitlementCollectionId { get; set; }
        /// <summary>Platform origin for the entitlement grant. Valid values: Epic, GooglePlay, IOS, Nintendo, Oculus, Other, Playstation, Steam, System, Twitch, Xbox.</summary>
        [JsonProperty("entitlementOrigin")]
        public FulFillItemPayloadEntitlementOrigin? EntitlementOrigin { get; set; }
        /// <summary>Item identifier value, interpreted according to itemIdentityType.</summary>
        [JsonProperty("itemIdentity")]
        public string ItemIdentity { get; set; }
        /// <summary>Type of identifier used in itemIdentity. Valid values: ITEM_ID, ITEM_SKU.</summary>
        [JsonProperty("itemIdentityType")]
        public FulFillItemPayloadItemIdentityType ItemIdentityType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulFillItemPayloadEntitlementOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulFillItemPayloadItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    /// <summary>Result of a single item fulfillment, including any errors and fulfilled items.</summary>
    public class FulfillItemResult
    {
        /// <summary>Error message if the item fulfillment failed.</summary>
        [JsonProperty("error")]
        public string? Error { get; set; }
        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }
        [JsonProperty("httpStatus")]
        public int? HttpStatus { get; set; }
        /// <summary>Unique identifier for the fulfilled item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Stock-keeping unit identifier for the fulfilled item.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Fulfilled sub-items from the fulfillment.</summary>
        [JsonProperty("items")]
        public List<FulfillBundledItemResult>? Items { get; set; }
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
    }

    /// <summary>History record of a fulfillment action, including the action type, state, and related history IDs.</summary>
    public class FulfillmentActionHistory
    {
        /// <summary>Type of fulfillment action. Valid values: FULFILLMENT, REVOKE_FULFILLMENT.</summary>
        [JsonProperty("action")]
        public FulfillmentActionHistoryAction? Action { get; set; }
        /// <summary>Timestamp when the action was recorded. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Unique identifier for the related fulfillment history record.</summary>
        [JsonProperty("fulfillmentHistoryId")]
        public string? FulfillmentHistoryId { get; set; }
        /// <summary>Unique identifier for the related revocation history record.</summary>
        [JsonProperty("revocationHistoryId")]
        public string? RevocationHistoryId { get; set; }
        /// <summary>State of the fulfillment action. Valid values: FULFILLED, FULFILL_FAILED, REVOKED, REVOKE_FAILED.</summary>
        [JsonProperty("state")]
        public FulfillmentActionHistoryState? State { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentActionHistoryAction
    {
        [EnumMember(Value = "FULFILLMENT")]
        FULFILLMENT,
        [EnumMember(Value = "REVOKE_FULFILLMENT")]
        REVOKEFULFILLMENT
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentActionHistoryState
    {
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "FULFILL_FAILED")]
        FULFILLFAILED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED
    }

    /// <summary>Error details from a failed fulfillment operation.</summary>
    public class FulfillmentError
    {
        /// <summary>Error code</summary>
        [JsonProperty("code")]
        public int? Code { get; set; }
        /// <summary>HTTP status code returned by the failed fulfillment.</summary>
        [JsonProperty("httpStatus")]
        public int? HttpStatus { get; set; }
        /// <summary>Error message</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }
    }

    /// <summary>Historical record of a fulfillment operation, including items granted and current status.</summary>
    public class FulfillmentHistoryInfo
    {
        /// <summary>Redeemed code</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
        /// <summary>Timestamp when the fulfillment was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Credit granted</summary>
        [JsonProperty("creditSummaries")]
        public List<CreditSummary>? CreditSummaries { get; set; }
        /// <summary>Platform origin for the granted entitlements. Valid values: Epic, GooglePlay, IOS, Nintendo, Oculus, Other, Playstation, Steam, System, Twitch, Xbox.</summary>
        [JsonProperty("entitlementOrigin")]
        public FulfillmentHistoryInfoEntitlementOrigin? EntitlementOrigin { get; set; }
        /// <summary>Entitlement granted</summary>
        [JsonProperty("entitlementSummaries")]
        public List<EntitlementSummary>? EntitlementSummaries { get; set; }
        /// <summary>Extension fulfillment granted</summary>
        [JsonProperty("extensionFulfillmentSummaries")]
        public List<ExtensionFulfillmentSummary>? ExtensionFulfillmentSummaries { get; set; }
        /// <summary>Items should do fulfillment</summary>
        [JsonProperty("fulfillItems")]
        public List<FulfillmentItem>? FulfillItems { get; set; }
        /// <summary>Error details from a failed fulfillment, if applicable.</summary>
        [JsonProperty("fulfillmentError")]
        public FulfillmentError? FulfillmentError { get; set; }
        /// <summary>Item ids already granted</summary>
        [JsonProperty("grantedItemIds")]
        public List<string>? GrantedItemIds { get; set; }
        /// <summary>Unique identifier for the fulfillment history record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Order number associated with this fulfillment.</summary>
        [JsonProperty("orderNo")]
        public string? OrderNo { get; set; }
        /// <summary>Fulfillment status</summary>
        [JsonProperty("status")]
        public FulfillmentHistoryInfoStatus Status { get; set; }
        /// <summary>subscriptions granted</summary>
        [JsonProperty("subscriptionSummaries")]
        public List<SubscriptionSummary>? SubscriptionSummaries { get; set; }
        /// <summary>Timestamp when the fulfillment was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>user seasons granted</summary>
        [JsonProperty("userSeasonSummaries")]
        public List<UserSeasonSummary>? UserSeasonSummaries { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentHistoryInfoEntitlementOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentHistoryInfoStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Paged list of fulfillment history records.</summary>
    public class FulfillmentHistoryPagingSlicedResult
    {
        /// <summary>List of fulfillment history records.</summary>
        [JsonProperty("data")]
        public List<FulfillmentHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Detailed state information for a fulfillment, including items, actions, and transaction details.</summary>
    public class FulfillmentInfo
    {
        /// <summary>Actions history</summary>
        [JsonProperty("actions")]
        public List<FulfillmentActionHistory>? Actions { get; set; }
        /// <summary>Timestamp when the fulfillment was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the fulfillment.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Items should do fulfillment</summary>
        [JsonProperty("items")]
        public List<FulfillmentItem>? Items { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Original fulfillment request JSON, for recovering an interrupted caller transaction</summary>
        [JsonProperty("payloadJson")]
        public string? PayloadJson { get; set; }
        /// <summary>Current state of the fulfillment. Valid values: FULFILLED, FULFILL_FAILED, REVOKED, REVOKE_FAILED.</summary>
        [JsonProperty("state")]
        public FulfillmentInfoState? State { get; set; }
        /// <summary>Additional information about the current fulfillment state.</summary>
        [JsonProperty("stateInfo")]
        public FulfillmentStateInfo? StateInfo { get; set; }
        /// <summary>Unique identifier for the transaction.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>Timestamp when the fulfillment was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentInfoState
    {
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "FULFILL_FAILED")]
        FULFILLFAILED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED
    }

    /// <summary>Item for a fulfillment operation.</summary>
    public class FulfillmentItem
    {
        /// <summary>Additional subscription days to grant beyond the standard duration.</summary>
        [JsonProperty("extraSubscriptionDays")]
        public int? ExtraSubscriptionDays { get; set; }
        /// <summary>Unique identifier for the item to fulfill.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Display name of the item to fulfill.</summary>
        [JsonProperty("itemName")]
        public string? ItemName { get; set; }
        /// <summary>Stock-keeping unit identifier for the item to fulfill.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Type of item to fulfill. Valid values: APP, BUNDLE, CODE, COINS, EXTENSION, INGAMEITEM, LOOTBOX, MEDIA, OPTIONBOX, SEASON, SUBSCRIPTION.</summary>
        [JsonProperty("itemType")]
        public FulfillmentItemItemType? ItemType { get; set; }
        /// <summary>Number of items to fulfill.</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>Draft store id, published store if omitted</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentItemItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    /// <summary>Paged list of fulfillment records.</summary>
    public class FulfillmentPagingSlicedResult
    {
        /// <summary>List of fulfillment records.</summary>
        [JsonProperty("data")]
        public List<FulfillmentInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Summary result of a fulfillment operation, including granted entitlements, credits, and subscriptions.</summary>
    public class FulfillmentResult
    {
        /// <summary>Credit granted</summary>
        [JsonProperty("creditSummaries")]
        public List<CreditSummary>? CreditSummaries { get; set; }
        /// <summary>Entitlement granted</summary>
        [JsonProperty("entitlementSummaries")]
        public List<EntitlementSummary>? EntitlementSummaries { get; set; }
        /// <summary>Fulfillment history id, only fulfill rewards will return this filed currently.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Affected subscriptions</summary>
        [JsonProperty("subscriptionSummaries")]
        public List<SubscriptionSummary>? SubscriptionSummaries { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Request to create a fulfillment script definition.</summary>
    public class FulfillmentScriptCreate
    {
        /// <summary>Javascript script for grant days, expression expected to return integer, -1 means unlimited. It only execute while there's no endDate specified while do fulfillment</summary>
        [JsonProperty("grantDays")]
        public string? GrantDays { get; set; }
    }

    /// <summary>Information about a fulfillment script, including its ID and configuration.</summary>
    public class FulfillmentScriptInfo
    {
        /// <summary>Javascript script for grant days, expression expected to return integer, -1 means unlimited. It only execute while there's no endDate specified while do fulfillment</summary>
        [JsonProperty("grantDays")]
        public string? GrantDays { get; set; }
        /// <summary>Unique identifier for the fulfillment script.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
    }

    /// <summary>Request to update a fulfillment script definition.</summary>
    public class FulfillmentScriptUpdate
    {
        /// <summary>Javascript script for grant days, expression expected to return integer, -1 means unlimited. It only execute while there's no endDate specified while do fulfillment</summary>
        [JsonProperty("grantDays")]
        public string? GrantDays { get; set; }
    }

    /// <summary>Lists of items that succeeded or failed during a fulfillment operation.</summary>
    public class FulfillmentStateInfo
    {
        /// <summary>Items that failed during the fulfillment operation.</summary>
        [JsonProperty("failedList")]
        public List<FulfillItemResult>? FailedList { get; set; }
        /// <summary>Items that succeeded during the fulfillment operation.</summary>
        [JsonProperty("successList")]
        public List<FulfillItemResult>? SuccessList { get; set; }
    }

    /// <summary>A DTO object for fulfillment v2 request API call.</summary>
    public class FulfillmentV2Request
    {
        /// <summary>List of items to fulfill in this request.</summary>
        [JsonProperty("items")]
        public List<FulfillmentV2RequestItem>? Items { get; set; }
    }

    /// <summary>A DTO object for fulfillment v2 request item.</summary>
    public class FulfillmentV2RequestItem
    {
        /// <summary>Duration in seconds, ignored if the endDate is present</summary>
        [JsonProperty("duration")]
        public int? Duration { get; set; }
        /// <summary>End date time</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Entitlement collection id, length 1-128</summary>
        [JsonProperty("entitlementCollectionId")]
        public string? EntitlementCollectionId { get; set; }
        /// <summary>Platform origin for the entitlement grant. Valid values: Epic, GooglePlay, IOS, Nintendo, Oculus, Other, Playstation, Steam, System, Twitch, Xbox.</summary>
        [JsonProperty("entitlementOrigin")]
        public FulfillmentV2RequestItemEntitlementOrigin? EntitlementOrigin { get; set; }
        /// <summary>Unique identifier for the item to fulfill.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Stock-keeping unit identifier for the item to fulfill.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Language tag for the fulfillment. Allowed formats: en, en-US.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Additional key-value metadata for the fulfillment.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Order number associated with this fulfillment.</summary>
        [JsonProperty("orderNo")]
        public string? OrderNo { get; set; }
        /// <summary>Platform origin for the fulfillment. Valid values: Epic, GooglePlay, IOS, Nintendo, Oculus, Other, Playstation, Steam, System, Twitch, Xbox.</summary>
        [JsonProperty("origin")]
        public FulfillmentV2RequestItemOrigin? Origin { get; set; }
        /// <summary>Bundle component quantities per bundle, keyed by component item ID. Zero excludes a component; omitted components use catalog quantities. Applied before multiplying by quantity. Retries and revocations use the saved component quantities.</summary>
        [JsonProperty("overrideBundleItemQty")]
        public Dictionary<string, int>? OverrideBundleItemQty { get; set; }
        /// <summary>Number of items to fulfill.</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>Region for the fulfillment.</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Source of the fulfillment. Valid values: ACHIEVEMENT, CONSUME_ENTITLEMENT, DLC, EXPIRATION, GIFT, IAP, IAP_CHARGEBACK_REVERSED, ORDER_REVOCATION, OTHER, PAYMENT, PROMOTION, PURCHASE, REDEEM_CODE, REFERRAL_BONUS, REWARD, SELL_BACK.</summary>
        [JsonProperty("source")]
        public FulfillmentV2RequestItemSource? Source { get; set; }
        /// <summary>Start date time</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>Unique identifier for the store.</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentV2RequestItemEntitlementOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentV2RequestItemOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentV2RequestItemSource
    {
        [EnumMember(Value = "ACHIEVEMENT")]
        ACHIEVEMENT,
        [EnumMember(Value = "CONSUME_ENTITLEMENT")]
        CONSUMEENTITLEMENT,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "EXPIRATION")]
        EXPIRATION,
        [EnumMember(Value = "GIFT")]
        GIFT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "IAP_CHARGEBACK_REVERSED")]
        IAPCHARGEBACKREVERSED,
        [EnumMember(Value = "ORDER_REVOCATION")]
        ORDERREVOCATION,
        [EnumMember(Value = "OTHER")]
        OTHER,
        [EnumMember(Value = "PAYMENT")]
        PAYMENT,
        [EnumMember(Value = "PROMOTION")]
        PROMOTION,
        [EnumMember(Value = "PURCHASE")]
        PURCHASE,
        [EnumMember(Value = "REDEEM_CODE")]
        REDEEMCODE,
        [EnumMember(Value = "REFERRAL_BONUS")]
        REFERRALBONUS,
        [EnumMember(Value = "REWARD")]
        REWARD,
        [EnumMember(Value = "SELL_BACK")]
        SELLBACK
    }

    /// <summary>Result of a v2 fulfillment operation, including state, items, and granted entitlements.</summary>
    public class FulfillmentV2Result
    {
        /// <summary>Credit granted</summary>
        [JsonProperty("creditSummaries")]
        public List<CreditSummary>? CreditSummaries { get; set; }
        /// <summary>Entitlement granted</summary>
        [JsonProperty("entitlementSummaries")]
        public List<EntitlementSummary>? EntitlementSummaries { get; set; }
        /// <summary>extension fulfillment granted</summary>
        [JsonProperty("extensionFulfillmentSummaries")]
        public List<ExtensionFulfillmentSummary>? ExtensionFulfillmentSummaries { get; set; }
        /// <summary>Fulfillment id</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Item</summary>
        [JsonProperty("items")]
        public List<FulfillmentItem> Items { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Current state of the fulfillment. Valid values: FULFILLED, FULFILL_FAILED, REVOKED, REVOKE_FAILED.</summary>
        [JsonProperty("state")]
        public FulfillmentV2ResultState State { get; set; }
        /// <summary>Additional information about the current fulfillment state.</summary>
        [JsonProperty("stateInfo")]
        public FulfillmentStateInfo StateInfo { get; set; }
        /// <summary>reason</summary>
        [JsonProperty("stateReason")]
        public string? StateReason { get; set; }
        /// <summary>Affected subscriptions</summary>
        [JsonProperty("subscriptionSummaries")]
        public List<SubscriptionSummary>? SubscriptionSummaries { get; set; }
        /// <summary>Unique identifier for the transaction.</summary>
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>affected user seasons</summary>
        [JsonProperty("userSeasonSummaries")]
        public List<UserSeasonSummary>? UserSeasonSummaries { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FulfillmentV2ResultState
    {
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "FULFILL_FAILED")]
        FULFILLFAILED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED
    }

    /// <summary>A DTO object for fulfillment v3 request API call.</summary>
    public class FulfillmentV3Request
    {
        /// <summary>items</summary>
        [JsonProperty("items")]
        public List<FulfillmentV2RequestItem>? Items { get; set; }
        /// <summary>transactionId</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
    }

    /// <summary>Full application metadata for a game, including genre, platform requirements, and store links.</summary>
    public class FullAppInfo
    {
        /// <summary>List of carousel media items displayed on the app's store page.</summary>
        [JsonProperty("carousel")]
        public List<Slide>? Carousel { get; set; }
        /// <summary>Name of the developer who created the application.</summary>
        [JsonProperty("developer")]
        public string? Developer { get; set; }
        /// <summary>URL of the official forum for the application.</summary>
        [JsonProperty("forumUrl")]
        public string? ForumUrl { get; set; }
        /// <summary>List of genres associated with the application.</summary>
        [JsonProperty("genres")]
        public List<FullAppInfoGenres>? Genres { get; set; }
        /// <summary>Unique identifier for the catalog item representing the application.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Localized app metadata keyed by language tag.</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, AppLocalization>? Localizations { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Minimum and recommended system requirements per platform.</summary>
        [JsonProperty("platformRequirements")]
        public Dictionary<string, List<Requirement>>? PlatformRequirements { get; set; }
        /// <summary>Supported platforms</summary>
        [JsonProperty("platforms")]
        public List<FullAppInfoPlatforms>? Platforms { get; set; }
        /// <summary>Supported player modes for the application.</summary>
        [JsonProperty("players")]
        public List<FullAppInfoPlayers>? Players { get; set; }
        /// <summary>Primary genre of the application. Valid values: Action, Adventure, Casual, FreeToPlay, Indie, MassivelyMultiplayer, RPG, Racing, Simulation, Sports, Strategy.</summary>
        [JsonProperty("primaryGenre")]
        public FullAppInfoPrimaryGenre? PrimaryGenre { get; set; }
        /// <summary>Name of the publisher for the application.</summary>
        [JsonProperty("publisher")]
        public string? Publisher { get; set; }
        /// <summary>Release date of the application. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("releaseDate")]
        public string? ReleaseDate { get; set; }
        /// <summary>URL of the official website for the application.</summary>
        [JsonProperty("websiteUrl")]
        public string? WebsiteUrl { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullAppInfoGenres
    {
        [EnumMember(Value = "Action")]
        Action,
        [EnumMember(Value = "Adventure")]
        Adventure,
        [EnumMember(Value = "Casual")]
        Casual,
        [EnumMember(Value = "FreeToPlay")]
        FreeToPlay,
        [EnumMember(Value = "Indie")]
        Indie,
        [EnumMember(Value = "MassivelyMultiplayer")]
        MassivelyMultiplayer,
        [EnumMember(Value = "RPG")]
        RPG,
        [EnumMember(Value = "Racing")]
        Racing,
        [EnumMember(Value = "Simulation")]
        Simulation,
        [EnumMember(Value = "Sports")]
        Sports,
        [EnumMember(Value = "Strategy")]
        Strategy
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullAppInfoPlatforms
    {
        [EnumMember(Value = "Android")]
        Android,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Linux")]
        Linux,
        [EnumMember(Value = "MacOS")]
        MacOS,
        [EnumMember(Value = "Windows")]
        Windows
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullAppInfoPlayers
    {
        [EnumMember(Value = "Coop")]
        Coop,
        [EnumMember(Value = "CrossPlatformMulti")]
        CrossPlatformMulti,
        [EnumMember(Value = "LocalCoop")]
        LocalCoop,
        [EnumMember(Value = "MMO")]
        MMO,
        [EnumMember(Value = "Multi")]
        Multi,
        [EnumMember(Value = "Single")]
        Single
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullAppInfoPrimaryGenre
    {
        [EnumMember(Value = "Action")]
        Action,
        [EnumMember(Value = "Adventure")]
        Adventure,
        [EnumMember(Value = "Casual")]
        Casual,
        [EnumMember(Value = "FreeToPlay")]
        FreeToPlay,
        [EnumMember(Value = "Indie")]
        Indie,
        [EnumMember(Value = "MassivelyMultiplayer")]
        MassivelyMultiplayer,
        [EnumMember(Value = "RPG")]
        RPG,
        [EnumMember(Value = "Racing")]
        Racing,
        [EnumMember(Value = "Simulation")]
        Simulation,
        [EnumMember(Value = "Sports")]
        Sports,
        [EnumMember(Value = "Strategy")]
        Strategy
    }

    /// <summary>Full details of a store category, including its path, localized names, and hierarchy.</summary>
    public class FullCategoryInfo
    {
        /// <summary>Full path of this category in the store hierarchy.</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Category created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Category localization display name</summary>
        [JsonProperty("localizationDisplayNames")]
        public Dictionary<string, string> LocalizationDisplayNames { get; set; }
        /// <summary>Category namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Full path of the parent category in the store hierarchy.</summary>
        [JsonProperty("parentCategoryPath")]
        public string ParentCategoryPath { get; set; }
        /// <summary>Whether this is a root-level category with no parent.</summary>
        [JsonProperty("root")]
        public bool? Root { get; set; }
        /// <summary>Category updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Complete catalog item information including pricing, entitlement, localization, and configuration details.</summary>
    public class FullItemInfo
    {
        /// <summary>App id, required when itemType is APP</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>App type, required when itemType is APP</summary>
        [JsonProperty("appType")]
        public FullItemInfoAppType? AppType { get; set; }
        /// <summary>Unique identifier for the base application this item belongs to.</summary>
        [JsonProperty("baseAppId")]
        public string? BaseAppId { get; set; }
        /// <summary>Booth name to get tickets while it's item type is CODE</summary>
        [JsonProperty("boothName")]
        public string? BoothName { get; set; }
        /// <summary>IDs of the items this item is bound to.</summary>
        [JsonProperty("boundItemIds")]
        public List<string>? BoundItemIds { get; set; }
        /// <summary>Category path this item belongs to in the store hierarchy.</summary>
        [JsonProperty("categoryPath")]
        public string? CategoryPath { get; set; }
        /// <summary>Customized item clazz</summary>
        [JsonProperty("clazz")]
        public string? Clazz { get; set; }
        /// <summary>Timestamp when the item was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Sort order of the item in store listings.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Type of entitlement the user receives when purchasing the item. Valid values: CONSUMABLE, DURABLE.</summary>
        [JsonProperty("entitlementType")]
        public FullItemInfoEntitlementType EntitlementType { get; set; }
        /// <summary>Customized item properties</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>List of feature flags associated with the item.</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Whether it supported flexible pricing</summary>
        [JsonProperty("flexible")]
        public bool? Flexible { get; set; }
        /// <summary>List of images associated with the item.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Inventory configuration defining limits and tracking behavior for this item.</summary>
        [JsonProperty("inventoryConfig")]
        public InventoryConfig? InventoryConfig { get; set; }
        /// <summary>Unique identifier for the catalog item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Bundle item's item ids</summary>
        [JsonProperty("itemIds")]
        public List<string>? ItemIds { get; set; }
        /// <summary>ItemQty, the quantity of item in itemIds, default 1, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemQty")]
        public Dictionary<string, int>? ItemQty { get; set; }
        /// <summary>Type of catalog item. Valid values: APP, BUNDLE, CODE, COINS, EXTENSION, INGAMEITEM, LOOTBOX, MEDIA, OPTIONBOX, SEASON, SUBSCRIPTION.</summary>
        [JsonProperty("itemType")]
        public FullItemInfoItemType ItemType { get; set; }
        /// <summary>Whether can be visible in Store for public user</summary>
        [JsonProperty("listable")]
        public bool? Listable { get; set; }
        /// <summary>Localized item metadata keyed by language tag.</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Loot box configuration for this item.</summary>
        [JsonProperty("lootBoxConfig")]
        public LootBoxConfig? LootBoxConfig { get; set; }
        /// <summary>Max count, -1 means UNLIMITED, unset when itemType is CODE</summary>
        [JsonProperty("maxCount")]
        public int? MaxCount { get; set; }
        /// <summary>Max count per user, -1 means UNLIMITED</summary>
        [JsonProperty("maxCountPerUser")]
        public int? MaxCountPerUser { get; set; }
        /// <summary>Display name of the item.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Option box configuration for this item.</summary>
        [JsonProperty("optionBoxConfig")]
        public OptionBoxConfig? OptionBoxConfig { get; set; }
        /// <summary>Whether the item is available for purchase.</summary>
        [JsonProperty("purchasable")]
        public bool? Purchasable { get; set; }
        /// <summary>Conditions that must be met before a user can purchase the item.</summary>
        [JsonProperty("purchaseCondition")]
        public PurchaseCondition? PurchaseCondition { get; set; }
        /// <summary>Recurrence settings for subscription items.</summary>
        [JsonProperty("recurring")]
        public Recurring? Recurring { get; set; }
        /// <summary>Pricing and availability data by region.</summary>
        [JsonProperty("regionData")]
        public Dictionary<string, List<RegionDataItem>> RegionData { get; set; }
        /// <summary>Sale configuration for discounted pricing.</summary>
        [JsonProperty("saleConfig")]
        public SaleConfig? SaleConfig { get; set; }
        /// <summary>Season type, required while itemType is SEASON</summary>
        [JsonProperty("seasonType")]
        public FullItemInfoSeasonType? SeasonType { get; set; }
        /// <summary>Whether the item is available for purchase only through store sections.</summary>
        [JsonProperty("sectionExclusive")]
        public bool? SectionExclusive { get; set; }
        /// <summary>Whether the user can sell this item back.</summary>
        [JsonProperty("sellable")]
        public bool? Sellable { get; set; }
        /// <summary>Stock-keeping unit identifier for the item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Whether stack the CONSUMABLE entitlement</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Publication status of the item. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("status")]
        public FullItemInfoStatus Status { get; set; }
        /// <summary>List of tags associated with the item.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>The target currency code of coin Item</summary>
        [JsonProperty("targetCurrencyCode")]
        public string? TargetCurrencyCode { get; set; }
        /// <summary>[Going to deprecate]Target item id if this item is mapping from game namespace</summary>
        [JsonProperty("targetItemId")]
        public string? TargetItemId { get; set; }
        /// <summary>The target namespace of a cross namespace item</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>URL of the item's thumbnail image.</summary>
        [JsonProperty("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }
        /// <summary>Timestamp when the item was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Item use count, required when entitlement type is consumable or itemType is COINS</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullItemInfoAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullItemInfoEntitlementType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullItemInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullItemInfoSeasonType
    {
        [EnumMember(Value = "PASS")]
        PASS,
        [EnumMember(Value = "TIER")]
        TIER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullItemInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Paged result containing full item information.</summary>
    public class FullItemPagingResult
    {
        /// <summary>List of full item records.</summary>
        [JsonProperty("data")]
        public List<FullItemInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
        /// <summary>Total number of items matching the query.</summary>
        [JsonProperty("total")]
        public long? Total { get; set; }
    }

    /// <summary>Paged list of full item records.</summary>
    public class FullItemPagingSlicedResult
    {
        /// <summary>List of full item records.</summary>
        [JsonProperty("data")]
        public List<FullItemInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Full details of a store section, including rotation configuration, items, and display settings.</summary>
    public class FullSectionInfo
    {
        /// <summary>Whether the section is currently active.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>View created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Sort order of the section in the view.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Date when the section becomes inactive. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Section extension</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Fixed-period rotation configuration. Required when rotationType is FIXED_PERIOD.</summary>
        [JsonProperty("fixedPeriodRotationConfig")]
        public FixedPeriodRotationConfig? FixedPeriodRotationConfig { get; set; }
        /// <summary>Section item namings</summary>
        [JsonProperty("itemNamings")]
        public List<ItemNaming>? ItemNamings { get; set; }
        /// <summary>Section items</summary>
        [JsonProperty("items")]
        public List<SectionItem>? Items { get; set; }
        /// <summary>Localization, key language, value localization content</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Display name of the section.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Rotation type, default is NONE</summary>
        [JsonProperty("rotationType")]
        public FullSectionInfoRotationType? RotationType { get; set; }
        /// <summary>Unique identifier for the section.</summary>
        [JsonProperty("sectionId")]
        public string SectionId { get; set; }
        /// <summary>Date when the section becomes active. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startDate")]
        public string StartDate { get; set; }
        /// <summary>View updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier for the view this section belongs to.</summary>
        [JsonProperty("viewId")]
        public string? ViewId { get; set; }
        /// <summary>Display name of the view this section belongs to.</summary>
        [JsonProperty("viewName")]
        public string? ViewName { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum FullSectionInfoRotationType
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "FIXED_PERIOD")]
        FIXEDPERIOD,
        [EnumMember(Value = "NONE")]
        NONE
    }

    /// <summary>Full details of a store view, including display order and localized names.</summary>
    public class FullViewInfo
    {
        /// <summary>View created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Sort order of the view in the store.</summary>
        [JsonProperty("displayOrder")]
        public int DisplayOrder { get; set; }
        /// <summary>Localization, key language, value localization content</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>View name</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>View namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>View updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier for the view.</summary>
        [JsonProperty("viewId")]
        public string ViewId { get; set; }
    }

    /// <summary>Google IAP configuration for a namespace, including service account and notification settings.</summary>
    public class GoogleIAPConfigInfo
    {
        /// <summary>Name of the Google Cloud application used for IAP.</summary>
        [JsonProperty("applicationName")]
        public string? ApplicationName { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Expected audience claim in the notification JWT token. When empty, the system skips audience validation.</summary>
        [JsonProperty("notificationTokenAudience")]
        public string? NotificationTokenAudience { get; set; }
        /// <summary>Expected email claim in the notification JWT token. When empty, the system skips email validation.</summary>
        [JsonProperty("notificationTokenEmail")]
        public string? NotificationTokenEmail { get; set; }
        /// <summary>Filename of the P12 service account key file.</summary>
        [JsonProperty("p12FileName")]
        public string? P12FileName { get; set; }
        /// <summary>Android package name of the application.</summary>
        [JsonProperty("packageName")]
        public string? PackageName { get; set; }
        /// <summary>Google Cloud service account ID used for IAP verification.</summary>
        [JsonProperty("serviceAccountId")]
        public string? ServiceAccountId { get; set; }
    }

    /// <summary>Request to configure Google IAP integration with service account and notification settings.</summary>
    public class GoogleIAPConfigRequest
    {
        /// <summary>Name of the Google Cloud application used for IAP.</summary>
        [JsonProperty("applicationName")]
        public string ApplicationName { get; set; }
        /// <summary>Expected audience claim in the notification JWT token. When empty, the system skips audience validation.</summary>
        [JsonProperty("notificationTokenAudience")]
        public string? NotificationTokenAudience { get; set; }
        /// <summary>Expected email claim in the notification JWT token. When empty, the system skips email validation.</summary>
        [JsonProperty("notificationTokenEmail")]
        public string? NotificationTokenEmail { get; set; }
        /// <summary>Android package name of the application.</summary>
        [JsonProperty("packageName")]
        public string PackageName { get; set; }
        /// <summary>Google Cloud service account ID used for IAP verification.</summary>
        [JsonProperty("serviceAccountId")]
        public string ServiceAccountId { get; set; }
    }

    /// <summary>Google Play IAP receipt for verifying and processing an in-app purchase.</summary>
    public class GoogleIAPReceipt
    {
        /// <summary>If invoke Google play's Acknowledge after sync &amp; fulfill item, default: false.</summary>
        [JsonProperty("autoAck")]
        public bool? AutoAck { get; set; }
        /// <summary>If invoke Google play's Consume after sync &amp; fulfill item, default: false.</summary>
        [JsonProperty("autoConsume")]
        public bool? AutoConsume { get; set; }
        /// <summary>Language tag for the receipt. Allowed formats: en, en-US.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>OrderId returned from google play</summary>
        [JsonProperty("orderId")]
        public string OrderId { get; set; }
        /// <summary>App package name</summary>
        [JsonProperty("packageName")]
        public string PackageName { get; set; }
        /// <summary>Product SKU as returned by Google Play. Required for in-app products; optional for subscriptions.</summary>
        [JsonProperty("productId")]
        public string? ProductId { get; set; }
        /// <summary>Purchase timestamp from Google Play. Required for in-app products; optional for subscriptions.</summary>
        [JsonProperty("purchaseTime")]
        public long? PurchaseTime { get; set; }
        /// <summary>Purchase token that Google Play returns after a successful transaction.</summary>
        [JsonProperty("purchaseToken")]
        public string PurchaseToken { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Is subscription product</summary>
        [JsonProperty("subscriptionPurchase")]
        public bool? SubscriptionPurchase { get; set; }
    }

    /// <summary>Result of resolving a Google Play receipt, indicating whether the system needs to consume the purchase.</summary>
    public class GoogleReceiptResolveResult
    {
        /// <summary>If client side need consume this receipt's product by invoke Google Billing client's consumeAsync</summary>
        [JsonProperty("needConsume")]
        public bool? NeedConsume { get; set; }
    }

    /// <summary>Request to grant additional days to an active subscription.</summary>
    public class GrantSubscriptionDaysRequest
    {
        /// <summary>Number of days to add to the subscription.</summary>
        [JsonProperty("grantDays")]
        public int GrantDays { get; set; }
        /// <summary>Grant reason</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
    }

    /// <summary>Connection details for a gRPC server, including address, connection type, and TLS configuration.</summary>
    public class GrpcServerInfo
    {
        /// <summary>Host and port address of the gRPC server.</summary>
        [JsonProperty("address")]
        public string? Address { get; set; }
        /// <summary>Connection security type. Valid values: INSECURE, TLS.</summary>
        [JsonProperty("connectionTypeEnum")]
        public GrpcServerInfoConnectionTypeEnum? ConnectionTypeEnum { get; set; }
        /// <summary>Current connection status of the gRPC server.</summary>
        [JsonProperty("status")]
        public string? Status { get; set; }
        [JsonProperty("tlsConfig")]
        public TLSConfig? TlsConfig { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum GrpcServerInfoConnectionTypeEnum
    {
        [EnumMember(Value = "INSECURE")]
        INSECURE,
        [EnumMember(Value = "TLS")]
        TLS
    }

    /// <summary>Category information with its position in the store hierarchy and nested child categories.</summary>
    public class HierarchicalCategoryInfo
    {
        /// <summary>Full path of this category in the store hierarchy.</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Child category list</summary>
        [JsonProperty("childCategories")]
        public List<HierarchicalCategoryInfo> ChildCategories { get; set; }
        /// <summary>Category created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Category display name</summary>
        [JsonProperty("displayName")]
        public string DisplayName { get; set; }
        /// <summary>Category namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Full path of the parent category in the store hierarchy.</summary>
        [JsonProperty("parentCategoryPath")]
        public string ParentCategoryPath { get; set; }
        /// <summary>Whether this is a root-level category with no parent.</summary>
        [JsonProperty("root")]
        public bool? Root { get; set; }
        /// <summary>Category updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Paged list of IAP clawback records.</summary>
    public class IAPClawbackPagingSlicedResult
    {
        /// <summary>List of IAP clawback records.</summary>
        [JsonProperty("data")]
        public List<ClawbackInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>History record of an IAP consumption request, including status and request details.</summary>
    public class IAPConsumeHistoryInfo
    {
        [JsonProperty("clientRequestParameter")]
        public ClientRequestParameter? ClientRequestParameter { get; set; }
        /// <summary>Items consumed in this IAP request.</summary>
        [JsonProperty("consumeItems")]
        public List<ConsumeItem>? ConsumeItems { get; set; }
        /// <summary>IAP platform type. Valid values: APPLE, EPICGAMES, GOOGLE, OCULUS, PLAYSTATION, STADIA, STEAM, TWITCH, XBOX.</summary>
        [JsonProperty("iapType")]
        public IAPConsumeHistoryInfoIapType? IapType { get; set; }
        /// <summary>Unique identifier for the consume history record.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Raw data sent to the IAP provider.</summary>
        [JsonProperty("requestBody")]
        public Dictionary<string, object>? RequestBody { get; set; }
        /// <summary>History of previous request attempts for this consume operation.</summary>
        [JsonProperty("requestHistories")]
        public List<RequestHistory>? RequestHistories { get; set; }
        /// <summary>URL of the IAP provider consume operation.</summary>
        [JsonProperty("requestUrl")]
        public string? RequestUrl { get; set; }
        /// <summary>Status of the consume request. Valid values: FAIL, PENDING, SUCCESS.</summary>
        [JsonProperty("status")]
        public IAPConsumeHistoryInfoStatus? Status { get; set; }
        /// <summary>AccelByte user ID</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPConsumeHistoryInfoIapType
    {
        [EnumMember(Value = "APPLE")]
        APPLE,
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "GOOGLE")]
        GOOGLE,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PLAYSTATION")]
        PLAYSTATION,
        [EnumMember(Value = "STADIA")]
        STADIA,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "TWITCH")]
        TWITCH,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPConsumeHistoryInfoStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "PENDING")]
        PENDING,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Paged list of IAP consume history records.</summary>
    public class IAPConsumeHistoryPagingSlicedResult
    {
        /// <summary>List of IAP consume history records.</summary>
        [JsonProperty("data")]
        public List<IAPConsumeHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>IAP item configuration entries keyed by platform.</summary>
    public class IAPItemConfigInfo
    {
        /// <summary>List of IAP item configuration entries.</summary>
        [JsonProperty("data")]
        public List<IAPItemEntry>? Data { get; set; }
    }

    /// <summary>Request to update IAP item configuration entries.</summary>
    public class IAPItemConfigUpdate
    {
        /// <summary>Updated list of IAP item configuration entries.</summary>
        [JsonProperty("data")]
        public List<IAPItemEntry>? Data { get; set; }
    }

    /// <summary>IAP item mapping entry associating an item with its platform product IDs.</summary>
    public class IAPItemEntry
    {
        /// <summary>Item id or sku</summary>
        [JsonProperty("itemIdentity")]
        public string? ItemIdentity { get; set; }
        /// <summary>Type of identifier used in itemIdentity. Valid values: ITEM_ID, ITEM_SKU.</summary>
        [JsonProperty("itemIdentityType")]
        public IAPItemEntryItemIdentityType? ItemIdentityType { get; set; }
        /// <summary>IAP Platform production ids related item id</summary>
        [JsonProperty("platformProductIdMap")]
        public Dictionary<string, string>? PlatformProductIdMap { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPItemEntryItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    /// <summary>Flat IAP item mapping entry associating an item with a single platform product ID.</summary>
    public class IAPItemFlatEntry
    {
        /// <summary>Item id or sku</summary>
        [JsonProperty("itemIdentity")]
        public string? ItemIdentity { get; set; }
        /// <summary>Type of identifier used in itemIdentity. Valid values: ITEM_ID, ITEM_SKU.</summary>
        [JsonProperty("itemIdentityType")]
        public IAPItemFlatEntryItemIdentityType? ItemIdentityType { get; set; }
        /// <summary>Iap platform</summary>
        [JsonProperty("platform")]
        public IAPItemFlatEntryPlatform? Platform { get; set; }
        /// <summary>IAP Platform production id related item id</summary>
        [JsonProperty("platformProductId")]
        public string? PlatformProductId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPItemFlatEntryItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPItemFlatEntryPlatform
    {
        [EnumMember(Value = "APPLE")]
        APPLE,
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "GOOGLE")]
        GOOGLE,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PLAYSTATION")]
        PLAYSTATION,
        [EnumMember(Value = "STADIA")]
        STADIA,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "TWITCH")]
        TWITCH,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    /// <summary>IAP item mapping configuration for a namespace.</summary>
    public class IAPItemMappingInfo
    {
        /// <summary>List of IAP item mapping entries.</summary>
        [JsonProperty("data")]
        public List<IAPItemFlatEntry>? Data { get; set; }
    }

    /// <summary>Detailed record of a consumed or revoked IAP order line item, including quantities and platform identifiers.</summary>
    public class IAPOrderConsumeDetailInfo
    {
        /// <summary>Unique identifier correlating this record to a fulfillment or revocation event.</summary>
        [JsonProperty("correlationId")]
        public string? CorrelationId { get; set; }
        /// <summary>The AGS IAP order number associated with this consumption detail.</summary>
        [JsonProperty("iapOrderNo")]
        public string? IapOrderNo { get; set; }
        /// <summary>Unique identifier for this consume detail record.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Unique identifier for the item involved in this IAP order.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>SKU of the item involved in this IAP order.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Unique identifier for the line item order associated with this detail.</summary>
        [JsonProperty("lineItemOrderId")]
        public string? LineItemOrderId { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Unique identifier for the parent IAP order.</summary>
        [JsonProperty("orderId")]
        public string? OrderId { get; set; }
        /// <summary>Third-party platform on which the user placed the IAP order.</summary>
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        /// <summary>Third-party product identifier for the purchased item.</summary>
        [JsonProperty("productId")]
        public string? ProductId { get; set; }
        /// <summary>Number of units consumed in this transaction.</summary>
        [JsonProperty("quantityConsumed")]
        public int? QuantityConsumed { get; set; }
        /// <summary>Number of units revoked in this transaction.</summary>
        [JsonProperty("quantityRevoked")]
        public int? QuantityRevoked { get; set; }
        /// <summary>Current processing status of this consume detail record.</summary>
        [JsonProperty("status")]
        public IAPOrderConsumeDetailInfoStatus? Status { get; set; }
        /// <summary>AccelByte user ID of the player who made the IAP order.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPOrderConsumeDetailInfoStatus
    {
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "RECONNECTED")]
        RECONNECTED,
        [EnumMember(Value = "REVOKED")]
        REVOKED
    }

    /// <summary>Summary of an IAP order, including pricing, platform, status, and fulfillment metadata.</summary>
    public class IAPOrderInfo
    {
        /// <summary>steam only: the steam app id that sold the order. Orders written before multiple app ids was enabled carry no app id and are returned empty: the configured default app id is mutable, so it is not evidence of which app sold an order in the past</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Timestamp when the IAP order was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Credit summary</summary>
        [JsonProperty("credits")]
        public List<CreditSummary>? Credits { get; set; }
        /// <summary>ISO 4217 currency code for the order price.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Entitlement summary</summary>
        [JsonProperty("entitlements")]
        public List<EntitlementSummary>? Entitlements { get; set; }
        /// <summary>Fulfill time if fulfilled</summary>
        [JsonProperty("fulfilledTime")]
        public string? FulfilledTime { get; set; }
        /// <summary>The AGS IAP order number.</summary>
        [JsonProperty("iapOrderNo")]
        public string IapOrderNo { get; set; }
        /// <summary>BCP 47 language tag for the locale in which the user placed the order.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Order price in the smallest unit of the currency (e.g. cents).</summary>
        [JsonProperty("price")]
        public double? Price { get; set; }
        /// <summary>Third-party product identifier for the purchased item.</summary>
        [JsonProperty("productId")]
        public string? ProductId { get; set; }
        /// <summary>Number of units purchased in this order.</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Raw receipt data returned by the platform store, used for verification.</summary>
        [JsonProperty("receiptData")]
        public string? ReceiptData { get; set; }
        /// <summary>Store region in which the user placed the order.</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Number of times the system has retried fulfillment for this order.</summary>
        [JsonProperty("retryCount")]
        public int? RetryCount { get; set; }
        /// <summary>Whether the user placed this order in a sandbox (test) environment.</summary>
        [JsonProperty("sandbox")]
        public bool? Sandbox { get; set; }
        /// <summary>Current processing status of the IAP order.</summary>
        [JsonProperty("status")]
        public IAPOrderInfoStatus Status { get; set; }
        /// <summary>Reason code explaining the current order status.</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Sync mode, only steam have this value currently.</summary>
        [JsonProperty("syncMode")]
        public IAPOrderInfoSyncMode? SyncMode { get; set; }
        /// <summary>Unique identifier for the payment transaction from the platform store.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>IAP type</summary>
        [JsonProperty("type")]
        public IAPOrderInfoType Type { get; set; }
        /// <summary>Timestamp when the IAP order was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID of the player who placed the order.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPOrderInfoStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "PARTIAL_REVOKED")]
        PARTIALREVOKED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED,
        [EnumMember(Value = "VERIFIED")]
        VERIFIED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPOrderInfoSyncMode
    {
        [EnumMember(Value = "INVENTORY")]
        INVENTORY,
        [EnumMember(Value = "TRANSACTION")]
        TRANSACTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPOrderInfoType
    {
        [EnumMember(Value = "APPLE")]
        APPLE,
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "GOOGLE")]
        GOOGLE,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PLAYSTATION")]
        PLAYSTATION,
        [EnumMember(Value = "STADIA")]
        STADIA,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "TWITCH")]
        TWITCH,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    /// <summary>Individual line item within an IAP order, including fulfillment state, platform, and third-party identifiers.</summary>
    public class IAPOrderLineItemInfo
    {
        /// <summary>The total cost of the item to the user excluding VAT (in cents).</summary>
        [JsonProperty("amount")]
        public long? Amount { get; set; }
        /// <summary>The AGS IAP order number.</summary>
        [JsonProperty("iapOrderNo")]
        public string? IapOrderNo { get; set; }
        /// <summary>The unique identifier for the order.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>The AGS item identifier for the order.</summary>
        [JsonProperty("itemIdentity")]
        public string? ItemIdentity { get; set; }
        /// <summary>The type of item identity used to identify this line item (e.g. SKU, product ID).</summary>
        [JsonProperty("itemIdentityType")]
        public IAPOrderLineItemInfoItemIdentityType? ItemIdentityType { get; set; }
        /// <summary>The outcome of the most recent fulfillment attempt.</summary>
        [JsonProperty("lastFulfillmentV2Result")]
        public FulfillmentV2Result? LastFulfillmentV2Result { get; set; }
        /// <summary>The outcome of the most recent fulfillment revocation attempt.</summary>
        [JsonProperty("lastRevokeFulfillmentV2Result")]
        public RevokeFulfillmentV2Result? LastRevokeFulfillmentV2Result { get; set; }
        /// <summary>The unique identifier for the item within the order, for steam, it's array index</summary>
        [JsonProperty("lineItemId")]
        public string? LineItemId { get; set; }
        /// <summary>The namespace representing the AGS namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>The platform on which the user placed the order.</summary>
        [JsonProperty("platform")]
        public IAPOrderLineItemInfoPlatform? Platform { get; set; }
        /// <summary>The quantity of the item ordered.</summary>
        [JsonProperty("qty")]
        public long? Qty { get; set; }
        /// <summary>Whether the user placed this order in a sandbox (test) environment.</summary>
        [JsonProperty("sandbox")]
        public bool? Sandbox { get; set; }
        /// <summary>The status of the order.</summary>
        [JsonProperty("status")]
        public IAPOrderLineItemInfoStatus? Status { get; set; }
        /// <summary>A reason or explanation for the current status of the order.</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>The third-party item identifier related to the order.</summary>
        [JsonProperty("thirdPartyItemId")]
        public string? ThirdPartyItemId { get; set; }
        /// <summary>The third-party order identifier for this IAP transaction.</summary>
        [JsonProperty("thirdPartyOrderId")]
        public string? ThirdPartyOrderId { get; set; }
        /// <summary>The unique identifier of the AGS user.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        /// <summary>The VAT or tax amount (in cents).</summary>
        [JsonProperty("vat")]
        public long? Vat { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPOrderLineItemInfoItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPOrderLineItemInfoPlatform
    {
        [EnumMember(Value = "STEAM")]
        STEAM
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPOrderLineItemInfoStatus
    {
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "VERIFIED")]
        VERIFIED
    }

    /// <summary>Paginated list of IAP orders with total count and navigation data.</summary>
    public class IAPOrderPagingSlicedResult
    {
        /// <summary>List of IAP order records on this page.</summary>
        [JsonProperty("data")]
        public List<IAPOrderInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Abbreviated IAP order record with order number and current status.</summary>
    public class IAPOrderShortInfo
    {
        /// <summary>The AGS IAP order number.</summary>
        [JsonProperty("iapOrderNo")]
        public string? IapOrderNo { get; set; }
        /// <summary>Current processing status of the IAP order.</summary>
        [JsonProperty("status")]
        public IAPOrderShortInfoStatus? Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum IAPOrderShortInfoStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "PARTIAL_REVOKED")]
        PARTIALREVOKED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED,
        [EnumMember(Value = "VERIFIED")]
        VERIFIED
    }

    /// <summary>Image asset with dimensions and URL references for full-size and thumbnail variants.</summary>
    public class Image
    {
        /// <summary>Image for</summary>
        [JsonProperty("as")]
        public string? As { get; set; }
        /// <summary>Image caption</summary>
        [JsonProperty("caption")]
        public string? Caption { get; set; }
        /// <summary>Height of the image in pixels.</summary>
        [JsonProperty("height")]
        public int Height { get; set; }
        /// <summary>URL of the full-size image.</summary>
        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }
        /// <summary>URL of the thumbnail (small) variant of this image.</summary>
        [JsonProperty("smallImageUrl")]
        public string SmallImageUrl { get; set; }
        /// <summary>Width of the image in pixels.</summary>
        [JsonProperty("width")]
        public int Width { get; set; }
    }

    /// <summary>Error detail from a store import operation, including the error code, message, and substitution variables.</summary>
    public class ImportErrorDetails
    {
        /// <summary>Numeric error code identifying the import failure reason.</summary>
        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }
        /// <summary>Error field, exists if constraint violated exception</summary>
        [JsonProperty("errorField")]
        public string? ErrorField { get; set; }
        /// <summary>Human-readable message describing the import failure.</summary>
        [JsonProperty("errorMessage")]
        public string? ErrorMessage { get; set; }
        /// <summary>Error value, exists if constraint violated exception</summary>
        [JsonProperty("errorValue")]
        public string? ErrorValue { get; set; }
        /// <summary>Key-value pairs used to substitute placeholders in the error message template.</summary>
        [JsonProperty("messageVariables")]
        public Dictionary<string, string>? MessageVariables { get; set; }
    }

    /// <summary>App item reference within a store import operation.</summary>
    public class ImportStoreAppInfo
    {
        /// <summary>Unique identifier for the app item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
    }

    /// <summary>Category reference within a store import operation, including its path in the category hierarchy.</summary>
    public class ImportStoreCategoryInfo
    {
        /// <summary>Unique identifier for this store category.</summary>
        [JsonProperty("categoryId")]
        public string? CategoryId { get; set; }
        /// <summary>Full path of this category in the store hierarchy (e.g. /weapons/rifles).</summary>
        [JsonProperty("categoryPath")]
        public string? CategoryPath { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
    }

    /// <summary>Collection of import errors grouped by store entity type (app, category, item, section, view).</summary>
    public class ImportStoreError
    {
        /// <summary>Import errors relating to app items.</summary>
        [JsonProperty("app")]
        public ImportStoreAppInfo? App { get; set; }
        /// <summary>Import errors relating to categories.</summary>
        [JsonProperty("category")]
        public ImportStoreCategoryInfo? Category { get; set; }
        /// <summary>Top-level import errors not specific to a single entity type.</summary>
        [JsonProperty("errors")]
        public List<ImportErrorDetails>? Errors { get; set; }
        /// <summary>Import errors relating to store items.</summary>
        [JsonProperty("item")]
        public ImportStoreItemInfo? Item { get; set; }
        /// <summary>Import errors relating to store sections.</summary>
        [JsonProperty("section")]
        public ImportStoreSectionInfo? Section { get; set; }
        /// <summary>Type of import store error.</summary>
        [JsonProperty("type")]
        public ImportStoreErrorType? Type { get; set; }
        /// <summary>Import errors relating to store views.</summary>
        [JsonProperty("view")]
        public ImportStoreViewInfo? View { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ImportStoreErrorType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CATEGORY")]
        CATEGORY,
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "SECTION")]
        SECTION,
        [EnumMember(Value = "STORE")]
        STORE,
        [EnumMember(Value = "VIEW")]
        VIEW
    }

    /// <summary>Record of a single store import operation, including format, timestamp, and target store.</summary>
    public class ImportStoreHistoryInfo
    {
        /// <summary>Timestamp when the import was performed. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>A list of errors if failed</summary>
        [JsonProperty("errors")]
        public List<ImportStoreError>? Errors { get; set; }
        /// <summary>History id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>File format used for the import (e.g. JSON, CSV).</summary>
        [JsonProperty("importFileFormat")]
        public ImportStoreHistoryInfoImportFileFormat ImportFileFormat { get; set; }
        /// <summary>Who create this history</summary>
        [JsonProperty("initiatedBy")]
        public string InitiatedBy { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Optional note</summary>
        [JsonProperty("note")]
        public string? Note { get; set; }
        /// <summary>Unique identifier for the destination store.</summary>
        [JsonProperty("storeId")]
        public string StoreId { get; set; }
        /// <summary>Whether the request is success</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ImportStoreHistoryInfoImportFileFormat
    {
        [EnumMember(Value = "CSV")]
        CSV,
        [EnumMember(Value = "JSON")]
        JSON
    }

    /// <summary>Paginated list of store import history records.</summary>
    public class ImportStoreHistoryPagingResult
    {
        /// <summary>List of import history records on this page.</summary>
        [JsonProperty("data")]
        public List<ImportStoreHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
        /// <summary>Total number of import history records matching the query.</summary>
        [JsonProperty("total")]
        public long? Total { get; set; }
    }

    /// <summary>Store item reference within an import operation, including type, category, and localization data.</summary>
    public class ImportStoreItemInfo
    {
        /// <summary>Store category path this item belongs to (e.g. /weapons/rifles).</summary>
        [JsonProperty("categoryPath")]
        public string? CategoryPath { get; set; }
        /// <summary>Unique identifier for this store item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Type of store item (e.g. APP, COINS, INGAMEITEM, BUNDLE, CODE, SUBSCRIPTION).</summary>
        [JsonProperty("itemType")]
        public ImportStoreItemInfoItemType ItemType { get; set; }
        /// <summary>Localized display data for this item, keyed by BCP 47 language tag.</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization>? Localizations { get; set; }
        /// <summary>Display name of the store item.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Stock-keeping unit identifier for this item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ImportStoreItemInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    /// <summary>Result of a store import operation, including the imported store info and any errors encountered.</summary>
    public class ImportStoreResult
    {
        /// <summary>Errors encountered during the import, grouped by entity type.</summary>
        [JsonProperty("errors")]
        public List<ImportStoreError>? Errors { get; set; }
        /// <summary>Summary of the imported store.</summary>
        [JsonProperty("storeInfo")]
        public StoreInfo? StoreInfo { get; set; }
        /// <summary>Import result</summary>
        [JsonProperty("success")]
        public bool? Success { get; set; }
    }

    /// <summary>Store section reference within an import operation.</summary>
    public class ImportStoreSectionInfo
    {
        /// <summary>Display name of the store section.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Unique identifier for this store section.</summary>
        [JsonProperty("sectionId")]
        public string? SectionId { get; set; }
    }

    /// <summary>Store view reference within an import operation.</summary>
    public class ImportStoreViewInfo
    {
        /// <summary>Display name of the store view.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Unique identifier for this store view.</summary>
        [JsonProperty("viewId")]
        public string? ViewId { get; set; }
    }

    /// <summary>Mapping from a platform in-game item to an AGS store item in a target namespace.</summary>
    public class InGameItemSync
    {
        /// <summary>The new category path for the synced item, A path separated by "/", will not show in store if it set to blank</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>[Going to deprecate] Item id in game namespace</summary>
        [JsonProperty("targetItemId")]
        public string TargetItemId { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("targetNamespace")]
        public string TargetNamespace { get; set; }
    }

    /// <summary>Inventory configuration for a store item, including slot usage and custom attribute schemas.</summary>
    public class InventoryConfig
    {
        /// <summary>Custom additional attributes for this item. Definitions are managed at the namespace level.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Server-side custom additional attributes for this item. Definitions are managed at the namespace level.</summary>
        [JsonProperty("serverCustomAttributes")]
        public Dictionary<string, object>? ServerCustomAttributes { get; set; }
        /// <summary>Number of inventory slots this item occupies.</summary>
        [JsonProperty("slotUsed")]
        public int? SlotUsed { get; set; }
    }

    /// <summary>Invoice totals for a single currency, including sales volume, subtotal, total price, and tax.</summary>
    public class InvoiceCurrencySummary
    {
        /// <summary>Currency details for this invoice summary.</summary>
        [JsonProperty("currency")]
        public CurrencySummary Currency { get; set; }
        /// <summary>Total number of units sold in this currency.</summary>
        [JsonProperty("salesVolume")]
        public long SalesVolume { get; set; }
        /// <summary>Subtotal price before tax in this currency, in the smallest currency unit.</summary>
        [JsonProperty("subtotalPrice")]
        public long SubtotalPrice { get; set; }
        /// <summary>Total price including tax in this currency, in the smallest currency unit.</summary>
        [JsonProperty("totalPrice")]
        public long TotalPrice { get; set; }
        /// <summary>Total tax amount in this currency, in the smallest currency unit.</summary>
        [JsonProperty("totalTax")]
        public long TotalTax { get; set; }
    }

    /// <summary>Aggregated invoice summary across all currencies, including total sales volume.</summary>
    public class InvoiceSummary
    {
        /// <summary>Per-currency breakdown of invoice totals.</summary>
        [JsonProperty("invoiceCurrencySummary")]
        public List<InvoiceCurrencySummary> InvoiceCurrencySummary { get; set; }
        /// <summary>Total number of units sold across all currencies.</summary>
        [JsonProperty("totalSalesVolume")]
        public long TotalSalesVolume { get; set; }
    }

    /// <summary>Request to grant an item to a user, specifying the quantity and associated order number.</summary>
    public class ItemAcquireRequest
    {
        /// <summary>Number of units to grant.</summary>
        [JsonProperty("count")]
        public int Count { get; set; }
        /// <summary>Order number associated with this item acquisition.</summary>
        [JsonProperty("orderNo")]
        public string OrderNo { get; set; }
    }

    /// <summary>Result of an item acquisition request, indicating success and the maximum allowed count.</summary>
    public class ItemAcquireResult
    {
        /// <summary>Maximum number of units the user may hold for this item, or -1 for unlimited.</summary>
        [JsonProperty("maxCount")]
        public int MaxCount { get; set; }
        /// <summary>Whether the acquisition succeeded.</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>A DTO object for creating item API call.</summary>
    public class ItemCreate
    {
        /// <summary>AppId, required if appType is present, alpha numeric, max length is 255</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Application type for APP items (e.g. GAME, SOFTWARE, DLC, DEMO).</summary>
        [JsonProperty("appType")]
        public ItemCreateAppType? AppType { get; set; }
        /// <summary>App ID of the parent game to link this item to.</summary>
        [JsonProperty("baseAppId")]
        public string? BaseAppId { get; set; }
        /// <summary>Booth name to get tickets while ItemType is CODE, Campaign or KeyGroup should located in targetNamespace if targetNamespace not null</summary>
        [JsonProperty("boothName")]
        public string? BoothName { get; set; }
        /// <summary>Category Path, A path separated by "/", will not show in store if it set to blank, max length is 255</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Customized item clazz</summary>
        [JsonProperty("clazz")]
        public string? Clazz { get; set; }
        /// <summary>Sort order for this item within its category. Lower values appear first.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Entitlement type the user receives when purchasing this item.</summary>
        [JsonProperty("entitlementType")]
        public ItemCreateEntitlementType EntitlementType { get; set; }
        /// <summary>Customized item properties</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Features, allowed characters from a-zA-Z0-9_:- and start/end in alphanumeric with length range from 1 to 127</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Whether flexible pricing applied, only applied if itemType is BUNDLE</summary>
        [JsonProperty("flexible")]
        public bool? Flexible { get; set; }
        /// <summary>Image assets associated with this item.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Inventory configuration for this item, including slot usage and custom attribute schemas.</summary>
        [JsonProperty("inventoryConfig")]
        public InventoryConfig? InventoryConfig { get; set; }
        /// <summary>Item ID (optional). UUID V4 without hyphen format</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>ItemIds, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemIds")]
        public List<string>? ItemIds { get; set; }
        /// <summary>ItemQty, the quantity of item in itemIds, default 1, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemQty")]
        public Dictionary<string, int>? ItemQty { get; set; }
        /// <summary>Type of store item (e.g. APP, COINS, INGAMEITEM, BUNDLE, CODE, SUBSCRIPTION).</summary>
        [JsonProperty("itemType")]
        public ItemCreateItemType ItemType { get; set; }
        /// <summary>Whether can be visible in Store for public user</summary>
        [JsonProperty("listable")]
        public bool? Listable { get; set; }
        /// <summary>Localization, key language, value localization content</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Loot box configuration. Required when item type is LOOTBOX; must be omitted otherwise.</summary>
        [JsonProperty("lootBoxConfig")]
        public LootBoxConfig? LootBoxConfig { get; set; }
        /// <summary>Max count, -1 means UNLIMITED, unset when itemType is CODE</summary>
        [JsonProperty("maxCount")]
        public int? MaxCount { get; set; }
        /// <summary>Max count per user, -1 means UNLIMITED</summary>
        [JsonProperty("maxCountPerUser")]
        public int? MaxCountPerUser { get; set; }
        /// <summary>Name, max length is 127</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Option box config, should be empty if item type is not "OPTIONBOX"</summary>
        [JsonProperty("optionBoxConfig")]
        public OptionBoxConfig? OptionBoxConfig { get; set; }
        /// <summary>Whether users can purchase this item in the store.</summary>
        [JsonProperty("purchasable")]
        public bool? Purchasable { get; set; }
        /// <summary>Recurring billing configuration for subscription items.</summary>
        [JsonProperty("recurring")]
        public Recurring? Recurring { get; set; }
        /// <summary>Region data map, key is region, value is region data list</summary>
        [JsonProperty("regionData")]
        public Dictionary<string, List<RegionDataItemDTO>> RegionData { get; set; }
        /// <summary>Sale configuration. Required when sellable is true.</summary>
        [JsonProperty("saleConfig")]
        public SaleConfig? SaleConfig { get; set; }
        /// <summary>Season pass type for season-related items (e.g. PASS, TIER).</summary>
        [JsonProperty("seasonType")]
        public ItemCreateSeasonType? SeasonType { get; set; }
        /// <summary>Whether this item is only available through store sections.</summary>
        [JsonProperty("sectionExclusive")]
        public bool? SectionExclusive { get; set; }
        /// <summary>Sellable, whether allow to sell back to store</summary>
        [JsonProperty("sellable")]
        public bool? Sellable { get; set; }
        /// <summary>Sku, allowed characters from a-zA-Z0-9_:- and start/end in alphanumeric, max length is 127</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Whether to stack the entitlement when entitlement type is "CONSUMABLE"</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Publication status of this item. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("status")]
        public ItemCreateStatus Status { get; set; }
        /// <summary>Tags, allowed characters from a-zA-Z0-9:_- with length range from 1 to 30, should start and end in upper/lowercase/number, an item has max 20 tags.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Target currency code, required if item type is "COINS"</summary>
        [JsonProperty("targetCurrencyCode")]
        public string? TargetCurrencyCode { get; set; }
        /// <summary>Target namespace, require when sell a game's item on the publisher namespace</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>URL of the thumbnail image for this item.</summary>
        [JsonProperty("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }
        /// <summary>Represent entitlement count when entitlement type is "CONSUMABLE", and represent coin count when itemType is "COINS"</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemCreateAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemCreateEntitlementType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemCreateItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemCreateSeasonType
    {
        [EnumMember(Value = "PASS")]
        PASS,
        [EnumMember(Value = "TIER")]
        TIER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemCreateStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Dependency references for a store item, linking it to other items it depends on.</summary>
    public class ItemDependency
    {
        /// <summary>List of item IDs this item depends on.</summary>
        [JsonProperty("references")]
        public List<FeatureReference>? References { get; set; }
    }

    /// <summary>Runtime data for a store item, including stock availability and per-user purchase limits.</summary>
    public class ItemDynamicDataInfo
    {
        /// <summary>The available count of this item, -1 means UNLIMITED, corresponding to maxCount</summary>
        [JsonProperty("availableCount")]
        public int AvailableCount { get; set; }
        /// <summary>Unique identifier for this store item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>The available count of this item for current user, -1 means UNLIMITED, corresponding to maxCountPerUser</summary>
        [JsonProperty("userAvailableCount")]
        public long UserAvailableCount { get; set; }
        /// <summary>Maximum number of times a user can purchase this item. -1 means unlimited.</summary>
        [JsonProperty("userPurchaseLimit")]
        public long UserPurchaseLimit { get; set; }
    }

    /// <summary>Identifies a store item by its internal ID and optional SKU, with publication status.</summary>
    public class ItemId
    {
        /// <summary>Unique identifier for the store item.</summary>
        [JsonProperty("itemId")]
        public string ItemIdValue { get; set; }
        /// <summary>Stock-keeping unit identifier for the store item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Publication status of the store item. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("status")]
        public ItemIdStatus? Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemIdStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Full details of a store item, including type, pricing, localization, images, and entitlement configuration.</summary>
    public class ItemInfo
    {
        /// <summary>App id, required when itemType is APP</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>App type, required when itemType is APP</summary>
        [JsonProperty("appType")]
        public ItemInfoAppType? AppType { get; set; }
        /// <summary>Unique identifier for the base application this item belongs to.</summary>
        [JsonProperty("baseAppId")]
        public string? BaseAppId { get; set; }
        /// <summary>Booth name to get tickets while it's item type is CODE</summary>
        [JsonProperty("boothName")]
        public string? BoothName { get; set; }
        /// <summary>IDs of items this item is bound to.</summary>
        [JsonProperty("boundItemIds")]
        public List<string>? BoundItemIds { get; set; }
        /// <summary>Store category path this item belongs to.</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Customized item clazz</summary>
        [JsonProperty("clazz")]
        public string? Clazz { get; set; }
        /// <summary>Timestamp when this item was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>description info</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Sort order for this item within its category. Lower values appear first.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Entitlement type the user receives when purchasing this item.</summary>
        [JsonProperty("entitlementType")]
        public ItemInfoEntitlementType EntitlementType { get; set; }
        /// <summary>Customized item properties</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Feature flags or tags associated with this item.</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Whether flexible pricing applied, only applied if itemType is BUNDLE</summary>
        [JsonProperty("flexible")]
        public bool? Flexible { get; set; }
        /// <summary>Whether this item is newly published and the user has not yet viewed it.</summary>
        [JsonProperty("fresh")]
        public bool? Fresh { get; set; }
        /// <summary>Image assets associated with this item.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Inventory configuration for this item, including slot usage and custom attribute schemas.</summary>
        [JsonProperty("inventoryConfig")]
        public InventoryConfig? InventoryConfig { get; set; }
        /// <summary>Unique identifier for this store item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>ItemIds, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemIds")]
        public List<string>? ItemIds { get; set; }
        /// <summary>ItemQty, the quantity of item in itemIds, default 1, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemQty")]
        public Dictionary<string, int>? ItemQty { get; set; }
        /// <summary>Type of store item (e.g. APP, COINS, INGAMEITEM, BUNDLE, CODE, SUBSCRIPTION).</summary>
        [JsonProperty("itemType")]
        public ItemInfoItemType ItemType { get; set; }
        /// <summary>BCP 47 language tag for the locale of this item's localized fields.</summary>
        [JsonProperty("language")]
        public string Language { get; set; }
        /// <summary>Whether can be visible in Store for public user</summary>
        [JsonProperty("listable")]
        public bool? Listable { get; set; }
        /// <summary>Locale-specific extension data for this item.</summary>
        [JsonProperty("localExt")]
        public Dictionary<string, object>? LocalExt { get; set; }
        /// <summary>Localized long description of the item.</summary>
        [JsonProperty("longDescription")]
        public string? LongDescription { get; set; }
        /// <summary>Loot box configuration for LOOTBOX items.</summary>
        [JsonProperty("lootBoxConfig")]
        public LootBoxConfig? LootBoxConfig { get; set; }
        /// <summary>Max count, -1 means UNLIMITED, unset when itemType is CODE</summary>
        [JsonProperty("maxCount")]
        public int? MaxCount { get; set; }
        /// <summary>Max count per user, -1 means UNLIMITED</summary>
        [JsonProperty("maxCountPerUser")]
        public int? MaxCountPerUser { get; set; }
        /// <summary>Display name of this item.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Option box configuration for OPTIONBOX items.</summary>
        [JsonProperty("optionBoxConfig")]
        public OptionBoxConfig? OptionBoxConfig { get; set; }
        /// <summary>Whether users can purchase this item in the store.</summary>
        [JsonProperty("purchasable")]
        public bool? Purchasable { get; set; }
        /// <summary>Conditions the buyer must satisfy before purchasing this item.</summary>
        [JsonProperty("purchaseCondition")]
        public PurchaseCondition? PurchaseCondition { get; set; }
        /// <summary>Recurring billing configuration for subscription items.</summary>
        [JsonProperty("recurring")]
        public Recurring? Recurring { get; set; }
        /// <summary>Store region this item is available in.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Region-specific pricing and availability data.</summary>
        [JsonProperty("regionData")]
        public List<RegionDataItem>? RegionData { get; set; }
        /// <summary>Sale configuration for discounted pricing.</summary>
        [JsonProperty("saleConfig")]
        public SaleConfig? SaleConfig { get; set; }
        /// <summary>Season type, required while itemType is SEASON</summary>
        [JsonProperty("seasonType")]
        public ItemInfoSeasonType? SeasonType { get; set; }
        /// <summary>Whether this item is only available through store sections.</summary>
        [JsonProperty("sectionExclusive")]
        public bool? SectionExclusive { get; set; }
        /// <summary>Whether allow to sell back to store</summary>
        [JsonProperty("sellable")]
        public bool? Sellable { get; set; }
        /// <summary>Stock-keeping unit identifier for this item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Whether stack the CONSUMABLE entitlement</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Publication status of this item. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("status")]
        public ItemInfoStatus Status { get; set; }
        /// <summary>Tags associated with this item for filtering and discovery.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Target currency code of coin item</summary>
        [JsonProperty("targetCurrencyCode")]
        public string? TargetCurrencyCode { get; set; }
        /// <summary>[Going to deprecate]Target item id if this item is mapping from game namespace.</summary>
        [JsonProperty("targetItemId")]
        public string? TargetItemId { get; set; }
        /// <summary>The target namespace of a cross namespace item</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>URL of the thumbnail image for this item.</summary>
        [JsonProperty("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }
        /// <summary>Localized title of the item.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>Timestamp when this item was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Item use count, required when entitlement type is consumable or itemType is COINS</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemInfoAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemInfoEntitlementType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemInfoSeasonType
    {
        [EnumMember(Value = "PASS")]
        PASS,
        [EnumMember(Value = "TIER")]
        TIER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Concise store item record with name, type, SKU, and category path, used for display and filtering.</summary>
    public class ItemNaming
    {
        /// <summary>Store category path this item belongs to.</summary>
        [JsonProperty("categoryPath")]
        public string? CategoryPath { get; set; }
        /// <summary>Unique identifier for this store item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Type of store item (e.g. APP, COINS, INGAMEITEM, BUNDLE).</summary>
        [JsonProperty("itemType")]
        public ItemNamingItemType ItemType { get; set; }
        /// <summary>Display name of the store item.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Season pass type for season-related items (e.g. PASS, TIER).</summary>
        [JsonProperty("seasonType")]
        public ItemNamingSeasonType? SeasonType { get; set; }
        /// <summary>Stock-keeping unit identifier for this item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Publication status of this item. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("status")]
        public ItemNamingStatus? Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemNamingItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemNamingSeasonType
    {
        [EnumMember(Value = "PASS")]
        PASS,
        [EnumMember(Value = "TIER")]
        TIER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemNamingStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Paginated list of store items with total count and navigation data.</summary>
    public class ItemPagingSlicedResult
    {
        /// <summary>List of store item records on this page.</summary>
        [JsonProperty("data")]
        public List<ItemInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Request to validate purchase conditions for one or more store items.</summary>
    public class ItemPurchaseConditionValidateRequest
    {
        /// <summary>List of item IDs to validate purchase conditions for.</summary>
        [JsonProperty("itemIds")]
        public List<string>? ItemIds { get; set; }
    }

    /// <summary>Validation result for a single item's purchase conditions, indicating whether the user may purchase it.</summary>
    public class ItemPurchaseConditionValidateResult
    {
        /// <summary>Unique identifier for the validated store item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Whether the user meets all purchase conditions for this item.</summary>
        [JsonProperty("purchasable")]
        public bool? Purchasable { get; set; }
        /// <summary>Stock-keeping unit identifier for the store item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>List of per-condition-group validation results. Each entry corresponds to the purchase condition group at the same index.</summary>
        [JsonProperty("validateDetails")]
        public List<ConditionGroupValidateResult>? ValidateDetails { get; set; }
    }

    /// <summary>Reference linking an entitlement or revocation record back to the store item and fulfillment source.</summary>
    public class ItemReference
    {
        /// <summary>Unique identifier for the code redemption that granted this item.</summary>
        [JsonProperty("codeRedemptionId")]
        public string? CodeRedemptionId { get; set; }
        /// <summary>Name of the fulfillment condition associated with this reference.</summary>
        [JsonProperty("conditionName")]
        public string? ConditionName { get; set; }
        /// <summary>Unique identifier for the DLC associated with this item reference.</summary>
        [JsonProperty("dlcId")]
        public string? DlcId { get; set; }
        /// <summary>Unique identifier for the store item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Third-party platform associated with this item reference.</summary>
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        /// <summary>Product identifier on the third-party platform for this item.</summary>
        [JsonProperty("platformProductId")]
        public string? PlatformProductId { get; set; }
        /// <summary>Unique identifier for this reference record.</summary>
        [JsonProperty("referenceId")]
        public string? ReferenceId { get; set; }
        /// <summary>Reward code the user redeemed to receive this item.</summary>
        [JsonProperty("rewardCode")]
        public string? RewardCode { get; set; }
        /// <summary>Unique identifier for the store this item belongs to.</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
    }

    /// <summary>Request to return a previously purchased item and reverse its fulfillment.</summary>
    public class ItemReturnRequest
    {
        /// <summary>Order number of the purchase to return.</summary>
        [JsonProperty("orderNo")]
        public string OrderNo { get; set; }
    }

    /// <summary>Record of an item revocation, including the revocation strategy, quantities, and per-fulfillment-type outcomes.</summary>
    public class ItemRevocation
    {
        /// <summary>Credit revocations performed as part of this item revocation.</summary>
        [JsonProperty("creditRevocations")]
        public List<CreditRevocation>? CreditRevocations { get; set; }
        /// <summary>Custom revocation action performed for this item.</summary>
        [JsonProperty("customRevocation")]
        public Dictionary<string, object>? CustomRevocation { get; set; }
        /// <summary>Origin of the entitlement to revoke.</summary>
        [JsonProperty("entitlementOrigin")]
        public ItemRevocationEntitlementOrigin? EntitlementOrigin { get; set; }
        /// <summary>Entitlement revocations performed as part of this item revocation.</summary>
        [JsonProperty("entitlementRevocations")]
        public List<EntitlementRevocation>? EntitlementRevocations { get; set; }
        /// <summary>Unique identifier for the revoked item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Inventory item revocations performed as part of this revocation.</summary>
        [JsonProperty("itemRevocations")]
        public List<ItemRevocation>? ItemRevocations { get; set; }
        /// <summary>SKU of the revoked item.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Type of the revoked item (e.g. COINS, INGAMEITEM, ENTITLEMENT).</summary>
        [JsonProperty("itemType")]
        public ItemRevocationItemType? ItemType { get; set; }
        /// <summary>Number of units revoked.</summary>
        [JsonProperty("quantity")]
        public long? Quantity { get; set; }
        /// <summary>Human-readable reason for the revocation.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Whether the system skipped the revocation.</summary>
        [JsonProperty("skipped")]
        public bool? Skipped { get; set; }
        /// <summary>Current status of this revocation record.</summary>
        [JsonProperty("status")]
        public ItemRevocationStatus? Status { get; set; }
        /// <summary>Revocation strategy applied (e.g. REVOKE_OR_REPORT, REVOKE_OR_CREDIT).</summary>
        [JsonProperty("strategy")]
        public string? Strategy { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemRevocationEntitlementOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemRevocationItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemRevocationStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Immutable snapshot of a store item at the time of purchase, capturing type, pricing, and entitlement configuration.</summary>
    public class ItemSnapshot
    {
        /// <summary>App id, required when itemType is APP</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>App type, required when itemType is APP</summary>
        [JsonProperty("appType")]
        public ItemSnapshotAppType? AppType { get; set; }
        /// <summary>Unique identifier for the base application this item belongs to.</summary>
        [JsonProperty("baseAppId")]
        public string? BaseAppId { get; set; }
        /// <summary>Booth name to get tickets while it's item type is CODE</summary>
        [JsonProperty("boothName")]
        public string? BoothName { get; set; }
        /// <summary>Timestamp when this item was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Entitlement type the user received when purchasing this item.</summary>
        [JsonProperty("entitlementType")]
        public ItemSnapshotEntitlementType EntitlementType { get; set; }
        /// <summary>Supported features</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Whether flexible pricing applied, only applied if itemType is BUNDLE</summary>
        [JsonProperty("flexible")]
        public bool? Flexible { get; set; }
        /// <summary>Inventory configuration for this item, including slot usage and custom attribute schemas.</summary>
        [JsonProperty("inventoryConfig")]
        public InventoryConfig? InventoryConfig { get; set; }
        /// <summary>Unique identifier for this store item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>ItemIds, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemIds")]
        public List<string>? ItemIds { get; set; }
        /// <summary>ItemQty, the quantity of item in itemIds, default 1, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemQty")]
        public Dictionary<string, int>? ItemQty { get; set; }
        /// <summary>Type of store item (e.g. APP, COINS, INGAMEITEM, BUNDLE, CODE, SUBSCRIPTION).</summary>
        [JsonProperty("itemType")]
        public ItemSnapshotItemType ItemType { get; set; }
        /// <summary>BCP 47 language tag for the locale of this snapshot's localized fields.</summary>
        [JsonProperty("language")]
        public string Language { get; set; }
        /// <summary>Whether can be visible in Store for public user</summary>
        [JsonProperty("listable")]
        public bool? Listable { get; set; }
        /// <summary>Loot box configuration for LOOTBOX items.</summary>
        [JsonProperty("lootBoxConfig")]
        public LootBoxConfig? LootBoxConfig { get; set; }
        /// <summary>Max count, -1 means UNLIMITED, unset when itemType is CODE</summary>
        [JsonProperty("maxCount")]
        public int? MaxCount { get; set; }
        /// <summary>Max count per user, -1 means UNLIMITED</summary>
        [JsonProperty("maxCountPerUser")]
        public int? MaxCountPerUser { get; set; }
        /// <summary>Display name of the item.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Item's namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Option box configuration for OPTIONBOX items.</summary>
        [JsonProperty("optionBoxConfig")]
        public OptionBoxConfig? OptionBoxConfig { get; set; }
        /// <summary>Whether this item was purchasable at the time of the snapshot.</summary>
        [JsonProperty("purchasable")]
        public bool? Purchasable { get; set; }
        /// <summary>Recurring billing configuration for subscription items.</summary>
        [JsonProperty("recurring")]
        public Recurring? Recurring { get; set; }
        /// <summary>Store region this item was available in.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Region-specific pricing and availability data at the time of the snapshot.</summary>
        [JsonProperty("regionDataItem")]
        public RegionDataItem? RegionDataItem { get; set; }
        /// <summary>Sale configuration for discounted pricing at the time of the snapshot.</summary>
        [JsonProperty("saleConfig")]
        public SaleConfig? SaleConfig { get; set; }
        /// <summary>Season type, required while itemType is SEASON</summary>
        [JsonProperty("seasonType")]
        public ItemSnapshotSeasonType? SeasonType { get; set; }
        /// <summary>Whether this item was only available through store sections at the time of purchase.</summary>
        [JsonProperty("sectionExclusive")]
        public bool? SectionExclusive { get; set; }
        /// <summary>Whether allow to sell back to store</summary>
        [JsonProperty("sellable")]
        public bool? Sellable { get; set; }
        /// <summary>Stock-keeping unit identifier for this item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Whether stack the CONSUMABLE entitlement</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Target currency code of coin item</summary>
        [JsonProperty("targetCurrencyCode")]
        public string? TargetCurrencyCode { get; set; }
        /// <summary>[Going to deprecate]Target item id of mapping from game namespace to publisher namespace</summary>
        [JsonProperty("targetItemId")]
        public string? TargetItemId { get; set; }
        /// <summary>The target namespace of a cross namespace item</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>URL of the thumbnail image for this item.</summary>
        [JsonProperty("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }
        /// <summary>Localized title of the item.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>Timestamp when this item was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>Item use count, required when entitlement type is consumable or itemType is COINS</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemSnapshotAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemSnapshotEntitlementType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemSnapshotItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemSnapshotSeasonType
    {
        [EnumMember(Value = "PASS")]
        PASS,
        [EnumMember(Value = "TIER")]
        TIER
    }

    /// <summary>A DTO object for creating item type config API call.</summary>
    public class ItemTypeConfigCreate
    {
        /// <summary>Customized item clazz</summary>
        [JsonProperty("clazz")]
        public string? Clazz { get; set; }
        /// <summary>Mock workflow while set true, default false</summary>
        [JsonProperty("dryRun")]
        public bool? DryRun { get; set; }
        /// <summary>Url to send the fulfillment notification</summary>
        [JsonProperty("fulfillmentUrl")]
        public string FulfillmentUrl { get; set; }
        /// <summary>Type of store item this configuration applies to (e.g. APP, COINS, INGAMEITEM, BUNDLE).</summary>
        [JsonProperty("itemType")]
        public ItemTypeConfigCreateItemType ItemType { get; set; }
        /// <summary>Url to check if the item is purchasable</summary>
        [JsonProperty("purchaseConditionUrl")]
        public string? PurchaseConditionUrl { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemTypeConfigCreateItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    /// <summary>Configuration record for a store item type, specifying fulfillment behavior.</summary>
    public class ItemTypeConfigInfo
    {
        /// <summary>Customized item clazz</summary>
        [JsonProperty("clazz")]
        public string? Clazz { get; set; }
        /// <summary>Created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Mock workflow while set true, default false</summary>
        [JsonProperty("dryRun")]
        public bool? DryRun { get; set; }
        /// <summary>Url to send the fulfillment notification</summary>
        [JsonProperty("fulfillmentUrl")]
        public string FulfillmentUrl { get; set; }
        /// <summary>Unique identifier for this item type configuration.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Type of store item this configuration applies to.</summary>
        [JsonProperty("itemType")]
        public ItemTypeConfigInfoItemType ItemType { get; set; }
        /// <summary>Url to check if the item is purchasable</summary>
        [JsonProperty("purchaseConditionUrl")]
        public string? PurchaseConditionUrl { get; set; }
        /// <summary>Updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemTypeConfigInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    /// <summary>A DTO object for updating item API call.</summary>
    public class ItemTypeConfigUpdate
    {
        /// <summary>Customized item clazz</summary>
        [JsonProperty("clazz")]
        public string? Clazz { get; set; }
        /// <summary>Mock workflow while set true, default false</summary>
        [JsonProperty("dryRun")]
        public bool? DryRun { get; set; }
        /// <summary>Url to send the fulfillment notification</summary>
        [JsonProperty("fulfillmentUrl")]
        public string FulfillmentUrl { get; set; }
        /// <summary>Url to check if the item is purchasable</summary>
        [JsonProperty("purchaseConditionUrl")]
        public string? PurchaseConditionUrl { get; set; }
    }

    /// <summary>A DTO object for updating item API call.</summary>
    public class ItemUpdate
    {
        /// <summary>AppId, required if appType is present, alpha numeric, max length is 255</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Application type for APP items (e.g. GAME, SOFTWARE, DLC, DEMO).</summary>
        [JsonProperty("appType")]
        public ItemUpdateAppType? AppType { get; set; }
        /// <summary>App ID of the parent game to link this item to.</summary>
        [JsonProperty("baseAppId")]
        public string? BaseAppId { get; set; }
        /// <summary>Booth name to get tickets while ItemType is CODE, Campaign or KeyGroup should located in targetNamespace if targetNamespace not null</summary>
        [JsonProperty("boothName")]
        public string? BoothName { get; set; }
        /// <summary>Category Path, A path separated by "/", will not show in store if it set to blank, max length is 255</summary>
        [JsonProperty("categoryPath")]
        public string? CategoryPath { get; set; }
        /// <summary>Customized item clazz</summary>
        [JsonProperty("clazz")]
        public string? Clazz { get; set; }
        /// <summary>Sort order for this item within its category. Lower values appear first.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Entitlement type the user receives when purchasing this item.</summary>
        [JsonProperty("entitlementType")]
        public ItemUpdateEntitlementType EntitlementType { get; set; }
        /// <summary>Customized item properties</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Features, allowed characters from a-zA-Z0-9_:- and start/end in alphanumeric with length range from 1 to 127</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Whether flexible pricing applied, only applied if itemType is BUNDLE</summary>
        [JsonProperty("flexible")]
        public bool? Flexible { get; set; }
        /// <summary>Image assets associated with this item.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Inventory configuration for this item, including slot usage and custom attribute schemas.</summary>
        [JsonProperty("inventoryConfig")]
        public InventoryConfig? InventoryConfig { get; set; }
        /// <summary>ItemIds, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemIds")]
        public List<string>? ItemIds { get; set; }
        /// <summary>ItemQty, the quantity of item in itemIds, default 1, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemQty")]
        public Dictionary<string, int>? ItemQty { get; set; }
        /// <summary>Type of store item (e.g. APP, COINS, INGAMEITEM, BUNDLE, CODE, SUBSCRIPTION).</summary>
        [JsonProperty("itemType")]
        public ItemUpdateItemType ItemType { get; set; }
        /// <summary>Whether can be visible in Store for public user</summary>
        [JsonProperty("listable")]
        public bool? Listable { get; set; }
        /// <summary>Localization, key language, value localization content</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization>? Localizations { get; set; }
        /// <summary>Loot box configuration. Required when item type is LOOTBOX; must be omitted otherwise.</summary>
        [JsonProperty("lootBoxConfig")]
        public LootBoxConfig? LootBoxConfig { get; set; }
        /// <summary>Maximum number of units a user may own. -1 means unlimited. The value cannot be lower than the previous limit when both are finite. Must be unset when itemType is CODE.</summary>
        [JsonProperty("maxCount")]
        public int? MaxCount { get; set; }
        /// <summary>Max count per user, -1 means UNLIMITED</summary>
        [JsonProperty("maxCountPerUser")]
        public int? MaxCountPerUser { get; set; }
        /// <summary>Display name of the item.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Option box config, should be empty if item type is not "OPTIONBOX"</summary>
        [JsonProperty("optionBoxConfig")]
        public OptionBoxConfig? OptionBoxConfig { get; set; }
        /// <summary>Whether users can purchase this item in the store.</summary>
        [JsonProperty("purchasable")]
        public bool? Purchasable { get; set; }
        /// <summary>Recurring billing configuration for subscription items.</summary>
        [JsonProperty("recurring")]
        public Recurring? Recurring { get; set; }
        /// <summary>Region data map, key is region, value is region data list</summary>
        [JsonProperty("regionData")]
        public Dictionary<string, List<RegionDataItemDTO>>? RegionData { get; set; }
        /// <summary>Sale configuration. Required when sellable is true.</summary>
        [JsonProperty("saleConfig")]
        public SaleConfig? SaleConfig { get; set; }
        /// <summary>Season pass type for season-related items (e.g. PASS, TIER).</summary>
        [JsonProperty("seasonType")]
        public ItemUpdateSeasonType? SeasonType { get; set; }
        /// <summary>Whether this item is only available through store sections.</summary>
        [JsonProperty("sectionExclusive")]
        public bool? SectionExclusive { get; set; }
        /// <summary>Sellable, whether allow to sell back to store</summary>
        [JsonProperty("sellable")]
        public bool? Sellable { get; set; }
        /// <summary>Sku, allowed characters from a-zA-Z0-9_:- and start/end in alphanumeric, max length is 127</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Whether to stack the entitlement when entitlement type is "CONSUMABLE"</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Publication status of this item. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("status")]
        public ItemUpdateStatus? Status { get; set; }
        /// <summary>Tags, allowed characters from a-zA-Z0-9:_- with length range from 1 to 30, should start and end in upper/lowercase/number, an item has max 20 tags.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Target currency code, required if item type is "COINS"</summary>
        [JsonProperty("targetCurrencyCode")]
        public string? TargetCurrencyCode { get; set; }
        /// <summary>Target namespace, require when sell a game's item on the publisher namespace</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>URL of the thumbnail image for this item.</summary>
        [JsonProperty("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }
        /// <summary>Represent entitlement count when entitlement type is "CONSUMABLE", and represent coin count when itemType is "COINS"</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemUpdateAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemUpdateEntitlementType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemUpdateItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemUpdateSeasonType
    {
        [EnumMember(Value = "PASS")]
        PASS,
        [EnumMember(Value = "TIER")]
        TIER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ItemUpdateStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>A DTO object for creating KeyGroup API call.</summary>
    public class KeyGroupCreate
    {
        /// <summary>The description of the KeyGroup, max length is 1024 characters</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>The name of the KeyGroup, a-z0-9_ 120 max length</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>The status of the KeyGroup, default ACTIVE</summary>
        [JsonProperty("status")]
        public KeyGroupCreateStatus? Status { get; set; }
        /// <summary>The tags of the KeyGroup</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum KeyGroupCreateStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Runtime statistics for a key group, including the number of keys sold.</summary>
    public class KeyGroupDynamicInfo
    {
        /// <summary>The available sale count, -1 means UNLIMITED</summary>
        [JsonProperty("availableSaleCount")]
        public int AvailableSaleCount { get; set; }
        /// <summary>The total quantity of this key group has</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>Total number of keys sold from this group.</summary>
        [JsonProperty("saleCount")]
        public int SaleCount { get; set; }
    }

    /// <summary>Key group record for managing batches of redemption keys, including status, tags, and sale booth assignment.</summary>
    public class KeyGroupInfo
    {
        /// <summary>Name of the sale booth to which this key group belongs.</summary>
        [JsonProperty("boothName")]
        public string BoothName { get; set; }
        /// <summary>Timestamp when this key group was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Unique identifier for this key group.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Display name of this key group.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Current status of this key group. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("status")]
        public KeyGroupInfoStatus Status { get; set; }
        /// <summary>Tags associated with this key group for filtering.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when this key group was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum KeyGroupInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Paginated list of key group records.</summary>
    public class KeyGroupPagingSlicedResult
    {
        /// <summary>List of key group records on this page.</summary>
        [JsonProperty("data")]
        public List<KeyGroupInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>A DTO object for creating KeyGroup API call.</summary>
    public class KeyGroupUpdate
    {
        /// <summary>The description of the KeyGroup, max length is 1024 characters</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>The name of the KeyGroup, a-z0-9_ 120 max length</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>The status of the KeyGroup</summary>
        [JsonProperty("status")]
        public KeyGroupUpdateStatus? Status { get; set; }
        /// <summary>The tags of the KeyGroup</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum KeyGroupUpdateStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Individual redemption key record with acquisition status and group membership.</summary>
    public class KeyInfo
    {
        /// <summary>Order No. that grant this key</summary>
        [JsonProperty("acquireOrderNo")]
        public string? AcquireOrderNo { get; set; }
        /// <summary>User Id who get this key</summary>
        [JsonProperty("acquireUserId")]
        public string? AcquireUserId { get; set; }
        /// <summary>Timestamp when this key was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Key id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Key upload file</summary>
        [JsonProperty("keyFile")]
        public string KeyFile { get; set; }
        /// <summary>Unique identifier for the key group this key belongs to.</summary>
        [JsonProperty("keyGroupId")]
        public string KeyGroupId { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Current status of this key. Valid values: ACQUIRED, ACTIVE.</summary>
        [JsonProperty("status")]
        public KeyInfoStatus Status { get; set; }
        /// <summary>Timestamp when this key was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Key value</summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum KeyInfoStatus
    {
        [EnumMember(Value = "ACQUIRED")]
        ACQUIRED,
        [EnumMember(Value = "ACTIVE")]
        ACTIVE
    }

    /// <summary>Paginated list of redemption key records.</summary>
    public class KeyPagingSliceResult
    {
        /// <summary>List of redemption key records on this page.</summary>
        [JsonProperty("data")]
        public List<KeyInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Summary of a store view for use in list responses, including display order.</summary>
    public class ListViewInfo
    {
        /// <summary>View created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Sort order for this view within the store. Lower values appear first.</summary>
        [JsonProperty("displayOrder")]
        public int DisplayOrder { get; set; }
        /// <summary>View name</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>View namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>View updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier for this store view.</summary>
        [JsonProperty("viewId")]
        public string ViewId { get; set; }
    }

    /// <summary>Localized text content for a store item, including title, short description, and long description.</summary>
    public class Localization
    {
        /// <summary>description info</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Locale-specific extension data for this item.</summary>
        [JsonProperty("localExt")]
        public Dictionary<string, object>? LocalExt { get; set; }
        /// <summary>Localized long description of the item.</summary>
        [JsonProperty("longDescription")]
        public string? LongDescription { get; set; }
        /// <summary>Localized title of the item.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Loot box configuration specifying rewards, roll odds, and the roll function.</summary>
    public class LootBoxConfig
    {
        /// <summary>Reward count, default is 1</summary>
        [JsonProperty("rewardCount")]
        public int? RewardCount { get; set; }
        /// <summary>List of possible reward outcomes for this loot box.</summary>
        [JsonProperty("rewards")]
        public List<LootBoxReward>? Rewards { get; set; }
        /// <summary>Roll function used to select rewards (e.g. DEFAULT, CUSTOM).</summary>
        [JsonProperty("rollFunction")]
        public LootBoxConfigRollFunction? RollFunction { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum LootBoxConfigRollFunction
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "DEFAULT")]
        DEFAULT
    }

    /// <summary>Plugin configuration for custom loot box roll behavior, specifying the extension type and backend.</summary>
    public class LootBoxPluginConfigInfo
    {
        /// <summary>App extension backend configuration for loot box rolls.</summary>
        [JsonProperty("appConfig")]
        public AppConfig? AppConfig { get; set; }
        /// <summary>Custom gRPC backend configuration for loot box rolls.</summary>
        [JsonProperty("customConfig")]
        public PublicCustomConfigInfo? CustomConfig { get; set; }
        /// <summary>Extension backend type for loot box rolls. Valid values: APP, CUSTOM.</summary>
        [JsonProperty("extendType")]
        public LootBoxPluginConfigInfoExtendType? ExtendType { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum LootBoxPluginConfigInfoExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>Loot box plugin configuration update, specifying the extension type and backend.</summary>
    public class LootBoxPluginConfigUpdate
    {
        /// <summary>App extension backend configuration for loot box rolls.</summary>
        [JsonProperty("appConfig")]
        public AppConfig? AppConfig { get; set; }
        /// <summary>Custom gRPC backend configuration for loot box rolls.</summary>
        [JsonProperty("customConfig")]
        public BaseCustomConfig? CustomConfig { get; set; }
        /// <summary>Extension backend type for loot box rolls. Valid values: APP, CUSTOM.</summary>
        [JsonProperty("extendType")]
        public LootBoxPluginConfigUpdateExtendType ExtendType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum LootBoxPluginConfigUpdateExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>Possible reward outcome for a loot box roll, with weighted odds and item contents.</summary>
    public class LootBoxReward
    {
        /// <summary>Reward items, if type is PROBABILITY_GROUP, will random get one of items in it, if type is REWARD, will grant all items to user when roll this reward</summary>
        [JsonProperty("lootBoxItems")]
        public List<BoxItem>? LootBoxItems { get; set; }
        /// <summary>Reward name</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Odds, automatic calculation based on weights.</summary>
        [JsonProperty("odds")]
        public double? Odds { get; set; }
        /// <summary>Reward type</summary>
        [JsonProperty("type")]
        public LootBoxRewardType? Type { get; set; }
        /// <summary>Reward weight</summary>
        [JsonProperty("weight")]
        public int? Weight { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum LootBoxRewardType
    {
        [EnumMember(Value = "PROBABILITY_GROUP")]
        PROBABILITYGROUP,
        [EnumMember(Value = "REWARD")]
        REWARD,
        [EnumMember(Value = "REWARD_GROUP")]
        REWARDGROUP
    }

    /// <summary>Mock IAP receipt for testing in-app purchase flows without a real platform transaction.</summary>
    public class MockIAPReceipt
    {
        /// <summary>Type of item identity used to identify the purchased product (e.g. SKU, ITEM_ID).</summary>
        [JsonProperty("itemIdentityType")]
        public MockIAPReceiptItemIdentityType? ItemIdentityType { get; set; }
        /// <summary>BCP 47 language tag, e.g. en, en-US. Follows RFC5646 and IETF language tag conventions.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Product identifier of the purchased item on the platform store.</summary>
        [JsonProperty("productId")]
        public string ProductId { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Unique identifier for this mock purchase transaction.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>The IAP type.</summary>
        [JsonProperty("type")]
        public MockIAPReceiptType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum MockIAPReceiptItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum MockIAPReceiptType
    {
        [EnumMember(Value = "APPLE")]
        APPLE,
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "GOOGLE")]
        GOOGLE,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PLAYSTATION")]
        PLAYSTATION,
        [EnumMember(Value = "STADIA")]
        STADIA,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "TWITCH")]
        TWITCH,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    /// <summary>Reference to a specific module and its associated items within a loot box or bundle configuration.</summary>
    public class ModuleReference
    {
        /// <summary>Name or identifier of the referenced module.</summary>
        [JsonProperty("module")]
        public ModuleReferenceModule? Module { get; set; }
        /// <summary>List of item references belonging to this module.</summary>
        [JsonProperty("references")]
        public List<ItemReference>? References { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModuleReferenceModule
    {
        [EnumMember(Value = "CAMPAIGN")]
        CAMPAIGN,
        [EnumMember(Value = "CHALLENGE_CONFIGURATIONS")]
        CHALLENGECONFIGURATIONS,
        [EnumMember(Value = "DLC_CONFIGURATION")]
        DLCCONFIGURATION,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "ITEM")]
        ITEM,
        [EnumMember(Value = "ITEM_MAPPING")]
        ITEMMAPPING,
        [EnumMember(Value = "REWARD_CONFIGURATION")]
        REWARDCONFIGURATION,
        [EnumMember(Value = "SEASON_PASS_CODE")]
        SEASONPASSCODE,
        [EnumMember(Value = "SEASON_PASS_REWARD")]
        SEASONPASSREWARD,
        [EnumMember(Value = "SEASON_PASS_TIER")]
        SEASONPASSTIER,
        [EnumMember(Value = "SECTION")]
        SECTION
    }

    /// <summary>A DTO object for updating Neon Pay config.</summary>
    public class NeonPayConfig
    {
        /// <summary>NeonPay API key used to authenticate payment requests.</summary>
        [JsonProperty("apiKey")]
        public string? ApiKey { get; set; }
        /// <summary>Secret key used to verify the authenticity of NeonPay webhook events.</summary>
        [JsonProperty("webhookSecretKey")]
        public string? WebhookSecretKey { get; set; }
    }

    public class NotificationPagingSlicedResult { }

    /// <summary>Result of processing an IAP payment notification, including status and any error details.</summary>
    public class NotificationProcessResult
    {
        /// <summary>Error or result code from processing this notification.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
        /// <summary>Custom parameters associated with this notification result.</summary>
        [JsonProperty("customParam")]
        public Dictionary<string, object>? CustomParam { get; set; }
        /// <summary>Severity level of the notification result.</summary>
        [JsonProperty("severity")]
        public int? Severity { get; set; }
        /// <summary>Processing status of this notification.</summary>
        [JsonProperty("status")]
        public NotificationProcessResultStatus? Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum NotificationProcessResultStatus
    {
        [EnumMember(Value = "ERROR")]
        ERROR,
        [EnumMember(Value = "IGNORED")]
        IGNORED,
        [EnumMember(Value = "PROCESSED")]
        PROCESSED,
        [EnumMember(Value = "WARN")]
        WARN
    }

    /// <summary>Oculus IAP configuration for a namespace, including the app ID and webhook verification token.</summary>
    public class OculusIAPConfigInfo
    {
        /// <summary>Oculus api app id</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Oculus api app secret</summary>
        [JsonProperty("appSecret")]
        public string? AppSecret { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Oculus webhook verify token</summary>
        [JsonProperty("webhookVerifyToken")]
        public string? WebhookVerifyToken { get; set; }
    }

    /// <summary>Request to configure Oculus IAP for a namespace, specifying the app ID and webhook verification token.</summary>
    public class OculusIAPConfigRequest
    {
        /// <summary>Oculus api app id, don't allow white space and *</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>Oculus api app secret, don't allow white space and *</summary>
        [JsonProperty("appSecret")]
        public string? AppSecret { get; set; }
        /// <summary>Oculus webhook verification token used to authenticate incoming webhook events.</summary>
        [JsonProperty("webhookVerifyToken")]
        public string? WebhookVerifyToken { get; set; }
    }

    /// <summary>Reconciliation result for an Oculus IAP purchase, including the AGS order status and platform SKU.</summary>
    public class OculusReconcileResult
    {
        /// <summary>Processing status of the AGS IAP order.</summary>
        [JsonProperty("iapOrderStatus")]
        public OculusReconcileResultIapOrderStatus? IapOrderStatus { get; set; }
        /// <summary>AGS item identity</summary>
        [JsonProperty("itemIdentity")]
        public string? ItemIdentity { get; set; }
        /// <summary>AGS item identity type</summary>
        [JsonProperty("itemIdentityType")]
        public OculusReconcileResultItemIdentityType? ItemIdentityType { get; set; }
        /// <summary>SKU of the reconciled Oculus store item.</summary>
        [JsonProperty("oculusItemSku")]
        public string? OculusItemSku { get; set; }
        /// <summary>AGS transaction id</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OculusReconcileResultIapOrderStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "PARTIAL_REVOKED")]
        PARTIALREVOKED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED,
        [EnumMember(Value = "VERIFIED")]
        VERIFIED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OculusReconcileResultItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    /// <summary>Request to synchronize Oculus subscription entitlements for a user.</summary>
    public class OculusSubscriptionSyncRequest
    {
        /// <summary>List of Meta Quest subscription SKUs to sync. Pass an empty list or null to sync all SKUs configured in AGS subscription settings.</summary>
        [JsonProperty("skus")]
        public List<string>? Skus { get; set; }
    }

    /// <summary>Asynchronous operation record with type, status, and an optional result reference.</summary>
    public class Operation
    {
        [JsonProperty("creditPayload")]
        public CreditPayload? CreditPayload { get; set; }
        [JsonProperty("debitPayload")]
        public DebitPayload? DebitPayload { get; set; }
        [JsonProperty("fulFillItemPayload")]
        public FulFillItemPayload? FulFillItemPayload { get; set; }
        /// <summary>Unique identifier for the operation result, once the operation completes.</summary>
        [JsonProperty("resultId")]
        public string? ResultId { get; set; }
        [JsonProperty("revokeEntitlementPayload")]
        public RevokeEntitlementPayload? RevokeEntitlementPayload { get; set; }
        /// <summary>Current status of this operation.</summary>
        [JsonProperty("status")]
        public OperationStatus? Status { get; set; }
        /// <summary>Reason code explaining the current operation status.</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Type of asynchronous operation.</summary>
        [JsonProperty("type")]
        public OperationType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OperationStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "SKIPPED")]
        SKIPPED,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OperationType
    {
        [EnumMember(Value = "CREDIT_WALLET")]
        CREDITWALLET,
        [EnumMember(Value = "DEBIT_WALLET")]
        DEBITWALLET,
        [EnumMember(Value = "FULFILL_ITEM")]
        FULFILLITEM,
        [EnumMember(Value = "REVOKE_ENTITLEMENT")]
        REVOKEENTITLEMENT
    }

    /// <summary>Represents a single operation request.</summary>
    public class OperationRequest
    {
        [JsonProperty("creditPayload")]
        public CreditPayload? CreditPayload { get; set; }
        [JsonProperty("debitPayload")]
        public DebitPayload? DebitPayload { get; set; }
        [JsonProperty("fulFillItemPayload")]
        public FulFillItemPayload? FulFillItemPayload { get; set; }
        [JsonProperty("revokeEntitlementPayload")]
        public RevokeEntitlementPayload? RevokeEntitlementPayload { get; set; }
        /// <summary>Type of asynchronous operation to perform.</summary>
        [JsonProperty("type")]
        public OperationRequestType? Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OperationRequestType
    {
        [EnumMember(Value = "CREDIT_WALLET")]
        CREDITWALLET,
        [EnumMember(Value = "DEBIT_WALLET")]
        DEBITWALLET,
        [EnumMember(Value = "FULFILL_ITEM")]
        FULFILLITEM,
        [EnumMember(Value = "REVOKE_ENTITLEMENT")]
        REVOKEENTITLEMENT
    }

    /// <summary>Option box configuration specifying the selectable items a user may choose from.</summary>
    public class OptionBoxConfig
    {
        /// <summary>Option box items</summary>
        [JsonProperty("boxItems")]
        public List<BoxItem>? BoxItems { get; set; }
    }

    /// <summary>Store order record with full pricing, payment, fulfillment, and status history.</summary>
    public class Order
    {
        /// <summary>Timestamp when the system reversed the chargeback. Format: ISO 8601.</summary>
        [JsonProperty("chargebackReversedTime")]
        public string? ChargebackReversedTime { get; set; }
        /// <summary>Timestamp of when the chargeback occurred. Format: ISO 8601.</summary>
        [JsonProperty("chargebackTime")]
        public string? ChargebackTime { get; set; }
        /// <summary>Whether the order was charged.</summary>
        [JsonProperty("charged")]
        public bool? Charged { get; set; }
        /// <summary>Timestamp when the order was charged. Format: ISO 8601.</summary>
        [JsonProperty("chargedTime")]
        public string? ChargedTime { get; set; }
        /// <summary>Unique identifier for the item used to count purchase limits.</summary>
        [JsonProperty("countItemId")]
        public string? CountItemId { get; set; }
        /// <summary>Namespace used for purchase limit counting.</summary>
        [JsonProperty("countNamespace")]
        public string? CountNamespace { get; set; }
        /// <summary>AccelByte user ID used for purchase limit counting.</summary>
        [JsonProperty("countUserId")]
        public string? CountUserId { get; set; }
        /// <summary>Timestamp when the order was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Time the user placed the order (same as createdAt). Format: ISO 8601.</summary>
        [JsonProperty("createdTime")]
        public string? CreatedTime { get; set; }
        [JsonProperty("creationOptions")]
        public OrderCreationOptions? CreationOptions { get; set; }
        [JsonProperty("currency")]
        public CurrencySummary? Currency { get; set; }
        /// <summary>Total deduction amount applied to this order, in the smallest currency unit.</summary>
        [JsonProperty("deduction")]
        public int? Deduction { get; set; }
        /// <summary>Breakdown of deductions applied to this order.</summary>
        [JsonProperty("deductionDetails")]
        public List<DeductionDetail>? DeductionDetails { get; set; }
        /// <summary>Price after applying discounts, in the smallest currency unit.</summary>
        [JsonProperty("discountedPrice")]
        public int? DiscountedPrice { get; set; }
        /// <summary>Timestamp after which this order expires if unpaid. Format: ISO 8601.</summary>
        [JsonProperty("expireTime")]
        public string? ExpireTime { get; set; }
        /// <summary>Extension data for this order.</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Final amount charged for this order after all discounts and deductions, in the smallest currency unit.</summary>
        [JsonProperty("finalPrice")]
        public int? FinalPrice { get; set; }
        /// <summary>Whether the system fulfilled this order at no charge.</summary>
        [JsonProperty("free")]
        public bool? Free { get; set; }
        /// <summary>Timestamp when the order was fulfilled. Format: ISO 8601.</summary>
        [JsonProperty("fulfilledTime")]
        public string? FulfilledTime { get; set; }
        [JsonProperty("fulfillmentTransactionId")]
        public string? FulfillmentTransactionId { get; set; }
        [JsonProperty("fulfillmentVersion")]
        public int? FulfillmentVersion { get; set; }
        /// <summary>Unique identifier for the purchased store item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        [JsonProperty("itemSnapshot")]
        public ItemSnapshot? ItemSnapshot { get; set; }
        /// <summary>BCP 47 language tag for the locale of this order.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Bundle item details included in this order.</summary>
        [JsonProperty("orderBundleItemInfos")]
        public List<OrderBundleItemInfo>? OrderBundleItemInfos { get; set; }
        /// <summary>Unique order number for this purchase.</summary>
        [JsonProperty("orderNo")]
        public string? OrderNo { get; set; }
        [JsonProperty("paymentData")]
        public PaymentData? PaymentData { get; set; }
        /// <summary>Payment method used for this order.</summary>
        [JsonProperty("paymentMethod")]
        public string? PaymentMethod { get; set; }
        /// <summary>Fee charged by the payment method, in the smallest currency unit.</summary>
        [JsonProperty("paymentMethodFee")]
        public int? PaymentMethodFee { get; set; }
        /// <summary>Order number on the payment provider's system.</summary>
        [JsonProperty("paymentOrderNo")]
        public string? PaymentOrderNo { get; set; }
        /// <summary>Payment provider used for this order.</summary>
        [JsonProperty("paymentProvider")]
        public OrderPaymentProvider? PaymentProvider { get; set; }
        /// <summary>Fee charged by the payment provider, in the smallest currency unit.</summary>
        [JsonProperty("paymentProviderFee")]
        public int? PaymentProviderFee { get; set; }
        /// <summary>Number of seconds remaining for the user to complete payment.</summary>
        [JsonProperty("paymentRemainSeconds")]
        public int? PaymentRemainSeconds { get; set; }
        /// <summary>URL of the payment station where the user completes payment.</summary>
        [JsonProperty("paymentStationUrl")]
        public string? PaymentStationUrl { get; set; }
        /// <summary>Original item price before discounts, in the smallest currency unit.</summary>
        [JsonProperty("price")]
        public int? Price { get; set; }
        /// <summary>Number of units purchased in this order.</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Timestamp when the order was refunded. Format: ISO 8601.</summary>
        [JsonProperty("refundedTime")]
        public string? RefundedTime { get; set; }
        /// <summary>Store region in which the user placed this order.</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>URL to redirect the user to after payment completes.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Record version number for optimistic concurrency control.</summary>
        [JsonProperty("rvn")]
        public int? Rvn { get; set; }
        /// <summary>Sales tax amount for this order, in the smallest currency unit.</summary>
        [JsonProperty("salesTax")]
        public int? SalesTax { get; set; }
        /// <summary>Whether the user placed this order in a sandbox (test) environment.</summary>
        [JsonProperty("sandbox")]
        public bool? Sandbox { get; set; }
        /// <summary>Current status of the order.</summary>
        [JsonProperty("status")]
        public OrderStatus? Status { get; set; }
        /// <summary>Reason code explaining the current order status.</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Subtotal before tax, in the smallest currency unit.</summary>
        [JsonProperty("subtotalPrice")]
        public int? SubtotalPrice { get; set; }
        /// <summary>Total tax amount for this order, in the smallest currency unit.</summary>
        [JsonProperty("tax")]
        public int? Tax { get; set; }
        /// <summary>Total price including tax, in the smallest currency unit.</summary>
        [JsonProperty("totalPrice")]
        public int? TotalPrice { get; set; }
        /// <summary>Total tax across all tax types, in the smallest currency unit.</summary>
        [JsonProperty("totalTax")]
        public int? TotalTax { get; set; }
        /// <summary>Timestamp when the order was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>AccelByte user ID of the buyer.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        /// <summary>VAT amount for this order, in the smallest currency unit.</summary>
        [JsonProperty("vat")]
        public int? Vat { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OrderPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OrderStatus
    {
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "FULFILL_FAILED")]
        FULFILLFAILED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED
    }

    /// <summary>Details of a bundle item included in an order, with quantity and purchase status.</summary>
    public class OrderBundleItemInfo
    {
        /// <summary>Current available discounted price per item</summary>
        [JsonProperty("discountedPrice")]
        public int DiscountedPrice { get; set; }
        /// <summary>Unique identifier for the bundle item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Display name of the bundle item.</summary>
        [JsonProperty("itemName")]
        public string ItemName { get; set; }
        /// <summary>SKU of the bundle item.</summary>
        [JsonProperty("itemSku")]
        public string ItemSku { get; set; }
        /// <summary>Current available price per item</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>Whether the order has fulfilled this bundle item.</summary>
        [JsonProperty("purchased")]
        public bool? Purchased { get; set; }
        /// <summary>Number of units of this bundle item included in the order.</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
    }

    /// <summary>Request to create a store order for a single item, including pricing, locale, and payment options.</summary>
    public class OrderCreate
    {
        /// <summary>Currency code, should match currency code in item region data</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>List of discount codes to apply. Between 1 and 10 codes. The system automatically merges duplicate codes.</summary>
        [JsonProperty("discountCodes")]
        public List<string>? DiscountCodes { get; set; }
        /// <summary>Discounted price of order, this should match (item_discounted_price * quantity) ifitem discounted price is available, otherwise it should equal to (item_price * quantity) if item is not flexible bundle, if item is flexible bundle, item discounted price should equal estimate discounted price.</summary>
        [JsonProperty("discountedPrice")]
        public int DiscountedPrice { get; set; }
        /// <summary>Extra field to store external order information</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Unique identifier for the item to purchase.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>BCP 47 language tag for the order locale, e.g. en, en-US. Follows RFC5646 and IETF conventions.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Price of order, should match (item_price * quantity) if item is not flexible bundle, should use flexible estimate price if item is flexible bundle</summary>
        [JsonProperty("price")]
        public int? Price { get; set; }
        /// <summary>Quantity of item, min is 1, and will default use 1 and ignore this quantity field if item is flexible bundle</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>URL to redirect the user to after real-money payment completes.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Section Id, required if order consists of section item</summary>
        [JsonProperty("sectionId")]
        public string? SectionId { get; set; }
    }

    /// <summary>A DTO object for order creation options</summary>
    public class OrderCreationOptions
    {
        /// <summary>Whether to skip price validation when creating this order.</summary>
        [JsonProperty("skipPriceValidation")]
        public bool? SkipPriceValidation { get; set; }
    }

    /// <summary>Request to preview the final price of a store order after applying discount codes.</summary>
    public class OrderDiscountPreviewRequest
    {
        /// <summary>Currency code, should match currency code in item region data</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>List of discount codes to preview. Between 1 and 10 codes. The system automatically merges duplicate codes.</summary>
        [JsonProperty("discountCodes")]
        public List<string>? DiscountCodes { get; set; }
        /// <summary>Discounted price of order, this should match (item_discounted_price * quantity) if" +         "item discounted price is available, otherwise it should equal to (item_price * quantity) if item is not flexible bundle, " +         "if item is flexible bundle, item discounted price should equal estimate discounted price.</summary>
        [JsonProperty("discountedPrice")]
        public int DiscountedPrice { get; set; }
        /// <summary>Unique identifier for the item to preview pricing for.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Price of order, should match (item_price * quantity) if item is not flexible bundle, should use flexible estimate price if item is flexible bundle</summary>
        [JsonProperty("price")]
        public int? Price { get; set; }
        /// <summary>Quantity of item, min is 1, and will default use 1 and ignore this quantity field if item is flexible bundle</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
    }

    /// <summary>Preview of the final order price after applying the specified discount codes.</summary>
    public class OrderDiscountPreviewResponse
    {
        /// <summary>Total deduction amount. The order final price equals the discounted price minus this value.</summary>
        [JsonProperty("deduction")]
        public int Deduction { get; set; }
        /// <summary>Deduction details, include every discount code actual deducted value</summary>
        [JsonProperty("deductionDetails")]
        public List<DeductionDetail>? DeductionDetails { get; set; }
        /// <summary>Discounted price of order.</summary>
        [JsonProperty("discountedPrice")]
        public int DiscountedPrice { get; set; }
        /// <summary>Final price after all discounts and deductions, in the smallest currency unit.</summary>
        [JsonProperty("finalPrice")]
        public int? FinalPrice { get; set; }
        /// <summary>Unique identifier for the store item in this preview.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Price of order, should match (item_price * quantity) if item is not flexible bundle, should use flexible estimate price if item is flexible bundle</summary>
        [JsonProperty("price")]
        public int? Price { get; set; }
        /// <summary>Quantity of item, min is 1, and will default use 1 and ignore this quantity field if item is flexible bundle</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
    }

    /// <summary>History record of an order status change or action.</summary>
    public class OrderHistoryInfo
    {
        /// <summary>The action of the order</summary>
        [JsonProperty("action")]
        public OrderHistoryInfoAction Action { get; set; }
        /// <summary>Timestamp when this history entry was recorded. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>The namespace of this order</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>The operator to this order</summary>
        [JsonProperty("operator")]
        public string Operator { get; set; }
        /// <summary>Order number this history entry belongs to.</summary>
        [JsonProperty("orderNo")]
        public string OrderNo { get; set; }
        /// <summary>The reason of this operation</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Timestamp when this history entry was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>The owner of the order</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OrderHistoryInfoAction
    {
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CLOSE")]
        CLOSE,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "FULFILL_FAILED")]
        FULFILLFAILED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED,
        [EnumMember(Value = "SET_STATUS")]
        SETSTATUS
    }

    /// <summary>Order record with payment details, status tracking, and fulfillment information.</summary>
    public class OrderInfo
    {
        /// <summary>The time of the order chargeback reversed</summary>
        [JsonProperty("chargebackReversedTime")]
        public string? ChargebackReversedTime { get; set; }
        /// <summary>The time of the order chargeback</summary>
        [JsonProperty("chargebackTime")]
        public string? ChargebackTime { get; set; }
        /// <summary>The time of the order charged</summary>
        [JsonProperty("chargedTime")]
        public string? ChargedTime { get; set; }
        /// <summary>Timestamp when the order was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>The time of the order created</summary>
        [JsonProperty("createdTime")]
        public string? CreatedTime { get; set; }
        /// <summary>The creation options of this order</summary>
        [JsonProperty("creationOptions")]
        public OrderCreationOptions? CreationOptions { get; set; }
        /// <summary>Currency details for this order.</summary>
        [JsonProperty("currency")]
        public CurrencySummary Currency { get; set; }
        /// <summary>Total deduction amount; the order final price equals the discounted price minus this value.</summary>
        [JsonProperty("deduction")]
        public int Deduction { get; set; }
        /// <summary>Deduction details, include every discount code actual deducted value</summary>
        [JsonProperty("deductionDetails")]
        public List<DeductionDetail>? DeductionDetails { get; set; }
        /// <summary>Order discounted price</summary>
        [JsonProperty("discountedPrice")]
        public int DiscountedPrice { get; set; }
        /// <summary>Payment expire time</summary>
        [JsonProperty("expireTime")]
        public string? ExpireTime { get; set; }
        /// <summary>Extra field to store external order information</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>The time of the order fulfilled</summary>
        [JsonProperty("fulfilledTime")]
        public string? FulfilledTime { get; set; }
        /// <summary>Transaction ID used by V3 fulfillment and revocation</summary>
        [JsonProperty("fulfillmentTransactionId")]
        public string? FulfillmentTransactionId { get; set; }
        /// <summary>Fulfillment version. Missing or legacy versions use legacy revocation; 3 uses transactional V3 revocation.</summary>
        [JsonProperty("fulfillmentVersion")]
        public int? FulfillmentVersion { get; set; }
        /// <summary>Unique identifier for the item in this order.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Snapshot of the item details at the time the user placed the order.</summary>
        [JsonProperty("itemSnapshot")]
        public ItemSnapshot? ItemSnapshot { get; set; }
        /// <summary>Order created language</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Order namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Order information of flexible bundle item price details, include item owned info.</summary>
        [JsonProperty("orderBundleItemInfos")]
        public List<OrderBundleItemInfo>? OrderBundleItemInfos { get; set; }
        /// <summary>Unique order number identifying this transaction.</summary>
        [JsonProperty("orderNo")]
        public string OrderNo { get; set; }
        /// <summary>Payment method used for this order.</summary>
        [JsonProperty("paymentMethod")]
        public string? PaymentMethod { get; set; }
        /// <summary>Fee charged by the payment method.</summary>
        [JsonProperty("paymentMethodFee")]
        public int? PaymentMethodFee { get; set; }
        /// <summary>Order number assigned by the payment provider.</summary>
        [JsonProperty("paymentOrderNo")]
        public string? PaymentOrderNo { get; set; }
        /// <summary>Payment service provider used to process this order.</summary>
        [JsonProperty("paymentProvider")]
        public OrderInfoPaymentProvider? PaymentProvider { get; set; }
        /// <summary>Fee charged by the payment provider.</summary>
        [JsonProperty("paymentProviderFee")]
        public int? PaymentProviderFee { get; set; }
        /// <summary>Seconds remaining before the payment window expires.</summary>
        [JsonProperty("paymentRemainSeconds")]
        public int PaymentRemainSeconds { get; set; }
        /// <summary>URL of the payment station where the user completes payment.</summary>
        [JsonProperty("paymentStationUrl")]
        public string? PaymentStationUrl { get; set; }
        /// <summary>Order price</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>Order quantity</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
        /// <summary>The time of the order refunded</summary>
        [JsonProperty("refundedTime")]
        public string? RefundedTime { get; set; }
        /// <summary>Order created region</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Order sales tax</summary>
        [JsonProperty("salesTax")]
        public int? SalesTax { get; set; }
        /// <summary>Whether the user placed this order in sandbox mode.</summary>
        [JsonProperty("sandbox")]
        public bool Sandbox { get; set; }
        /// <summary>Order status</summary>
        [JsonProperty("status")]
        public OrderInfoStatus Status { get; set; }
        /// <summary>Order status reason</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Order subtotal before tax and fees.</summary>
        [JsonProperty("subtotalPrice")]
        public int? SubtotalPrice { get; set; }
        /// <summary>Order total tax</summary>
        [JsonProperty("tax")]
        public int? Tax { get; set; }
        /// <summary>Total price of the order including all fees and taxes.</summary>
        [JsonProperty("totalPrice")]
        public int? TotalPrice { get; set; }
        /// <summary>Total tax amount applied to this order.</summary>
        [JsonProperty("totalTax")]
        public int? TotalTax { get; set; }
        /// <summary>Timestamp when the order was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Order VAT</summary>
        [JsonProperty("vat")]
        public int? Vat { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OrderInfoPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OrderInfoStatus
    {
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "FULFILL_FAILED")]
        FULFILLFAILED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED
    }

    /// <summary>Paginated list of orders with total count.</summary>
    public class OrderPagingResult
    {
        /// <summary>List of order records on this page.</summary>
        [JsonProperty("data")]
        public List<OrderInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
        /// <summary>Total number of orders matching the query.</summary>
        [JsonProperty("total")]
        public long? Total { get; set; }
    }

    /// <summary>Cursor-paginated list of orders.</summary>
    public class OrderPagingSlicedResult
    {
        /// <summary>List of order records on this page.</summary>
        [JsonProperty("data")]
        public List<OrderInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Request details for creating an order refund.</summary>
    public class OrderRefundCreate
    {
        /// <summary>Order refund description</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
    }

    /// <summary>Aggregated statistics for orders, grouped by status.</summary>
    public class OrderStatistics
    {
        /// <summary>Order count per status.</summary>
        [JsonProperty("statusCount")]
        public Dictionary<string, long> StatusCount { get; set; }
        /// <summary>Total number of orders.</summary>
        [JsonProperty("total")]
        public long Total { get; set; }
    }

    /// <summary>Result of an order sync operation, including pagination state.</summary>
    public class OrderSyncResult
    {
        /// <summary>Pagination key for retrieving the next page of sync results.</summary>
        [JsonProperty("nextEvaluatedKey")]
        public string? NextEvaluatedKey { get; set; }
        /// <summary>List of orders returned in this sync result.</summary>
        [JsonProperty("orders")]
        public List<Order>? Orders { get; set; }
    }

    /// <summary>A DTO object for updating order API call.</summary>
    public class OrderUpdate
    {
        /// <summary>Updated order status.</summary>
        [JsonProperty("status")]
        public OrderUpdateStatus Status { get; set; }
        /// <summary>Update status reason</summary>
        [JsonProperty("statusReason")]
        public string StatusReason { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum OrderUpdateStatus
    {
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CLOSED")]
        CLOSED,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "FULFILL_FAILED")]
        FULFILLFAILED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED
    }

    /// <summary>Ownership record indicating whether a user owns a specific item.</summary>
    public class Ownership
    {
        /// <summary>Ownership</summary>
        [JsonProperty("owned")]
        public bool Owned { get; set; }
    }

    /// <summary>JWT token encoding a user's item ownership claims.</summary>
    public class OwnershipToken
    {
        /// <summary>JWT token containing ownership claims for the user's items.</summary>
        [JsonProperty("ownershipToken")]
        public string? OwnershipTokenValue { get; set; }
    }

    /// <summary>Cursor-based pagination links for navigating result pages.</summary>
    public class Paging
    {
        /// <summary>URL for the next page of results.</summary>
        [JsonProperty("next")]
        public string? Next { get; set; }
        /// <summary>URL for the previous page of results.</summary>
        [JsonProperty("previous")]
        public string? Previous { get; set; }
    }

    /// <summary>Stored payment account with masked details and provider type.</summary>
    public class PaymentAccount
    {
        /// <summary>Payment account id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Payment account name, generally mask credit card number</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Payment account type</summary>
        [JsonProperty("type")]
        public PaymentAccountType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentAccountType
    {
        [EnumMember(Value = "card")]
        Card,
        [EnumMember(Value = "paypal")]
        Paypal
    }

    /// <summary>Pricing breakdown for a payment, including discount and tax amounts.</summary>
    public class PaymentData
    {
        /// <summary>Amount discounted from the subtotal.</summary>
        [JsonProperty("discountAmount")]
        public int? DiscountAmount { get; set; }
        /// <summary>Discount code applied to the order.</summary>
        [JsonProperty("discountCode")]
        public string? DiscountCode { get; set; }
        /// <summary>Order subtotal before tax and discounts.</summary>
        [JsonProperty("subtotalPrice")]
        public int? SubtotalPrice { get; set; }
        /// <summary>Tax amount applied to this payment.</summary>
        [JsonProperty("tax")]
        public int? Tax { get; set; }
        /// <summary>Total payment amount including tax and after discounts.</summary>
        [JsonProperty("totalPrice")]
        public int? TotalPrice { get; set; }
    }

    /// <summary>A DTO object for updating payment domain whitelist config</summary>
    public class PaymentDomainWhitelistConfigEdit
    {
        /// <summary>List of allowed payment callback domains.</summary>
        [JsonProperty("domains")]
        public List<string> Domains { get; set; }
    }

    /// <summary>Payment callback domain allowlist configuration for a namespace.</summary>
    public class PaymentDomainWhitelistConfigInfo
    {
        /// <summary>List of allowed payment callback domains.</summary>
        [JsonProperty("domains")]
        public List<string> Domains { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Merchant payment configuration containing provider-specific credentials for live and sandbox environments.</summary>
    public class PaymentMerchantConfigInfo
    {
        /// <summary>Adyen live environment configuration.</summary>
        [JsonProperty("adyenConfig")]
        public AdyenConfig? AdyenConfig { get; set; }
        /// <summary>Adyen sandbox environment configuration.</summary>
        [JsonProperty("adyenSandboxConfig")]
        public AdyenConfig? AdyenSandboxConfig { get; set; }
        /// <summary>Alipay live environment configuration.</summary>
        [JsonProperty("aliPayConfig")]
        public AliPayConfig? AliPayConfig { get; set; }
        /// <summary>Alipay sandbox environment configuration.</summary>
        [JsonProperty("aliPaySandboxConfig")]
        public AliPayConfig? AliPaySandboxConfig { get; set; }
        /// <summary>Checkout.com live environment configuration.</summary>
        [JsonProperty("checkoutConfig")]
        public CheckoutConfig? CheckoutConfig { get; set; }
        /// <summary>Checkout.com sandbox environment configuration.</summary>
        [JsonProperty("checkoutSandboxConfig")]
        public CheckoutConfig? CheckoutSandboxConfig { get; set; }
        /// <summary>Timestamp when the configuration was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for this merchant configuration.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>NeonPay live environment configuration.</summary>
        [JsonProperty("neonPayConfig")]
        public NeonPayConfig? NeonPayConfig { get; set; }
        /// <summary>NeonPay sandbox environment configuration.</summary>
        [JsonProperty("neonPaySandboxConfig")]
        public NeonPayConfig? NeonPaySandboxConfig { get; set; }
        /// <summary>PayPal live environment configuration.</summary>
        [JsonProperty("payPalConfig")]
        public PayPalConfig? PayPalConfig { get; set; }
        /// <summary>PayPal sandbox environment configuration.</summary>
        [JsonProperty("payPalSandboxConfig")]
        public PayPalConfig? PayPalSandboxConfig { get; set; }
        /// <summary>Stripe live environment configuration.</summary>
        [JsonProperty("stripeConfig")]
        public StripeConfig? StripeConfig { get; set; }
        /// <summary>Stripe sandbox environment configuration.</summary>
        [JsonProperty("stripeSandboxConfig")]
        public StripeConfig? StripeSandboxConfig { get; set; }
        /// <summary>Timestamp when the configuration was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>WeChat Pay live environment configuration.</summary>
        [JsonProperty("wxPayConfig")]
        public WxPayConfigInfo? WxPayConfig { get; set; }
        /// <summary>Xsolla live environment configuration.</summary>
        [JsonProperty("xsollaConfig")]
        public XsollaConfig? XsollaConfig { get; set; }
        /// <summary>Xsolla paywall environment configuration.</summary>
        [JsonProperty("xsollaPaywallConfig")]
        public XsollaPaywallConfig? XsollaPaywallConfig { get; set; }
    }

    /// <summary>Payment method available for completing a purchase.</summary>
    public class PaymentMethod
    {
        /// <summary>Display name of the payment method.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Payment service provider for this method.</summary>
        [JsonProperty("paymentProvider")]
        public PaymentMethodPaymentProvider PaymentProvider { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentMethodPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    /// <summary>Notification record for a payment event from an external payment provider.</summary>
    public class PaymentNotificationInfo
    {
        /// <summary>Timestamp when the notification was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier assigned by the external payment provider.</summary>
        [JsonProperty("externalId")]
        public string? ExternalId { get; set; }
        /// <summary>Unique identifier for this notification record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Raw notification data received from the payment provider.</summary>
        [JsonProperty("notification")]
        public Dictionary<string, object> Notification { get; set; }
        /// <summary>Payment provider</summary>
        [JsonProperty("notificationSource")]
        public PaymentNotificationInfoNotificationSource NotificationSource { get; set; }
        /// <summary>Type of payment event reported in this notification.</summary>
        [JsonProperty("notificationType")]
        public string NotificationType { get; set; }
        /// <summary>Payment order number this notification is associated with.</summary>
        [JsonProperty("paymentOrderNo")]
        public string PaymentOrderNo { get; set; }
        /// <summary>Processing status of this notification.</summary>
        [JsonProperty("status")]
        public PaymentNotificationInfoStatus Status { get; set; }
        /// <summary>Reason for the current notification processing status.</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Timestamp when the notification was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentNotificationInfoNotificationSource
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentNotificationInfoStatus
    {
        [EnumMember(Value = "ERROR")]
        ERROR,
        [EnumMember(Value = "IGNORED")]
        IGNORED,
        [EnumMember(Value = "PROCESSED")]
        PROCESSED,
        [EnumMember(Value = "WARN")]
        WARN
    }

    /// <summary>Cursor-paginated list of payment notifications.</summary>
    public class PaymentNotificationPagingSlicedResult
    {
        /// <summary>List of payment notification records on this page.</summary>
        [JsonProperty("data")]
        public List<PaymentNotificationInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Full payment order record with status, pricing, and provider details.</summary>
    public class PaymentOrder
    {
        /// <summary>Timestamp when the order was authorised. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("authorisedTime")]
        public string? AuthorisedTime { get; set; }
        /// <summary>Channel through which the user placed the order. Valid values: EXTERNAL, INTERNAL.</summary>
        [JsonProperty("channel")]
        public PaymentOrderChannel? Channel { get; set; }
        /// <summary>Timestamp when the chargeback was reversed. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("chargebackReversedTime")]
        public string? ChargebackReversedTime { get; set; }
        /// <summary>Timestamp when the chargeback was initiated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("chargebackTime")]
        public string? ChargebackTime { get; set; }
        /// <summary>Timestamp when the order was charged. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("chargedTime")]
        public string? ChargedTime { get; set; }
        /// <summary>Whether the order charge is in progress.</summary>
        [JsonProperty("charging")]
        public bool? Charging { get; set; }
        /// <summary>URL for the payment checkout page.</summary>
        [JsonProperty("checkoutUrl")]
        public string? CheckoutUrl { get; set; }
        /// <summary>Timestamp when the checkout URL expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("checkoutUrlExpiredAt")]
        public string? CheckoutUrlExpiredAt { get; set; }
        /// <summary>Whether the checkout URL is still valid.</summary>
        [JsonProperty("checkoutUrlValid")]
        public bool? CheckoutUrlValid { get; set; }
        /// <summary>Timestamp when the order was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Timestamp when the order was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdTime")]
        public string? CreatedTime { get; set; }
        [JsonProperty("currency")]
        public CurrencySummary? Currency { get; set; }
        /// <summary>User-defined parameters attached to this order.</summary>
        [JsonProperty("customParameters")]
        public Dictionary<string, object>? CustomParameters { get; set; }
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>External order number from the calling system.</summary>
        [JsonProperty("extOrderNo")]
        public string? ExtOrderNo { get; set; }
        /// <summary>Optional external user identifier, such as a character ID.</summary>
        [JsonProperty("extUserId")]
        public string? ExtUserId { get; set; }
        /// <summary>Type of item associated with this payment order.</summary>
        [JsonProperty("itemType")]
        public PaymentOrderItemType? ItemType { get; set; }
        /// <summary>Language tag for the order, for example en or en-US.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Arbitrary metadata attached to this order.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, string>? Metadata { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("neonPayConfig")]
        public PaymentOrderNeonPayConfig? NeonPayConfig { get; set; }
        /// <summary>Custom URL to receive payment event notifications.</summary>
        [JsonProperty("notifyUrl")]
        public string? NotifyUrl { get; set; }
        /// <summary>Whether to suppress async notification delivery. For testing purposes only.</summary>
        [JsonProperty("omitNotification")]
        public bool? OmitNotification { get; set; }
        [JsonProperty("paymentData")]
        public PaymentData? PaymentData { get; set; }
        /// <summary>Payment method used for this order.</summary>
        [JsonProperty("paymentMethod")]
        public string? PaymentMethod { get; set; }
        /// <summary>Fee charged by the payment method.</summary>
        [JsonProperty("paymentMethodFee")]
        public int? PaymentMethodFee { get; set; }
        /// <summary>Unique payment order number.</summary>
        [JsonProperty("paymentOrderNo")]
        public string? PaymentOrderNo { get; set; }
        /// <summary>Payment service provider used for this order.</summary>
        [JsonProperty("paymentProvider")]
        public PaymentOrderPaymentProvider? PaymentProvider { get; set; }
        /// <summary>Fee charged by the payment provider.</summary>
        [JsonProperty("paymentProviderFee")]
        public int? PaymentProviderFee { get; set; }
        /// <summary>URL of the payment station where the user completes payment.</summary>
        [JsonProperty("paymentStationUrl")]
        public string? PaymentStationUrl { get; set; }
        /// <summary>Platform on which the user placed this order.</summary>
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        /// <summary>Order price.</summary>
        [JsonProperty("price")]
        public int? Price { get; set; }
        /// <summary>Order number of the recurring payment that holds the saved payment token.</summary>
        [JsonProperty("recurringPaymentOrderNo")]
        public string? RecurringPaymentOrderNo { get; set; }
        /// <summary>Timestamp when the order was refunded. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("refundedTime")]
        public string? RefundedTime { get; set; }
        /// <summary>ISO country code for the user's region.</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>URL to redirect the user to after payment is complete.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Record version number used for optimistic concurrency control.</summary>
        [JsonProperty("rvn")]
        public int? Rvn { get; set; }
        /// <summary>Sales tax amount applied to this order.</summary>
        [JsonProperty("salesTax")]
        public int? SalesTax { get; set; }
        /// <summary>Whether the user placed this order in sandbox mode.</summary>
        [JsonProperty("sandbox")]
        public bool? Sandbox { get; set; }
        /// <summary>Optional unique SKU for the item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Internal state of the payment order.</summary>
        [JsonProperty("state")]
        public string? State { get; set; }
        /// <summary>Current status of the payment order.</summary>
        [JsonProperty("status")]
        public PaymentOrderStatus? Status { get; set; }
        /// <summary>Reason for the current order status.</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Subscription ID for recurring payment orders; the system saves the payment token under this ID.</summary>
        [JsonProperty("subscriptionId")]
        public string? SubscriptionId { get; set; }
        /// <summary>Order subtotal before tax and fees.</summary>
        [JsonProperty("subtotalPrice")]
        public int? SubtotalPrice { get; set; }
        /// <summary>Game namespace for external in-game purchases.</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>User ID in the game namespace for external in-game purchases.</summary>
        [JsonProperty("targetUserId")]
        public string? TargetUserId { get; set; }
        /// <summary>Tax amount applied to this order.</summary>
        [JsonProperty("tax")]
        public int? Tax { get; set; }
        /// <summary>Title of the order.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }
        /// <summary>Total order price including all fees and taxes.</summary>
        [JsonProperty("totalPrice")]
        public int? TotalPrice { get; set; }
        /// <summary>Total tax amount applied to this order.</summary>
        [JsonProperty("totalTax")]
        public int? TotalTax { get; set; }
        /// <summary>List of transactions associated with this payment order.</summary>
        [JsonProperty("transactions")]
        public List<Transaction>? Transactions { get; set; }
        /// <summary>Timestamp when the order was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        /// <summary>VAT amount applied to this order.</summary>
        [JsonProperty("vat")]
        public int? Vat { get; set; }
        /// <summary>Postal code for the billing address.</summary>
        [JsonProperty("zipCode")]
        public string? ZipCode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderChannel
    {
        [EnumMember(Value = "EXTERNAL")]
        EXTERNAL,
        [EnumMember(Value = "INTERNAL")]
        INTERNAL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderStatus
    {
        [EnumMember(Value = "AUTHORISED")]
        AUTHORISED,
        [EnumMember(Value = "AUTHORISE_FAILED")]
        AUTHORISEFAILED,
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CHARGE_FAILED")]
        CHARGEFAILED,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "NOTIFICATION_OF_CHARGEBACK")]
        NOTIFICATIONOFCHARGEBACK,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED,
        [EnumMember(Value = "REQUEST_FOR_INFORMATION")]
        REQUESTFORINFORMATION
    }

    /// <summary>Request to manually charge a payment order.</summary>
    public class PaymentOrderChargeRequest
    {
        /// <summary>External transaction id</summary>
        [JsonProperty("extTxId")]
        public string? ExtTxId { get; set; }
        /// <summary>Payment method to use for charging.</summary>
        [JsonProperty("paymentMethod")]
        public string? PaymentMethod { get; set; }
        /// <summary>Payment provider to use for charging.</summary>
        [JsonProperty("paymentProvider")]
        public PaymentOrderChargeRequestPaymentProvider PaymentProvider { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderChargeRequestPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    /// <summary>Current charge status of a payment order.</summary>
    public class PaymentOrderChargeStatus
    {
        /// <summary>Whether the order charge is in progress.</summary>
        [JsonProperty("charging")]
        public bool? Charging { get; set; }
        /// <summary>Current payment order status.</summary>
        [JsonProperty("status")]
        public PaymentOrderChargeStatusStatus? Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderChargeStatusStatus
    {
        [EnumMember(Value = "AUTHORISED")]
        AUTHORISED,
        [EnumMember(Value = "AUTHORISE_FAILED")]
        AUTHORISEFAILED,
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CHARGE_FAILED")]
        CHARGEFAILED,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "NOTIFICATION_OF_CHARGEBACK")]
        NOTIFICATIONOFCHARGEBACK,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED,
        [EnumMember(Value = "REQUEST_FOR_INFORMATION")]
        REQUESTFORINFORMATION
    }

    /// <summary>Fields for creating a new payment order.</summary>
    public class PaymentOrderCreate
    {
        /// <summary>Currency code, default is USD</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Currency namespace, default is publisher namespace</summary>
        [JsonProperty("currencyNamespace")]
        public string? CurrencyNamespace { get; set; }
        /// <summary>Custom parameters to pass to the payment provider.</summary>
        [JsonProperty("customParameters")]
        public Dictionary<string, object>? CustomParameters { get; set; }
        /// <summary>Order desc, max length 2000</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>External order id</summary>
        [JsonProperty("extOrderNo")]
        public string ExtOrderNo { get; set; }
        /// <summary>Optional, external user id, can be the character id</summary>
        [JsonProperty("extUserId")]
        public string? ExtUserId { get; set; }
        /// <summary>Type of item being purchased.</summary>
        [JsonProperty("itemType")]
        public PaymentOrderCreateItemType? ItemType { get; set; }
        /// <summary>Language value from language tag, allowed format: en, en-US. Supported language tag : [RFC5646](https://gist.github.com/msikma/8912e62ed866778ff8cd) and [IETF](https://datahub.io/core/language-codes#r</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Additional key-value metadata for the payment order.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, string>? Metadata { get; set; }
        /// <summary>Custom URL to receive payment completion notifications.</summary>
        [JsonProperty("notifyUrl")]
        public string? NotifyUrl { get; set; }
        /// <summary>TEST PURPOSE, if set it will not send async notification to the API invoker, only can set true while this payment is sandbox</summary>
        [JsonProperty("omitNotification")]
        public bool? OmitNotification { get; set; }
        /// <summary>Payment platform to use.</summary>
        [JsonProperty("platform")]
        public string? Platform { get; set; }
        /// <summary>Price of order</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>Recurring payment order which has recurring token, will do recurring payment if present, otherwise start normal payment flow</summary>
        [JsonProperty("recurringPaymentOrderNo")]
        public string? RecurringPaymentOrderNo { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Custom URL to redirect the user to after payment completes.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>TEST PURPOSE, sandbox(Active in real currency mode), default is false</summary>
        [JsonProperty("sandbox")]
        public bool? Sandbox { get; set; }
        /// <summary>Optional, unique identity for the item</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Subscription ID for recurring payments; the system saves the payment token under this ID.</summary>
        [JsonProperty("subscriptionId")]
        public string? SubscriptionId { get; set; }
        /// <summary>Order title</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderCreateItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    /// <summary>Result of creating a payment order, including the order number and payment URL.</summary>
    public class PaymentOrderCreateResult
    {
        /// <summary>The time of the order created</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        /// <summary>Payment order namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for the payment order.</summary>
        [JsonProperty("paymentOrderNo")]
        public string PaymentOrderNo { get; set; }
        /// <summary>URL for the payment station where the user completes the payment.</summary>
        [JsonProperty("paymentStationUrl")]
        public string? PaymentStationUrl { get; set; }
        /// <summary>Payment order status</summary>
        [JsonProperty("status")]
        public PaymentOrderCreateResultStatus Status { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>User id in game namespace</summary>
        [JsonProperty("targetUserId")]
        public string? TargetUserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderCreateResultStatus
    {
        [EnumMember(Value = "AUTHORISED")]
        AUTHORISED,
        [EnumMember(Value = "AUTHORISE_FAILED")]
        AUTHORISEFAILED,
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CHARGE_FAILED")]
        CHARGEFAILED,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "NOTIFICATION_OF_CHARGEBACK")]
        NOTIFICATIONOFCHARGEBACK,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED,
        [EnumMember(Value = "REQUEST_FOR_INFORMATION")]
        REQUESTFORINFORMATION
    }

    /// <summary>Detailed information about a payment order, including pricing and status.</summary>
    public class PaymentOrderDetails
    {
        /// <summary>Whether the order charge is in progress.</summary>
        [JsonProperty("charging")]
        public bool Charging { get; set; }
        /// <summary>ISO 4217 currency code.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Symbol for the currency (e.g., $, €).</summary>
        [JsonProperty("currencySymbol")]
        public string CurrencySymbol { get; set; }
        /// <summary>Order description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Payment user display name</summary>
        [JsonProperty("displayName")]
        public string? DisplayName { get; set; }
        /// <summary>Payment order price</summary>
        [JsonProperty("price")]
        public string Price { get; set; }
        /// <summary>Payment user region</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Whether this order was placed in sandbox mode.</summary>
        [JsonProperty("sandbox")]
        public bool Sandbox { get; set; }
        /// <summary>Order title</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Detailed information about a payment order, including payment method, provider, and pricing.</summary>
    public class PaymentOrderInfo
    {
        /// <summary>The time of the order authorised</summary>
        [JsonProperty("authorisedTime")]
        public string? AuthorisedTime { get; set; }
        /// <summary>Payment order channel: EXTERNAL or INTERNAL</summary>
        [JsonProperty("channel")]
        public PaymentOrderInfoChannel Channel { get; set; }
        /// <summary>The time of the order chargeback reversed time</summary>
        [JsonProperty("chargebackReversedTime")]
        public string? ChargebackReversedTime { get; set; }
        /// <summary>The time of the order chargeback time</summary>
        [JsonProperty("chargebackTime")]
        public string? ChargebackTime { get; set; }
        /// <summary>The time of the order charged</summary>
        [JsonProperty("chargedTime")]
        public string? ChargedTime { get; set; }
        /// <summary>If charging is true, means user have finished transaction, platform is waiting for payment notification</summary>
        [JsonProperty("charging")]
        public bool? Charging { get; set; }
        /// <summary>Timestamp when the order was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>The time of the order created</summary>
        [JsonProperty("createdTime")]
        public string? CreatedTime { get; set; }
        /// <summary>Payment order currency info</summary>
        [JsonProperty("currency")]
        public CurrencySummary Currency { get; set; }
        /// <summary>User custom parameters</summary>
        [JsonProperty("customParameters")]
        public Dictionary<string, object>? CustomParameters { get; set; }
        /// <summary>Order description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>External order number</summary>
        [JsonProperty("extOrderNo")]
        public string ExtOrderNo { get; set; }
        /// <summary>Optional, external user id, can be the character id</summary>
        [JsonProperty("extUserId")]
        public string? ExtUserId { get; set; }
        /// <summary>Order item type</summary>
        [JsonProperty("itemType")]
        public PaymentOrderInfoItemType? ItemType { get; set; }
        /// <summary>Payment user language</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Additional key-value metadata attached to the payment order.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, string>? Metadata { get; set; }
        /// <summary>Payment order namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>The notify url if customized</summary>
        [JsonProperty("notifyUrl")]
        public string? NotifyUrl { get; set; }
        /// <summary>TEST PURPOSE, if set it will not send async notification to the API invoker, only can set true while this payment is sandbox</summary>
        [JsonProperty("omitNotification")]
        public bool? OmitNotification { get; set; }
        /// <summary>Payment method used for the order.</summary>
        [JsonProperty("paymentMethod")]
        public string? PaymentMethod { get; set; }
        /// <summary>Fee charged by the payment method provider.</summary>
        [JsonProperty("paymentMethodFee")]
        public int? PaymentMethodFee { get; set; }
        /// <summary>Unique identifier for the payment order.</summary>
        [JsonProperty("paymentOrderNo")]
        public string PaymentOrderNo { get; set; }
        /// <summary>Payment service provider handling the order.</summary>
        [JsonProperty("paymentProvider")]
        public PaymentOrderInfoPaymentProvider? PaymentProvider { get; set; }
        /// <summary>Fee charged by the payment provider.</summary>
        [JsonProperty("paymentProviderFee")]
        public int? PaymentProviderFee { get; set; }
        /// <summary>URL for the payment station where the user completes the payment.</summary>
        [JsonProperty("paymentStationUrl")]
        public string? PaymentStationUrl { get; set; }
        /// <summary>Payment order price</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>Recurring payment order which has recurring token, will do recurring payment if present, otherwise start normal payment flow</summary>
        [JsonProperty("recurringPaymentOrderNo")]
        public string? RecurringPaymentOrderNo { get; set; }
        /// <summary>The time of the order refunded</summary>
        [JsonProperty("refundedTime")]
        public string? RefundedTime { get; set; }
        /// <summary>Payment user region</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>The return url if customized</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Payment order sales tax</summary>
        [JsonProperty("salesTax")]
        public int? SalesTax { get; set; }
        /// <summary>Whether this order was placed in sandbox mode.</summary>
        [JsonProperty("sandbox")]
        public bool Sandbox { get; set; }
        /// <summary>Optional, unique identity for the item</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Payment order status</summary>
        [JsonProperty("status")]
        public PaymentOrderInfoStatus Status { get; set; }
        /// <summary>Payment order status reason</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Subscription ID for recurring payments; the system saves the payment token under this ID.</summary>
        [JsonProperty("subscriptionId")]
        public string? SubscriptionId { get; set; }
        /// <summary>Order price before taxes and fees, in the smallest currency unit.</summary>
        [JsonProperty("subtotalPrice")]
        public int? SubtotalPrice { get; set; }
        /// <summary>The game namespace if it's an external in-game-purchase that resides in publisher namespace</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>The user id in game namespace if it's an external in-game-purchase that resides in publisher namespace</summary>
        [JsonProperty("targetUserId")]
        public string? TargetUserId { get; set; }
        /// <summary>Payment total tax</summary>
        [JsonProperty("tax")]
        public int? Tax { get; set; }
        /// <summary>Order title</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>Total order price including taxes and fees, in the smallest currency unit.</summary>
        [JsonProperty("totalPrice")]
        public int? TotalPrice { get; set; }
        /// <summary>Total tax amount for the order, in the smallest currency unit.</summary>
        [JsonProperty("totalTax")]
        public int? TotalTax { get; set; }
        /// <summary>Payment order transactions</summary>
        [JsonProperty("transactions")]
        public List<Transaction>? Transactions { get; set; }
        /// <summary>Timestamp when the order was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Payment order VAT</summary>
        [JsonProperty("vat")]
        public int? Vat { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderInfoChannel
    {
        [EnumMember(Value = "EXTERNAL")]
        EXTERNAL,
        [EnumMember(Value = "INTERNAL")]
        INTERNAL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderInfoPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderInfoStatus
    {
        [EnumMember(Value = "AUTHORISED")]
        AUTHORISED,
        [EnumMember(Value = "AUTHORISE_FAILED")]
        AUTHORISEFAILED,
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CHARGE_FAILED")]
        CHARGEFAILED,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "NOTIFICATION_OF_CHARGEBACK")]
        NOTIFICATIONOFCHARGEBACK,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED,
        [EnumMember(Value = "REQUEST_FOR_INFORMATION")]
        REQUESTFORINFORMATION
    }

    /// <summary>NeonPay-specific configuration for a payment order.</summary>
    public class PaymentOrderNeonPayConfig
    {
        /// <summary>URL to redirect the user to if they cancel the payment.</summary>
        [JsonProperty("cancelUrl")]
        public string CancelUrl { get; set; }
        /// <summary>URL to redirect the user to after successful payment.</summary>
        [JsonProperty("successUrl")]
        public string SuccessUrl { get; set; }
    }

    /// <summary>Request to simulate a payment provider notification for testing.</summary>
    public class PaymentOrderNotifySimulation
    {
        /// <summary>Payment amount to simulate.</summary>
        [JsonProperty("amount")]
        public int? Amount { get; set; }
        /// <summary>ISO 4217 currency code for the simulated payment.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Type of notification event to simulate.</summary>
        [JsonProperty("notifyType")]
        public PaymentOrderNotifySimulationNotifyType NotifyType { get; set; }
        /// <summary>Payment provider whose notification to simulate.</summary>
        [JsonProperty("paymentProvider")]
        public PaymentOrderNotifySimulationPaymentProvider PaymentProvider { get; set; }
        /// <summary>SalesTax for xsolla</summary>
        [JsonProperty("salesTax")]
        public int? SalesTax { get; set; }
        /// <summary>Vat for xsolla</summary>
        [JsonProperty("vat")]
        public int? Vat { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderNotifySimulationNotifyType
    {
        [EnumMember(Value = "CHARGE")]
        CHARGE,
        [EnumMember(Value = "REFUND")]
        REFUND
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderNotifySimulationPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    /// <summary>Cursor-paginated list of payment orders.</summary>
    public class PaymentOrderPagingSlicedResult
    {
        /// <summary>List of payment order records on this page.</summary>
        [JsonProperty("data")]
        public List<PaymentOrderInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Result of a payment order paid operation.</summary>
    public class PaymentOrderPaidResult
    {
        /// <summary>Whether the order charge is in progress.</summary>
        [JsonProperty("charging")]
        public bool Charging { get; set; }
        /// <summary>Whether the payment processed successfully.</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>Request to refund a payment order.</summary>
    public class PaymentOrderRefund
    {
        /// <summary>Order refund description</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
    }

    /// <summary>Result of a payment order refund operation.</summary>
    public class PaymentOrderRefundResult
    {
        /// <summary>The time of the order created</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        /// <summary>Payment order namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique payment order number for the refunded order.</summary>
        [JsonProperty("paymentOrderNo")]
        public string PaymentOrderNo { get; set; }
        /// <summary>The time of the order refunded</summary>
        [JsonProperty("refundedTime")]
        public string? RefundedTime { get; set; }
        /// <summary>Payment order status</summary>
        [JsonProperty("status")]
        public PaymentOrderRefundResultStatus Status { get; set; }
        /// <summary>Game namespace</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>User id in game namespace</summary>
        [JsonProperty("targetUserId")]
        public string? TargetUserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentOrderRefundResultStatus
    {
        [EnumMember(Value = "AUTHORISED")]
        AUTHORISED,
        [EnumMember(Value = "AUTHORISE_FAILED")]
        AUTHORISEFAILED,
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CHARGE_FAILED")]
        CHARGEFAILED,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "NOTIFICATION_OF_CHARGEBACK")]
        NOTIFICATIONOFCHARGEBACK,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED,
        [EnumMember(Value = "REQUEST_FOR_INFORMATION")]
        REQUESTFORINFORMATION
    }

    /// <summary>Result of a payment order sync operation, including pagination state.</summary>
    public class PaymentOrderSyncResult
    {
        /// <summary>Pagination key for retrieving the next page of sync results.</summary>
        [JsonProperty("nextEvaluatedKey")]
        public string? NextEvaluatedKey { get; set; }
        /// <summary>List of payment orders returned in this sync result.</summary>
        [JsonProperty("paymentOrders")]
        public List<PaymentOrder>? PaymentOrders { get; set; }
    }

    /// <summary>Result of a payment processing operation.</summary>
    public class PaymentProcessResult
    {
        /// <summary>Payment request process is pending</summary>
        [JsonProperty("pending")]
        public bool Pending { get; set; }
        /// <summary>Failed reason</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Redirect url, exists when pending is true</summary>
        [JsonProperty("redirectUrl")]
        public string? RedirectUrl { get; set; }
        /// <summary>Payment request process result</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>A DTO object for creating/updating payment provider config</summary>
    public class PaymentProviderConfigEdit
    {
        /// <summary>Aggregate payment provider. Accepts an empty value.</summary>
        [JsonProperty("aggregate")]
        public PaymentProviderConfigEditAggregate? Aggregate { get; set; }
        /// <summary>Namespace, * indicates all namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Region, * indicates all regions</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Sandbox taxjar api token</summary>
        [JsonProperty("sandboxTaxJarApiToken")]
        public string? SandboxTaxJarApiToken { get; set; }
        /// <summary>Special payment providers = ['ALIPAY', 'WXPAY'], allow empty value</summary>
        [JsonProperty("specials")]
        public List<PaymentProviderConfigEditSpecials>? Specials { get; set; }
        /// <summary>Taxjar api token, required when taxJarEnabled=true and useGlobalTaxJarApiToken=false</summary>
        [JsonProperty("taxJarApiToken")]
        public string? TaxJarApiToken { get; set; }
        /// <summary>Taxjar api integration enable</summary>
        [JsonProperty("taxJarEnabled")]
        public bool? TaxJarEnabled { get; set; }
        /// <summary>Only works when taxJarEnabled=true, and if useGlobalTaxJarApiToken is true, we will reset the taxJarApiToken as null</summary>
        [JsonProperty("useGlobalTaxJarApiToken")]
        public bool? UseGlobalTaxJarApiToken { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentProviderConfigEditAggregate
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentProviderConfigEditSpecials
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    /// <summary>Payment provider configuration for a namespace and region.</summary>
    public class PaymentProviderConfigInfo
    {
        /// <summary>Aggregate payment provider. Accepts an empty value.</summary>
        [JsonProperty("aggregate")]
        public PaymentProviderConfigInfoAggregate? Aggregate { get; set; }
        /// <summary>Unique identifier for this provider configuration.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier of the associated merchant configuration.</summary>
        [JsonProperty("paymentMerchantConfigId")]
        public string? PaymentMerchantConfigId { get; set; }
        /// <summary>ISO country code for the region this configuration applies to.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Sandbox taxjar api token</summary>
        [JsonProperty("sandboxTaxJarApiToken")]
        public string? SandboxTaxJarApiToken { get; set; }
        /// <summary>Special payment providers = ['ALIPAY', 'WXPAY'], allow empty value</summary>
        [JsonProperty("specials")]
        public List<PaymentProviderConfigInfoSpecials>? Specials { get; set; }
        /// <summary>Taxjar api token, required when taxJarEnabled=true and useGlobalTaxJarApiToken=false</summary>
        [JsonProperty("taxJarApiToken")]
        public string? TaxJarApiToken { get; set; }
        /// <summary>Taxjar integration enabled</summary>
        [JsonProperty("taxJarEnabled")]
        public bool? TaxJarEnabled { get; set; }
        /// <summary>If use global taxjar token</summary>
        [JsonProperty("useGlobalTaxJarApiToken")]
        public bool? UseGlobalTaxJarApiToken { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentProviderConfigInfoAggregate
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentProviderConfigInfoSpecials
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    /// <summary>Cursor-paginated list of payment provider configurations.</summary>
    public class PaymentProviderConfigPagingSlicedResult
    {
        /// <summary>List of payment provider configuration records on this page.</summary>
        [JsonProperty("data")]
        public List<PaymentProviderConfigInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>A DTO for wallet's payment</summary>
    public class PaymentRequest
    {
        /// <summary>Payment amount in the smallest currency unit (e.g. cents).</summary>
        [JsonProperty("amount")]
        public long Amount { get; set; }
        /// <summary>Additional fulfillment data attached to the payment request.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Wallet platform, base on platform wallet rule to payment wallet</summary>
        [JsonProperty("walletPlatform")]
        public PaymentRequestWalletPlatform? WalletPlatform { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentRequestWalletPlatform
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>A DTO object for updating payment tax config</summary>
    public class PaymentTaxConfigEdit
    {
        /// <summary>Sandbox taxJar API token</summary>
        [JsonProperty("sandboxTaxJarApiToken")]
        public string? SandboxTaxJarApiToken { get; set; }
        /// <summary>TaxJar API token</summary>
        [JsonProperty("taxJarApiToken")]
        public string? TaxJarApiToken { get; set; }
        /// <summary>Whether TaxJar integration is active.</summary>
        [JsonProperty("taxJarEnabled")]
        public bool? TaxJarEnabled { get; set; }
        /// <summary>TaxJar product codes mappings, allow item types: APP, COINS, INGAMEITEM, BUNDLE, CODE, SUBSCRIPTION</summary>
        [JsonProperty("taxJarProductCodesMapping")]
        public Dictionary<string, string>? TaxJarProductCodesMapping { get; set; }
    }

    /// <summary>Tax configuration for a payment provider, including TaxJar integration settings.</summary>
    public class PaymentTaxConfigInfo
    {
        /// <summary>Sandbox taxJar API token</summary>
        [JsonProperty("sandboxTaxJarApiToken")]
        public string? SandboxTaxJarApiToken { get; set; }
        /// <summary>TaxJar API token</summary>
        [JsonProperty("taxJarApiToken")]
        public string? TaxJarApiToken { get; set; }
        /// <summary>Whether TaxJar integration is active.</summary>
        [JsonProperty("taxJarEnabled")]
        public bool? TaxJarEnabled { get; set; }
        /// <summary>TaxJar product codes mappings</summary>
        [JsonProperty("taxJarProductCodesMapping")]
        public Dictionary<string, string>? TaxJarProductCodesMapping { get; set; }
    }

    /// <summary>Payment token used to complete a transaction.</summary>
    public class PaymentToken
    {
        /// <summary>Payment token(for checkout.com, this is card token)</summary>
        [JsonProperty("token")]
        public string? Token { get; set; }
    }

    /// <summary>Payment URL details for redirecting the user to a payment provider.</summary>
    public class PaymentUrl
    {
        /// <summary>Payment service provider for this URL.</summary>
        [JsonProperty("paymentProvider")]
        public PaymentUrlPaymentProvider PaymentProvider { get; set; }
        /// <summary>Type of payment flow for this URL.</summary>
        [JsonProperty("paymentType")]
        public PaymentUrlPaymentType PaymentType { get; set; }
        /// <summary>URL to redirect the user to for payment.</summary>
        [JsonProperty("paymentUrl")]
        public string? PaymentUrlValue { get; set; }
        /// <summary>URL to redirect the user to after payment is complete.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Adyen session data</summary>
        [JsonProperty("sessionData")]
        public string? SessionData { get; set; }
        /// <summary>Adyen session id</summary>
        [JsonProperty("sessionId")]
        public string? SessionId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentUrlPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentUrlPaymentType
    {
        [EnumMember(Value = "LINK")]
        LINK,
        [EnumMember(Value = "QR_CODE")]
        QRCODE
    }

    /// <summary>Request to create a payment URL for a payment order.</summary>
    public class PaymentUrlCreate
    {
        /// <summary>NeonPay-specific configuration for this payment URL.</summary>
        [JsonProperty("neonPayConfig")]
        public PaymentOrderNeonPayConfig? NeonPayConfig { get; set; }
        /// <summary>Unique payment order number to generate a URL for.</summary>
        [JsonProperty("paymentOrderNo")]
        public string PaymentOrderNo { get; set; }
        /// <summary>Payment service provider to use for this URL.</summary>
        [JsonProperty("paymentProvider")]
        public PaymentUrlCreatePaymentProvider PaymentProvider { get; set; }
        /// <summary>URL to redirect the user to after payment is complete.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Ui, custom json string, ignore if payment provider not support or invalid setting.</summary>
        [JsonProperty("ui")]
        public string? Ui { get; set; }
        /// <summary>Payment zipCode</summary>
        [JsonProperty("zipCode")]
        public string? ZipCode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PaymentUrlCreatePaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    /// <summary>A DTO object for updating PayPal config.</summary>
    public class PayPalConfig
    {
        /// <summary>PayPal OAuth client ID.</summary>
        [JsonProperty("clientID")]
        public string? ClientID { get; set; }
        /// <summary>Client secret, max length is 4096</summary>
        [JsonProperty("clientSecret")]
        public string? ClientSecret { get; set; }
        /// <summary>Return url, max length is 2048</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>PayPal webhook ID for receiving payment event notifications.</summary>
        [JsonProperty("webHookId")]
        public string? WebHookId { get; set; }
    }

    /// <summary>IAM permission defining a resource and the allowed actions.</summary>
    public class Permission
    {
        /// <summary>Bitmask of allowed actions on the resource.</summary>
        [JsonProperty("action")]
        public int? Action { get; set; }
        /// <summary>Resource identifier this permission applies to.</summary>
        [JsonProperty("resource")]
        public string? Resource { get; set; }
    }

    /// <summary>Historical record of a platform account closure, including affected entitlements and wallets.</summary>
    public class PlatformAccountClosureHistoryInfo
    {
        /// <summary>List of entitlements revoked during account closure.</summary>
        [JsonProperty("entitlements")]
        public List<SimpleEntitlement>? Entitlements { get; set; }
        /// <summary>History id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>3rd party platform</summary>
        [JsonProperty("platform")]
        public string Platform { get; set; }
        /// <summary>History progression</summary>
        [JsonProperty("progression")]
        public PlatformAccountClosureHistoryInfoProgression Progression { get; set; }
        /// <summary>User dlcs</summary>
        [JsonProperty("userDlcS")]
        public List<SimpleUserDLC>? UserDlcS { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>List of wallets affected during account closure.</summary>
        [JsonProperty("wallets")]
        public List<SimpleWallet>? Wallets { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PlatformAccountClosureHistoryInfoProgression
    {
        [EnumMember(Value = "IN_PROGRESS")]
        INPROGRESS,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>DLC configuration for a platform, mapping platform DLC IDs to AccelByte items.</summary>
    public class PlatformDLCConfigInfo
    {
        /// <summary>List of DLC mapping entries for this platform.</summary>
        [JsonProperty("data")]
        public List<PlatformDlcEntry>? Data { get; set; }
    }

    /// <summary>Request to update the DLC configuration for a platform.</summary>
    public class PlatformDLCConfigUpdate
    {
        /// <summary>Platform dlc config list</summary>
        [JsonProperty("data")]
        public List<PlatformDlcEntry>? Data { get; set; }
    }

    /// <summary>Mapping between a platform DLC identifier and an AccelByte item.</summary>
    public class PlatformDlcEntry
    {
        /// <summary>Platform: PSN, STEAM, XBOX, EPICGAMES, OCULUS</summary>
        [JsonProperty("platform")]
        public PlatformDlcEntryPlatform? Platform { get; set; }
        /// <summary>Key is platform product id, value is dlc id</summary>
        [JsonProperty("platformDlcIdMap")]
        public Dictionary<string, string>? PlatformDlcIdMap { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PlatformDlcEntryPlatform
    {
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PSN")]
        PSN,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    /// <summary>Ownership status of an item on a specific platform.</summary>
    public class PlatformOwnership
    {
        /// <summary>Ownership</summary>
        [JsonProperty("owned")]
        public bool Owned { get; set; }
    }

    /// <summary>Reward granted to a user, which can be a currency amount or an item.</summary>
    public class PlatformReward
    {
        /// <summary>Currency reward details. Required when type is CURRENCY.</summary>
        [JsonProperty("currency")]
        public PlatformRewardCurrency? Currency { get; set; }
        /// <summary>Item reward details. Required when type is ITEM; fulfilled by itemId or itemSku.</summary>
        [JsonProperty("item")]
        public PlatformRewardItem? Item { get; set; }
        /// <summary>Quantity if type is ITEM, amount if type is CURRENCY</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Reward type</summary>
        [JsonProperty("type")]
        public PlatformRewardType? Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PlatformRewardType
    {
        [EnumMember(Value = "CURRENCY")]
        CURRENCY,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    /// <summary>Currency details for a platform reward.</summary>
    public class PlatformRewardCurrency
    {
        /// <summary>Currency code, alphabet uppercase</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Namespace, allowed values: game namespace or publisher namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Item details for a platform reward.</summary>
    public class PlatformRewardItem
    {
        /// <summary>Unique identifier for the reward item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Display name of the reward item.</summary>
        [JsonProperty("itemName")]
        public string? ItemName { get; set; }
        /// <summary>SKU of the reward item.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Type of the reward item.</summary>
        [JsonProperty("itemType")]
        public string? ItemType { get; set; }
    }

    /// <summary>Request to subscribe a user to a platform subscription.</summary>
    public class PlatformSubscribeRequest
    {
        /// <summary>Number of days to grant for this subscription.</summary>
        [JsonProperty("grantDays")]
        public int GrantDays { get; set; }
        /// <summary>Subscription item id</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Language tag for the subscription, for example en or en-US.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Subscribe reason</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>ISO country code for the user's region.</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Source of the subscription grant.</summary>
        [JsonProperty("source")]
        public string? Source { get; set; }
    }

    /// <summary>Platform wallet with balance details for a user.</summary>
    public class PlatformWallet
    {
        /// <summary>Total balance, include effective time-limited balance</summary>
        [JsonProperty("balance")]
        public long Balance { get; set; }
        /// <summary>ISO 4217 currency code for this wallet.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Symbol for the wallet's currency.</summary>
        [JsonProperty("currencySymbol")]
        public string CurrencySymbol { get; set; }
        /// <summary>Unique identifier for this wallet.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Platform wallet namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Current status of the wallet.</summary>
        [JsonProperty("status")]
        public PlatformWalletStatus? Status { get; set; }
        /// <summary>Unique identifier for the latest transaction on this wallet.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Wallets balances info</summary>
        [JsonProperty("walletInfos")]
        public List<WalletInfo>? WalletInfos { get; set; }
        /// <summary>Current status of the wallet. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("walletStatus")]
        public PlatformWalletWalletStatus? WalletStatus { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PlatformWalletStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PlatformWalletWalletStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Wallet configuration for a specific platform.</summary>
    public class PlatformWalletConfigInfo
    {
        /// <summary>Allowed balance origin, sorted list</summary>
        [JsonProperty("allowedBalanceOrigins")]
        public List<string> AllowedBalanceOrigins { get; set; }
        /// <summary>Timestamp when the configuration was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Unique identifier for this wallet configuration.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Platform identifier this configuration applies to.</summary>
        [JsonProperty("platform")]
        public string Platform { get; set; }
        /// <summary>Timestamp when the configuration was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    /// <summary>A DTO object for updating item API call.</summary>
    public class PlatformWalletConfigUpdate
    {
        /// <summary>Allowed balance origins, in sorted order.</summary>
        [JsonProperty("allowedBalanceOrigins")]
        public List<PlatformWalletConfigUpdateAllowedBalanceOrigins>? AllowedBalanceOrigins { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PlatformWalletConfigUpdateAllowedBalanceOrigins
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>Request to sync PlayStation DLC entitlements across multiple service labels.</summary>
    public class PlayStationDLCSyncMultiServiceLabelsRequest
    {
        /// <summary>List of PlayStation service labels to sync DLC entitlements for.</summary>
        [JsonProperty("serviceLabels")]
        public List<int>? ServiceLabels { get; set; }
    }

    /// <summary>Request to sync PlayStation DLC entitlements for a service label.</summary>
    public class PlayStationDLCSyncRequest
    {
        /// <summary>PlayStation service label to sync DLC entitlements for.</summary>
        [JsonProperty("serviceLabel")]
        public int? ServiceLabel { get; set; }
    }

    /// <summary>PlayStation IAP configuration for a namespace.</summary>
    public class PlayStationIAPConfigInfo
    {
        /// <summary>Back office server clientId</summary>
        [JsonProperty("backOfficeServerClientId")]
        public string? BackOfficeServerClientId { get; set; }
        /// <summary>Client secret for the PlayStation back-office server.</summary>
        [JsonProperty("backOfficeServerClientSecret")]
        public string? BackOfficeServerClientSecret { get; set; }
        /// <summary>Enable PSN stream event job, will enable stream event job to sync PSN refund charge back etc event if it's true</summary>
        [JsonProperty("enableStreamJob")]
        public bool? EnableStreamJob { get; set; }
        /// <summary>PlayStation environment (sandbox or production).</summary>
        [JsonProperty("environment")]
        public string? Environment { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>PlayStation event stream name for IAP notifications.</summary>
        [JsonProperty("streamName")]
        public string? StreamName { get; set; }
        /// <summary>PlayStation event stream partner name.</summary>
        [JsonProperty("streamPartnerName")]
        public string? StreamPartnerName { get; set; }
    }

    /// <summary>Request to create or update PlayStation IAP configuration.</summary>
    public class PlaystationIAPConfigRequest
    {
        /// <summary>Back office server clientId</summary>
        [JsonProperty("backOfficeServerClientId")]
        public string? BackOfficeServerClientId { get; set; }
        /// <summary>Client secret for the PlayStation back-office server.</summary>
        [JsonProperty("backOfficeServerClientSecret")]
        public string? BackOfficeServerClientSecret { get; set; }
        /// <summary>Enable PSN stream event job, will enable stream event job to sync PSN refund chargeback etc event if it's true</summary>
        [JsonProperty("enableStreamJob")]
        public bool? EnableStreamJob { get; set; }
        /// <summary>PlayStation environment (sandbox or production).</summary>
        [JsonProperty("environment")]
        public string Environment { get; set; }
        /// <summary>PlayStation event stream name for IAP notifications.</summary>
        [JsonProperty("streamName")]
        public string? StreamName { get; set; }
        /// <summary>PlayStation event stream partner name.</summary>
        [JsonProperty("streamPartnerName")]
        public string? StreamPartnerName { get; set; }
    }

    /// <summary>Request to reconcile PlayStation IAP entitlements across multiple service labels.</summary>
    public class PlayStationMultiServiceLabelsReconcileRequest
    {
        /// <summary>Product price currency</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Product price</summary>
        [JsonProperty("price")]
        public double? Price { get; set; }
        /// <summary>PlayStation product ID to reconcile.</summary>
        [JsonProperty("productId")]
        public string? ProductId { get; set; }
        /// <summary>List of service labels to reconcile entitlements across.</summary>
        [JsonProperty("serviceLabels")]
        public List<int>? ServiceLabels { get; set; }
    }

    /// <summary>Request to reconcile PlayStation IAP entitlements for a service label.</summary>
    public class PlayStationReconcileRequest
    {
        /// <summary>Product price currency</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Product price</summary>
        [JsonProperty("price")]
        public double? Price { get; set; }
        /// <summary>PlayStation product ID to reconcile.</summary>
        [JsonProperty("productId")]
        public string? ProductId { get; set; }
        /// <summary>PlayStation service label to reconcile entitlements for.</summary>
        [JsonProperty("serviceLabel")]
        public int? ServiceLabel { get; set; }
    }

    /// <summary>Result of a PlayStation IAP reconciliation for a single entitlement.</summary>
    public class PlayStationReconcileResult
    {
        /// <summary>Unique identifier for the AccelByte item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>PlayStation item ID from the reconciled purchase.</summary>
        [JsonProperty("psnItemId")]
        public string? PsnItemId { get; set; }
        /// <summary>SKU of the reconciled item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Reconciliation status for this entitlement.</summary>
        [JsonProperty("status")]
        public PlayStationReconcileResultStatus? Status { get; set; }
        /// <summary>Unique identifier for this reconciliation transaction.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PlayStationReconcileResultStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "PARTIAL_REVOKED")]
        PARTIALREVOKED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED,
        [EnumMember(Value = "VERIFIED")]
        VERIFIED
    }

    /// <summary>Item record populated with localized content, region pricing, and configuration for display.</summary>
    public class PopulatedItemInfo
    {
        /// <summary>App id, required when itemType is APP</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>App type, required when itemType is APP</summary>
        [JsonProperty("appType")]
        public PopulatedItemInfoAppType? AppType { get; set; }
        /// <summary>Unique identifier of the base application this item belongs to.</summary>
        [JsonProperty("baseAppId")]
        public string? BaseAppId { get; set; }
        /// <summary>Booth name to get tickets while it's item type is CODE</summary>
        [JsonProperty("boothName")]
        public string? BoothName { get; set; }
        /// <summary>IDs of items this item is bound to.</summary>
        [JsonProperty("boundItemIds")]
        public List<string>? BoundItemIds { get; set; }
        /// <summary>Category path for this item in the store hierarchy.</summary>
        [JsonProperty("categoryPath")]
        public string CategoryPath { get; set; }
        /// <summary>Customized item clazz</summary>
        [JsonProperty("clazz")]
        public string? Clazz { get; set; }
        /// <summary>Timestamp when the item was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>description info</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Sort order for displaying this item in listings.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Type of entitlement the user receives when purchasing this item.</summary>
        [JsonProperty("entitlementType")]
        public PopulatedItemInfoEntitlementType EntitlementType { get; set; }
        /// <summary>Customized item properties</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>List of feature tags associated with this item.</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Whether flexible pricing applied, only applied if itemType is BUNDLE</summary>
        [JsonProperty("flexible")]
        public bool? Flexible { get; set; }
        /// <summary>Whether this item record is freshly retrieved from the source.</summary>
        [JsonProperty("fresh")]
        public bool? Fresh { get; set; }
        /// <summary>List of images associated with this item.</summary>
        [JsonProperty("images")]
        public List<Image>? Images { get; set; }
        /// <summary>Inventory configuration for this item.</summary>
        [JsonProperty("inventoryConfig")]
        public InventoryConfig? InventoryConfig { get; set; }
        /// <summary>Unique identifier for this item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>ItemIds, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemIds")]
        public List<string>? ItemIds { get; set; }
        /// <summary>ItemQty, the quantity of item in itemIds, default 1, should be empty if item type is not "BUNDLE"</summary>
        [JsonProperty("itemQty")]
        public Dictionary<string, int>? ItemQty { get; set; }
        /// <summary>Type of this item.</summary>
        [JsonProperty("itemType")]
        public PopulatedItemInfoItemType ItemType { get; set; }
        /// <summary>Bundle items, populated only when the item type is BUNDLE or OPTIONBOX.</summary>
        [JsonProperty("items")]
        public List<BundledItemInfo>? Items { get; set; }
        /// <summary>Language tag for the localized content.</summary>
        [JsonProperty("language")]
        public string Language { get; set; }
        /// <summary>Whether can be visible in Store for public user</summary>
        [JsonProperty("listable")]
        public bool? Listable { get; set; }
        /// <summary>Localization-specific extended properties.</summary>
        [JsonProperty("localExt")]
        public Dictionary<string, object>? LocalExt { get; set; }
        /// <summary>Long-form description of the item.</summary>
        [JsonProperty("longDescription")]
        public string? LongDescription { get; set; }
        /// <summary>Loot box configuration for this item.</summary>
        [JsonProperty("lootBoxConfig")]
        public LootBoxConfig? LootBoxConfig { get; set; }
        /// <summary>Max count, -1 means UNLIMITED, unset when itemType is CODE</summary>
        [JsonProperty("maxCount")]
        public int? MaxCount { get; set; }
        /// <summary>Max count per user, -1 means UNLIMITED</summary>
        [JsonProperty("maxCountPerUser")]
        public int? MaxCountPerUser { get; set; }
        /// <summary>Display name of this item.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Option box configuration for this item.</summary>
        [JsonProperty("optionBoxConfig")]
        public OptionBoxConfig? OptionBoxConfig { get; set; }
        /// <summary>Whether the user can purchase this item.</summary>
        [JsonProperty("purchasable")]
        public bool? Purchasable { get; set; }
        /// <summary>Purchase condition that must be met before buying this item.</summary>
        [JsonProperty("purchaseCondition")]
        public PurchaseCondition? PurchaseCondition { get; set; }
        /// <summary>Recurring subscription configuration for this item.</summary>
        [JsonProperty("recurring")]
        public Recurring? Recurring { get; set; }
        /// <summary>Region for which this item has localized content.</summary>
        [JsonProperty("region")]
        public string Region { get; set; }
        /// <summary>Region-specific pricing and availability data.</summary>
        [JsonProperty("regionData")]
        public List<RegionDataItem>? RegionData { get; set; }
        /// <summary>Sale configuration for this item.</summary>
        [JsonProperty("saleConfig")]
        public SaleConfig? SaleConfig { get; set; }
        /// <summary>Season type, required while itemType is SEASON</summary>
        [JsonProperty("seasonType")]
        public PopulatedItemInfoSeasonType? SeasonType { get; set; }
        /// <summary>Whether this item is only available within a store section.</summary>
        [JsonProperty("sectionExclusive")]
        public bool? SectionExclusive { get; set; }
        /// <summary>Whether allow to sell back to store</summary>
        [JsonProperty("sellable")]
        public bool? Sellable { get; set; }
        /// <summary>Unique SKU for this item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Whether stack the CONSUMABLE entitlement</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>Current status of this item.</summary>
        [JsonProperty("status")]
        public PopulatedItemInfoStatus Status { get; set; }
        /// <summary>List of tags associated with this item.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Target currency code of coin item</summary>
        [JsonProperty("targetCurrencyCode")]
        public string? TargetCurrencyCode { get; set; }
        /// <summary>[Going to deprecate]Target item id if this item is mapping from game namespace.</summary>
        [JsonProperty("targetItemId")]
        public string? TargetItemId { get; set; }
        /// <summary>The target namespace of a cross namespace item</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>URL of the item's thumbnail image.</summary>
        [JsonProperty("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }
        /// <summary>Display name of the item, shown in the storefront.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>Timestamp when the item was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Item use count, required when entitlement type is consumable or itemType is COINS</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PopulatedItemInfoAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PopulatedItemInfoEntitlementType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PopulatedItemInfoItemType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "BUNDLE")]
        BUNDLE,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "COINS")]
        COINS,
        [EnumMember(Value = "EXTENSION")]
        EXTENSION,
        [EnumMember(Value = "INGAMEITEM")]
        INGAMEITEM,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SEASON")]
        SEASON,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PopulatedItemInfoSeasonType
    {
        [EnumMember(Value = "PASS")]
        PASS,
        [EnumMember(Value = "TIER")]
        TIER
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PopulatedItemInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>A DTO object for pre check fulfillment request API call.</summary>
    public class PreCheckFulfillmentRequest
    {
        /// <summary>Unique identifier of the item to check fulfillment for.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>SKU of the item to check fulfillment for.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Quantity of the item to fulfill.</summary>
        [JsonProperty("quantity")]
        public int Quantity { get; set; }
    }

    /// <summary>Condition evaluated against a user's state, such as entitlements or season progress.</summary>
    public class Predicate
    {
        /// <summary>AnyOf, only available if comparison is includes or excludes</summary>
        [JsonProperty("anyOf")]
        public int? AnyOf { get; set; }
        /// <summary>Entitlement item code used in the predicate comparison.</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
        /// <summary>Comparison operator used to evaluate the predicate.</summary>
        [JsonProperty("comparison")]
        public PredicateComparison? Comparison { get; set; }
        /// <summary>Predicate name</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Type of predicate that determines which user state to evaluate.</summary>
        [JsonProperty("predicateType")]
        public PredicatePredicateType? PredicateType { get; set; }
        /// <summary>Comparison value for season tier predicate types.</summary>
        [JsonProperty("value")]
        public string? Value { get; set; }
        /// <summary>Comparison values for entitlement or statistic predicate types.</summary>
        [JsonProperty("values")]
        public List<string>? Values { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PredicateComparison
    {
        [EnumMember(Value = "excludes")]
        Excludes,
        [EnumMember(Value = "includes")]
        Includes,
        [EnumMember(Value = "is")]
        Is,
        [EnumMember(Value = "isGreaterThan")]
        IsGreaterThan,
        [EnumMember(Value = "isGreaterThanOrEqual")]
        IsGreaterThanOrEqual,
        [EnumMember(Value = "isLessThan")]
        IsLessThan,
        [EnumMember(Value = "isLessThanOrEqual")]
        IsLessThanOrEqual,
        [EnumMember(Value = "isNot")]
        IsNot
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PredicatePredicateType
    {
        [EnumMember(Value = "EntitlementPredicate")]
        EntitlementPredicate,
        [EnumMember(Value = "SeasonPassPredicate")]
        SeasonPassPredicate,
        [EnumMember(Value = "SeasonTierPredicate")]
        SeasonTierPredicate,
        [EnumMember(Value = "StatisticCodePredicate")]
        StatisticCodePredicate
    }

    /// <summary>Result of validating a predicate against a user's state.</summary>
    public class PredicateValidateResult
    {
        /// <summary>List of values that matched the predicate.</summary>
        [JsonProperty("matched")]
        public List<string>? Matched { get; set; }
        /// <summary>Name of the validated predicate.</summary>
        [JsonProperty("predicateName")]
        public string? PredicateName { get; set; }
        /// <summary>List of values that did not match the predicate.</summary>
        [JsonProperty("unmatched")]
        public List<string>? Unmatched { get; set; }
        /// <summary>Whether the predicate was met.</summary>
        [JsonProperty("validated")]
        public bool? Validated { get; set; }
    }

    /// <summary>Request to check PlayStation entitlement ownership using a PSN access token.</summary>
    public class PsnEntitlementOwnershipRequest
    {
        /// <summary>PlayStation Network access token for the user.</summary>
        [JsonProperty("accessToken")]
        public string? AccessToken { get; set; }
        /// <summary>PlayStation service label to check entitlement ownership against.</summary>
        [JsonProperty("serviceLabel")]
        public int? ServiceLabel { get; set; }
    }

    /// <summary>Public-facing custom configuration for a namespace.</summary>
    public class PublicCustomConfigInfo
    {
        /// <summary>Connect type: INSECURE, TLS, default is INSECURE</summary>
        [JsonProperty("connectionType")]
        public PublicCustomConfigInfoConnectionType ConnectionType { get; set; }
        /// <summary>Plugin grpc server address: &lt;host&gt;:&lt;port&gt;</summary>
        [JsonProperty("grpcServerAddress")]
        public string GrpcServerAddress { get; set; }
        [JsonProperty("tlsConfig")]
        public BaseTLSConfig? TlsConfig { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PublicCustomConfigInfoConnectionType
    {
        [EnumMember(Value = "INSECURE")]
        INSECURE,
        [EnumMember(Value = "TLS")]
        TLS
    }

    /// <summary>A DTO object for entitlement decrement.</summary>
    public class PublicEntitlementDecrement
    {
        /// <summary>Additional metadata forwarded with the decrement event. The system does not persist this data.</summary>
        [JsonProperty("metadata")]
        public PublicEntitlementMetadata? Metadata { get; set; }
        /// <summary>Options available when the entitlement class is OPTIONBOX.</summary>
        [JsonProperty("options")]
        public List<string>? Options { get; set; }
        /// <summary>Optional client-provided request ID for idempotency; the system rejects duplicate IDs within 24 hours.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>The count to decrease, 1 for default, option box entitlement only allow 1</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    /// <summary>Historical record of an entitlement change event for a user.</summary>
    public class PublicEntitlementHistoryInfo
    {
        /// <summary>The action of entitlement, like GRANT, REVOKE</summary>
        [JsonProperty("action")]
        public PublicEntitlementHistoryInfoAction Action { get; set; }
        /// <summary>The clazz of entitlement</summary>
        [JsonProperty("clazz")]
        public PublicEntitlementHistoryInfoClazz? Clazz { get; set; }
        /// <summary>History create time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the entitlement.</summary>
        [JsonProperty("entitlementId")]
        public string EntitlementId { get; set; }
        /// <summary>The item id of entitlement</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>The namespace of entitlement</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Platform origin that issued this entitlement.</summary>
        [JsonProperty("origin")]
        public PublicEntitlementHistoryInfoOrigin? Origin { get; set; }
        /// <summary>Reason for this entitlement history entry.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>The sku of entitlement</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>History update time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>The reminder use count of a consumable entitlement.</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
        /// <summary>Changed use count.</summary>
        [JsonProperty("useCountChange")]
        public int? UseCountChange { get; set; }
        /// <summary>The owner id of entitlement</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PublicEntitlementHistoryInfoAction
    {
        [EnumMember(Value = "DECREMENT")]
        DECREMENT,
        [EnumMember(Value = "DISABLE")]
        DISABLE,
        [EnumMember(Value = "ENABLE")]
        ENABLE,
        [EnumMember(Value = "GRANT")]
        GRANT,
        [EnumMember(Value = "REVOKE")]
        REVOKE,
        [EnumMember(Value = "SELL_BACK")]
        SELLBACK,
        [EnumMember(Value = "UPDATE")]
        UPDATE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PublicEntitlementHistoryInfoClazz
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PublicEntitlementHistoryInfoOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>Metadata associated with a public entitlement operation.</summary>
    public class PublicEntitlementMetadata
    {
        /// <summary>Source operation that triggered this entitlement action.</summary>
        [JsonProperty("operationSource")]
        public PublicEntitlementMetadataOperationSource? OperationSource { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum PublicEntitlementMetadataOperationSource
    {
        [EnumMember(Value = "INVENTORY")]
        INVENTORY
    }

    /// <summary>Purchase condition that must be met before a user can buy an item.</summary>
    public class PurchaseCondition
    {
        /// <summary>Condition groups, the operator for condition group is 'or'</summary>
        [JsonProperty("conditionGroups")]
        public List<ConditionGroup>? ConditionGroups { get; set; }
    }

    /// <summary>Request to create or update a purchase condition for an item.</summary>
    public class PurchaseConditionUpdate
    {
        /// <summary>Updated purchase condition to apply to the item.</summary>
        [JsonProperty("purchaseCondition")]
        public PurchaseCondition? PurchaseCondition { get; set; }
    }

    /// <summary>Count of a specific item purchased by a user.</summary>
    public class PurchasedItemCount
    {
        /// <summary>Number of times users have purchased this item.</summary>
        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    /// <summary>Recurring subscription configuration for an item, including billing cycle and trial settings.</summary>
    public class Recurring
    {
        /// <summary>Recurring cycle</summary>
        [JsonProperty("cycle")]
        public RecurringCycle Cycle { get; set; }
        /// <summary>Fixed free days, 0 means not set</summary>
        [JsonProperty("fixedFreeDays")]
        public int FixedFreeDays { get; set; }
        /// <summary>Fixed trial cycles, 0 means not set</summary>
        [JsonProperty("fixedTrialCycles")]
        public int FixedTrialCycles { get; set; }
        /// <summary>Recurring grace days, retry recurring charge within configured days if charge fail, default 7</summary>
        [JsonProperty("graceDays")]
        public int GraceDays { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RecurringCycle
    {
        [EnumMember(Value = "MONTHLY")]
        MONTHLY,
        [EnumMember(Value = "QUARTERLY")]
        QUARTERLY,
        [EnumMember(Value = "WEEKLY")]
        WEEKLY,
        [EnumMember(Value = "YEARLY")]
        YEARLY
    }

    /// <summary>Result of a recurring subscription charge attempt.</summary>
    public class RecurringChargeResult
    {
        /// <summary>Code for fail to trigger</summary>
        [JsonProperty("code")]
        public string? Code { get; set; }
        /// <summary>Detail for fail to trigger</summary>
        [JsonProperty("detail")]
        public string? Detail { get; set; }
        /// <summary>Triggered or not</summary>
        [JsonProperty("triggered")]
        public bool Triggered { get; set; }
    }

    /// <summary>Item that can be granted through campaign code redemption.</summary>
    public class RedeemableItem
    {
        /// <summary>Extra subscription days if the item is a subscription, 0 by default</summary>
        [JsonProperty("extraSubscriptionDays")]
        public int? ExtraSubscriptionDays { get; set; }
        /// <summary>The redeemable item id</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>The redeemable item name</summary>
        [JsonProperty("itemName")]
        public string ItemName { get; set; }
        /// <summary>The redeemable item quantity, 1 for default</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
    }

    /// <summary>Historical record of a code redemption event.</summary>
    public class RedeemHistoryInfo
    {
        /// <summary>Unique identifier of the campaign this code belongs to.</summary>
        [JsonProperty("campaignId")]
        public string CampaignId { get; set; }
        /// <summary>Redemption code used in this redemption event.</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Timestamp when the redemption record was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for this redemption history record.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Order number generated from this redemption.</summary>
        [JsonProperty("orderNo")]
        public string? OrderNo { get; set; }
        /// <summary>Timestamp of code redemption. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("redeemedAt")]
        public string? RedeemedAt { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Redeem user id</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Cursor-paginated list of code redemption history records.</summary>
    public class RedeemHistoryPagingSlicedResult
    {
        /// <summary>List of redemption history records on this page.</summary>
        [JsonProperty("data")]
        public List<RedeemHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Request to redeem a campaign code.</summary>
    public class RedeemRequest
    {
        /// <summary>The code for campaign</summary>
        [JsonProperty("code")]
        public string Code { get; set; }
        /// <summary>Order number to associate with this redemption.</summary>
        [JsonProperty("orderNo")]
        public string? OrderNo { get; set; }
    }

    /// <summary>Result of a campaign code redemption.</summary>
    public class RedeemResult
    {
        /// <summary>Redeemed items</summary>
        [JsonProperty("items")]
        public List<RedeemableItem>? Items { get; set; }
    }

    /// <summary>Request to update region pricing data for one or more items.</summary>
    public class RegionDataChange
    {
        /// <summary>List of item identifiers to update region data for.</summary>
        [JsonProperty("itemIdentities")]
        public List<string>? ItemIdentities { get; set; }
        /// <summary>Type of identifier used in the itemIdentities list.</summary>
        [JsonProperty("itemIdentityType")]
        public RegionDataChangeItemIdentityType ItemIdentityType { get; set; }
        /// <summary>Region data map, key is region, value is region data list (This map will override existing keys instead of entire map)</summary>
        [JsonProperty("regionData")]
        public Dictionary<string, List<RegionDataItem>>? RegionData { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RegionDataChangeItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    /// <summary>Pricing and availability data for an item in a specific region.</summary>
    public class RegionDataItem
    {
        /// <summary>ISO 4217 currency code for this region's pricing.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Namespace that defines the currency.</summary>
        [JsonProperty("currencyNamespace")]
        public string CurrencyNamespace { get; set; }
        /// <summary>Type of currency (real money or virtual).</summary>
        [JsonProperty("currencyType")]
        public RegionDataItemCurrencyType CurrencyType { get; set; }
        /// <summary>Discount amount, min is 0, max is price</summary>
        [JsonProperty("discountAmount")]
        public int? DiscountAmount { get; set; }
        /// <summary>Discount expire date time</summary>
        [JsonProperty("discountExpireAt")]
        public string? DiscountExpireAt { get; set; }
        /// <summary>Discount percentage，default is 0, if this value is not 0, it will override the discountAmount</summary>
        [JsonProperty("discountPercentage")]
        public int? DiscountPercentage { get; set; }
        /// <summary>Timestamp when the discounted price becomes available for purchase. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("discountPurchaseAt")]
        public string? DiscountPurchaseAt { get; set; }
        /// <summary>Price after applying the discount.</summary>
        [JsonProperty("discountedPrice")]
        public int? DiscountedPrice { get; set; }
        /// <summary>Timestamp when this price expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("expireAt")]
        public string? ExpireAt { get; set; }
        /// <summary>Item price. Set to 0 for free items, or -1 for dynamic pricing.</summary>
        [JsonProperty("price")]
        public int? Price { get; set; }
        /// <summary>Timestamp when the item becomes available for purchase. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("purchaseAt")]
        public string? PurchaseAt { get; set; }
        /// <summary>Trial price, required while fixedTrialCycles set, should &gt;=0 and &lt;= price, default same as trialPrice</summary>
        [JsonProperty("trialPrice")]
        public int? TrialPrice { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RegionDataItemCurrencyType
    {
        [EnumMember(Value = "REAL")]
        REAL,
        [EnumMember(Value = "VIRTUAL")]
        VIRTUAL
    }

    /// <summary>Region data DTO Object, it's used when create/update item</summary>
    public class RegionDataItemDTO
    {
        /// <summary>ISO 4217 currency code for this region's pricing.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Namespace that defines the currency.</summary>
        [JsonProperty("currencyNamespace")]
        public string CurrencyNamespace { get; set; }
        /// <summary>Type of currency (real money or virtual).</summary>
        [JsonProperty("currencyType")]
        public RegionDataItemDTOCurrencyType CurrencyType { get; set; }
        /// <summary>Discount amount, min is 0, max is price</summary>
        [JsonProperty("discountAmount")]
        public int? DiscountAmount { get; set; }
        /// <summary>Discount expire date time</summary>
        [JsonProperty("discountExpireAt")]
        public string? DiscountExpireAt { get; set; }
        /// <summary>Discount percentage，default is 0, if this value is not 0, it will override the discountAmount</summary>
        [JsonProperty("discountPercentage")]
        public int? DiscountPercentage { get; set; }
        /// <summary>Timestamp when the discounted price becomes available for purchase. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("discountPurchaseAt")]
        public string? DiscountPurchaseAt { get; set; }
        /// <summary>Timestamp when this price expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("expireAt")]
        public string? ExpireAt { get; set; }
        /// <summary>Item price. Set to 0 for free items, or -1 for dynamic pricing.</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>Timestamp when the item becomes available for purchase. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("purchaseAt")]
        public string? PurchaseAt { get; set; }
        /// <summary>Trial price, required while fixedTrialCycles set, should &gt;=0 and &lt;= price, default same as trialPrice</summary>
        [JsonProperty("trialPrice")]
        public int? TrialPrice { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RegionDataItemDTOCurrencyType
    {
        [EnumMember(Value = "REAL")]
        REAL,
        [EnumMember(Value = "VIRTUAL")]
        VIRTUAL
    }

    /// <summary>Record of an HTTP request made during an operation, including timing and response.</summary>
    public class RequestHistory
    {
        /// <summary>Timestamp of the outgoing request. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("requestTime")]
        public string? RequestTime { get; set; }
        /// <summary>Response body returned for this request.</summary>
        [JsonProperty("responseBody")]
        public Dictionary<string, object>? ResponseBody { get; set; }
        /// <summary>Timestamp when the response arrived. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("responseTime")]
        public string? ResponseTime { get; set; }
        /// <summary>Outcome status of the request.</summary>
        [JsonProperty("status")]
        public RequestHistoryStatus? Status { get; set; }
        /// <summary>HTTP status code returned by the request.</summary>
        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RequestHistoryStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "PENDING")]
        PENDING,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>System requirements for running an application.</summary>
    public class Requirement
    {
        /// <summary>Additional requirements, maximum 255 characters.</summary>
        [JsonProperty("additionals")]
        public string? Additionals { get; set; }
        /// <summary>DirectX version, max length is 255</summary>
        [JsonProperty("directXVersion")]
        public string? DirectXVersion { get; set; }
        /// <summary>Disk space, max length is 255</summary>
        [JsonProperty("diskSpace")]
        public string? DiskSpace { get; set; }
        /// <summary>Graphics, max length is 255</summary>
        [JsonProperty("graphics")]
        public string? Graphics { get; set; }
        /// <summary>Requirement tier. Valid values: minimum, recommended.</summary>
        [JsonProperty("label")]
        public string Label { get; set; }
        /// <summary>OS version, max length is 255</summary>
        [JsonProperty("osVersion")]
        public string? OsVersion { get; set; }
        /// <summary>Processor, max length is 255</summary>
        [JsonProperty("processor")]
        public string? Processor { get; set; }
        /// <summary>RAM, max length is 255</summary>
        [JsonProperty("ram")]
        public string? Ram { get; set; }
        /// <summary>Sound card, max length is 255</summary>
        [JsonProperty("soundCard")]
        public string? SoundCard { get; set; }
    }

    /// <summary>Request to reset a background job to a specific time.</summary>
    public class ResetJobRequest
    {
        /// <summary>The steam app id whose polling cursor is reset. Optional while the namespace serves a single steam app, required once multiple app ids is enabled: a reset triggers replay and re-fulfillment, so it is never fanned out across every app implicitly</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Steam env</summary>
        [JsonProperty("env")]
        public ResetJobRequestEnv? Env { get; set; }
        /// <summary>Timestamp to reset the job's last run time to. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("lastTime")]
        public string? LastTime { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ResetJobRequestEnv
    {
        [EnumMember(Value = "LIVE")]
        LIVE,
        [EnumMember(Value = "SANDBOX")]
        SANDBOX
    }

    /// <summary>Revocation configuration for a namespace, covering entitlement and wallet revocation behavior.</summary>
    public class RevocationConfigInfo
    {
        [JsonProperty("entitlement")]
        public EntitlementRevocationConfig? Entitlement { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        [JsonProperty("wallet")]
        public WalletRevocationConfig? Wallet { get; set; }
    }

    /// <summary>Request to update revocation configuration for a namespace.</summary>
    public class RevocationConfigUpdate
    {
        /// <summary>Entitlement revocation configuration.</summary>
        [JsonProperty("entitlement")]
        public EntitlementRevocationConfig? Entitlement { get; set; }
        /// <summary>Wallet revocation configuration.</summary>
        [JsonProperty("wallet")]
        public WalletRevocationConfig? Wallet { get; set; }
    }

    /// <summary>Error details from a revocation operation.</summary>
    public class RevocationError
    {
        /// <summary>Error code</summary>
        [JsonProperty("code")]
        public int? Code { get; set; }
        /// <summary>HTTP status code returned by the revocation operation.</summary>
        [JsonProperty("httpStatus")]
        public int? HttpStatus { get; set; }
        /// <summary>Error message</summary>
        [JsonProperty("message")]
        public string? Message { get; set; }
    }

    /// <summary>Historical record of a revocation operation.</summary>
    public class RevocationHistoryInfo
    {
        /// <summary>Timestamp when the revocation record was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>List of wallet credit revocations in this transaction.</summary>
        [JsonProperty("creditRevocations")]
        public List<CreditRevocation>? CreditRevocations { get; set; }
        /// <summary>List of entitlement revocations in this transaction.</summary>
        [JsonProperty("entitlementRevocations")]
        public List<EntitlementRevocation>? EntitlementRevocations { get; set; }
        /// <summary>Unique identifier for this revocation history record.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>List of item revocations in this transaction.</summary>
        [JsonProperty("itemRevocations")]
        public List<ItemRevocation>? ItemRevocations { get; set; }
        /// <summary>Additional metadata for this revocation.</summary>
        [JsonProperty("meta")]
        public Dictionary<string, object>? Meta { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Errors that occurred during this revocation.</summary>
        [JsonProperty("revocationErrors")]
        public List<RevocationError>? RevocationErrors { get; set; }
        /// <summary>List of revocation entries processed in this transaction.</summary>
        [JsonProperty("revokeEntries")]
        public List<RevokeEntry>? RevokeEntries { get; set; }
        /// <summary>Source that triggered this revocation.</summary>
        [JsonProperty("source")]
        public string? Source { get; set; }
        /// <summary>Overall status of this revocation.</summary>
        [JsonProperty("status")]
        public RevocationHistoryInfoStatus? Status { get; set; }
        /// <summary>TransactionId, Order No, DLC Order No.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevocationHistoryInfoStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Cursor-paginated list of revocation history records.</summary>
    public class RevocationHistoryPagingSlicedResult
    {
        /// <summary>List of revocation history records on this page.</summary>
        [JsonProperty("data")]
        public List<RevocationHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Plugin configuration for the revocation extension point.</summary>
    public class RevocationPluginConfigInfo
    {
        /// <summary>AccelByte app extension configuration.</summary>
        [JsonProperty("appConfig")]
        public AppConfig? AppConfig { get; set; }
        /// <summary>Custom gRPC extension configuration.</summary>
        [JsonProperty("customConfig")]
        public PublicCustomConfigInfo? CustomConfig { get; set; }
        /// <summary>Extension type that controls how the revocation plugin is called.</summary>
        [JsonProperty("extendType")]
        public RevocationPluginConfigInfoExtendType? ExtendType { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevocationPluginConfigInfoExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>Request to update the revocation plugin configuration.</summary>
    public class RevocationPluginConfigUpdate
    {
        /// <summary>AccelByte app extension configuration.</summary>
        [JsonProperty("appConfig")]
        public AppConfig? AppConfig { get; set; }
        /// <summary>Custom gRPC extension configuration.</summary>
        [JsonProperty("customConfig")]
        public BaseCustomConfig? CustomConfig { get; set; }
        /// <summary>Extension type that controls how the revocation plugin is called.</summary>
        [JsonProperty("extendType")]
        public RevocationPluginConfigUpdateExtendType ExtendType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevocationPluginConfigUpdateExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>Request to revoke entitlements, items, or wallet credits from a user.</summary>
    public class RevocationRequest
    {
        /// <summary>Source meta info, like DLC transaction id, order no.</summary>
        [JsonProperty("meta")]
        public Dictionary<string, object>? Meta { get; set; }
        /// <summary>Reason for revoking the entries.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Unique request ID for idempotency; the service rejects duplicate IDs received within 24 hours.</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>List of entries to revoke.</summary>
        [JsonProperty("revokeEntries")]
        public List<RevokeEntry>? RevokeEntries { get; set; }
        /// <summary>Revoke source</summary>
        [JsonProperty("source")]
        public RevocationRequestSource? Source { get; set; }
        /// <summary>Transaction id: DLC Order No, Order No. This is for external reference id , use request_id for idempotent request</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevocationRequestSource
    {
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "ORDER")]
        ORDER,
        [EnumMember(Value = "OTHER")]
        OTHER
    }

    /// <summary>Result of a revocation operation.</summary>
    public class RevocationResult
    {
        /// <summary>List of wallet credit revocations.</summary>
        [JsonProperty("creditRevocations")]
        public List<CreditRevocation>? CreditRevocations { get; set; }
        /// <summary>List of entitlement revocations.</summary>
        [JsonProperty("entitlementRevocations")]
        public List<EntitlementRevocation>? EntitlementRevocations { get; set; }
        /// <summary>Revocation history id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>True if request id is already processed and return the existing result</summary>
        [JsonProperty("isReplayed")]
        public bool? IsReplayed { get; set; }
        /// <summary>List of item revocations.</summary>
        [JsonProperty("itemRevocations")]
        public List<ItemRevocation>? ItemRevocations { get; set; }
        /// <summary>Revocation request id</summary>
        [JsonProperty("requestId")]
        public string? RequestId { get; set; }
        /// <summary>Revocation status</summary>
        [JsonProperty("status")]
        public RevocationResultStatus Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevocationResultStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Currency revocation details for a wallet debit.</summary>
    public class RevokeCurrency
    {
        /// <summary>Origin of the wallet balance to debit.</summary>
        [JsonProperty("balanceOrigin")]
        public RevokeCurrencyBalanceOrigin? BalanceOrigin { get; set; }
        /// <summary>ISO 4217 currency code of the wallet to debit.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Currency namespace</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevokeCurrencyBalanceOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>Entitlement revocation details.</summary>
    public class RevokeEntitlement
    {
        /// <summary>Unique identifier of the entitlement to revoke.</summary>
        [JsonProperty("entitlementId")]
        public string? EntitlementId { get; set; }
    }

    /// <summary>Payload specifying an entitlement to revoke and the quantity.</summary>
    public class RevokeEntitlementPayload
    {
        /// <summary>Number of uses or quantity to revoke.</summary>
        [JsonProperty("count")]
        public int? Count { get; set; }
        /// <summary>Unique identifier of the entitlement to revoke.</summary>
        [JsonProperty("entitlementId")]
        public string EntitlementId { get; set; }
    }

    /// <summary>A single revocation entry specifying what to revoke.</summary>
    public class RevokeEntry
    {
        /// <summary>Currency to revoke from the user's wallet.</summary>
        [JsonProperty("currency")]
        public RevokeCurrency? Currency { get; set; }
        /// <summary>Entitlement to revoke from the user.</summary>
        [JsonProperty("entitlement")]
        public RevokeEntitlement? Entitlement { get; set; }
        /// <summary>Item to revoke from the user.</summary>
        [JsonProperty("item")]
        public RevokeItem? Item { get; set; }
        /// <summary>Revoke quantity</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Revoke entry type</summary>
        [JsonProperty("type")]
        public RevokeEntryType? Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevokeEntryType
    {
        [EnumMember(Value = "CURRENCY")]
        CURRENCY,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    /// <summary>Result of revoking a fulfillment transaction.</summary>
    public class RevokeFulfillmentV2Result
    {
        /// <summary>List of wallet credit revocations.</summary>
        [JsonProperty("creditRevocations")]
        public List<CreditRevocation>? CreditRevocations { get; set; }
        /// <summary>List of entitlement revocations.</summary>
        [JsonProperty("entitlementRevocations")]
        public List<EntitlementRevocation>? EntitlementRevocations { get; set; }
        /// <summary>Revocation history id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>List of item revocations.</summary>
        [JsonProperty("itemRevocations")]
        public List<ItemRevocation>? ItemRevocations { get; set; }
        /// <summary>Item</summary>
        [JsonProperty("items")]
        public List<FulfillmentItem> Items { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Current state of the revocation.</summary>
        [JsonProperty("state")]
        public RevokeFulfillmentV2ResultState State { get; set; }
        /// <summary>Additional information about the revocation state.</summary>
        [JsonProperty("stateInfo")]
        public FulfillmentStateInfo StateInfo { get; set; }
        /// <summary>Unique identifier of the transaction under revocation.</summary>
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevokeFulfillmentV2ResultState
    {
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "FULFILL_FAILED")]
        FULFILLFAILED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED
    }

    /// <summary>Item revocation details specifying which item and origin to revoke.</summary>
    public class RevokeItem
    {
        /// <summary>Platform origin used to filter which entitlements to revoke.</summary>
        [JsonProperty("entitlementOrigin")]
        public RevokeItemEntitlementOrigin? EntitlementOrigin { get; set; }
        /// <summary>Identifier for the item to revoke.</summary>
        [JsonProperty("itemIdentity")]
        public string? ItemIdentity { get; set; }
        /// <summary>Type of identifier provided in itemIdentity.</summary>
        [JsonProperty("itemIdentityType")]
        public RevokeItemItemIdentityType? ItemIdentityType { get; set; }
        /// <summary>Balance origin used to select which wallet balance to debit.</summary>
        [JsonProperty("origin")]
        public RevokeItemOrigin? Origin { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevokeItemEntitlementOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevokeItemItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevokeItemOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    /// <summary>Summary of a single item revocation outcome.</summary>
    public class RevokeItemSummary
    {
        /// <summary>Unique identifier of the revoked item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>SKU of the revoked item.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Type of the revoked item.</summary>
        [JsonProperty("itemType")]
        public string? ItemType { get; set; }
        /// <summary>Status of this item revocation.</summary>
        [JsonProperty("revokeStatus")]
        public RevokeItemSummaryRevokeStatus? RevokeStatus { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevokeItemSummaryRevokeStatus
    {
        [EnumMember(Value = "COMPLETED")]
        COMPLETED,
        [EnumMember(Value = "SKIPPED")]
        SKIPPED
    }

    /// <summary>Result of a revocation operation.</summary>
    public class RevokeResult
    {
        /// <summary>List of item revocation summaries.</summary>
        [JsonProperty("revokeItemSummaries")]
        public List<RevokeItemSummary>? RevokeItemSummaries { get; set; }
        [JsonProperty("reward")]
        public PlatformReward? Reward { get; set; }
        /// <summary>Overall status of the revocation.</summary>
        [JsonProperty("status")]
        public RevokeResultStatus? Status { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RevokeResultStatus
    {
        [EnumMember(Value = "COMPLETED")]
        COMPLETED,
        [EnumMember(Value = "SKIPPED")]
        SKIPPED
    }

    /// <summary>Request to revoke use counts from a consumable entitlement.</summary>
    public class RevokeUseCountRequest
    {
        /// <summary>Reason for revoking the use counts.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Number of uses to revoke.</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    /// <summary>Condition and reward items associated with an event-triggered reward.</summary>
    public class RewardCondition
    {
        /// <summary>Condition expression that triggers the reward.</summary>
        [JsonProperty("condition")]
        public string? Condition { get; set; }
        /// <summary>Name identifying this reward condition.</summary>
        [JsonProperty("conditionName")]
        public string? ConditionName { get; set; }
        /// <summary>Event name that triggers this reward condition.</summary>
        [JsonProperty("eventName")]
        public string? EventName { get; set; }
        /// <summary>List of items granted when this reward condition is met.</summary>
        [JsonProperty("rewardItems")]
        public List<RewardItem>? RewardItems { get; set; }
    }

    /// <summary>Request to create a reward definition triggered by platform events.</summary>
    public class RewardCreate
    {
        /// <summary>Description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Event topic to listen to</summary>
        [JsonProperty("eventTopic")]
        public string EventTopic { get; set; }
        /// <summary>Maximum total number of times this reward may be granted.</summary>
        [JsonProperty("maxAwarded")]
        public int? MaxAwarded { get; set; }
        /// <summary>Maximum number of times this reward may be granted to a single user.</summary>
        [JsonProperty("maxAwardedPerUser")]
        public int? MaxAwardedPerUser { get; set; }
        /// <summary>JSONPath expression to extract the namespace from the event data; defaults to the event's namespace.</summary>
        [JsonProperty("namespaceExpression")]
        public string? NamespaceExpression { get; set; }
        /// <summary>Unique code identifying this reward definition.</summary>
        [JsonProperty("rewardCode")]
        public string RewardCode { get; set; }
        /// <summary>List of reward condition</summary>
        [JsonProperty("rewardConditions")]
        public List<RewardCondition>? RewardConditions { get; set; }
        /// <summary>JSONPath expression to extract the user ID from the event data; defaults to the ID in the JWT.</summary>
        [JsonProperty("userIdExpression")]
        public string? UserIdExpression { get; set; }
    }

    /// <summary>Reward definition triggered by platform events, including conditions and items.</summary>
    public class RewardInfo
    {
        /// <summary>Timestamp when the reward was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Event topic to listen to</summary>
        [JsonProperty("eventTopic")]
        public string EventTopic { get; set; }
        /// <summary>Maximum total number of times this reward may be granted.</summary>
        [JsonProperty("maxAwarded")]
        public int? MaxAwarded { get; set; }
        /// <summary>Maximum number of times this reward may be granted to a single user.</summary>
        [JsonProperty("maxAwardedPerUser")]
        public int? MaxAwardedPerUser { get; set; }
        /// <summary>Reward namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>JSONPath expression to extract the namespace from the event data; defaults to the event's namespace.</summary>
        [JsonProperty("namespaceExpression")]
        public string? NamespaceExpression { get; set; }
        /// <summary>Unique code identifying this reward definition.</summary>
        [JsonProperty("rewardCode")]
        public string? RewardCode { get; set; }
        /// <summary>List of reward condition</summary>
        [JsonProperty("rewardConditions")]
        public List<RewardCondition>? RewardConditions { get; set; }
        /// <summary>Unique identifier for this reward.</summary>
        [JsonProperty("rewardId")]
        public string RewardId { get; set; }
        /// <summary>Timestamp when the reward was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>JSONPath expression to extract the user ID from the event data; defaults to the ID in the JWT.</summary>
        [JsonProperty("userIdExpression")]
        public string? UserIdExpression { get; set; }
    }

    /// <summary>Item granted as part of a reward.</summary>
    public class RewardItem
    {
        /// <summary>Duration in days for time-limited entitlements.</summary>
        [JsonProperty("duration")]
        public int? Duration { get; set; }
        /// <summary>Date when the entitlement expires. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Type of identifier used to reference the item.</summary>
        [JsonProperty("identityType")]
        public RewardItemIdentityType? IdentityType { get; set; }
        /// <summary>Unique identifier of the item to grant.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Quantity of the item to grant.</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>SKU of the item to grant.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RewardItemIdentityType
    {
        [EnumMember(Value = "ITEM_ID")]
        ITEMID,
        [EnumMember(Value = "ITEM_SKU")]
        ITEMSKU
    }

    /// <summary>Result of migrating reward entitlements to updated item definitions.</summary>
    public class RewardMigrationResult
    {
        /// <summary>Unique identifier of the migrated item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Total number of entitlements to migrate.</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Failed reason</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>SKU of the migrated item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Status of migration,SUCCESS FAIL</summary>
        [JsonProperty("status")]
        public RewardMigrationResultStatus? Status { get; set; }
        /// <summary>It includes:  the count of update no origin entitlement to designated origin  the count of fulfill not enough entitlement</summary>
        [JsonProperty("syncedCount")]
        public int? SyncedCount { get; set; }
        /// <summary>List of entitlement IDs that were successfully migrated.</summary>
        [JsonProperty("syncedEntitlementIds")]
        public List<string>? SyncedEntitlementIds { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum RewardMigrationResultStatus
    {
        [EnumMember(Value = "FAIL")]
        FAIL,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Cursor-paginated list of rewards.</summary>
    public class RewardPagingSlicedResult
    {
        /// <summary>List of reward records on this page.</summary>
        [JsonProperty("data")]
        public List<RewardInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Request to update a reward definition.</summary>
    public class RewardUpdate
    {
        /// <summary>Description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Event topic to listen to</summary>
        [JsonProperty("eventTopic")]
        public string EventTopic { get; set; }
        /// <summary>Maximum total number of times this reward may be granted.</summary>
        [JsonProperty("maxAwarded")]
        public int? MaxAwarded { get; set; }
        /// <summary>Maximum number of times this reward may be granted to a single user.</summary>
        [JsonProperty("maxAwardedPerUser")]
        public int? MaxAwardedPerUser { get; set; }
        /// <summary>JSONPath expression to extract the namespace from the event data; defaults to the event's namespace.</summary>
        [JsonProperty("namespaceExpression")]
        public string? NamespaceExpression { get; set; }
        /// <summary>Unique code identifying this reward definition.</summary>
        [JsonProperty("rewardCode")]
        public string RewardCode { get; set; }
        /// <summary>List of reward condition</summary>
        [JsonProperty("rewardConditions")]
        public List<RewardCondition>? RewardConditions { get; set; }
        /// <summary>JSONPath expression to extract the user ID from the event data; defaults to the ID in the JWT.</summary>
        [JsonProperty("userIdExpression")]
        public string? UserIdExpression { get; set; }
    }

    /// <summary>Sale price configuration for an item.</summary>
    public class SaleConfig
    {
        /// <summary>Currency code, only allow to use current namespace virtual currency</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Sale price of the item.</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
    }

    /// <summary>A DTO object for creating section API call.</summary>
    public class SectionCreate
    {
        /// <summary>Active, default true</summary>
        [JsonProperty("active")]
        public bool? Active { get; set; }
        /// <summary>Sort order for this section within the view.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Date when this section ends. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Section extension</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Fixed-period rotation configuration. Required when rotation type is FIXED_PERIOD.</summary>
        [JsonProperty("fixedPeriodRotationConfig")]
        public FixedPeriodRotationConfig? FixedPeriodRotationConfig { get; set; }
        /// <summary>Item ids</summary>
        [JsonProperty("items")]
        public List<SectionItem>? Items { get; set; }
        /// <summary>Localization, key language, value localization content</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Section name</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Rotation type, default is NONE</summary>
        [JsonProperty("rotationType")]
        public SectionCreateRotationType? RotationType { get; set; }
        /// <summary>Date when this section starts. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startDate")]
        public string StartDate { get; set; }
        /// <summary>Unique identifier of the view this section belongs to.</summary>
        [JsonProperty("viewId")]
        public string? ViewId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SectionCreateRotationType
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "FIXED_PERIOD")]
        FIXEDPERIOD,
        [EnumMember(Value = "NONE")]
        NONE
    }

    /// <summary>Store section with localized content and item rotation configuration.</summary>
    public class SectionInfo
    {
        /// <summary>Whether this section is currently active.</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Only exists when rotation type is FIX_PERIOD or CUSTOM</summary>
        [JsonProperty("currentRotationExpireAt")]
        public string? CurrentRotationExpireAt { get; set; }
        /// <summary>Current rotation item infos</summary>
        [JsonProperty("currentRotationItems")]
        public List<ItemInfo>? CurrentRotationItems { get; set; }
        /// <summary>description info</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Sort order for this section within the view.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Date when this section ends. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Customized section properties</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Localization-specific extended properties.</summary>
        [JsonProperty("localExt")]
        public Dictionary<string, object>? LocalExt { get; set; }
        /// <summary>Long-form description of the section.</summary>
        [JsonProperty("longDescription")]
        public string? LongDescription { get; set; }
        /// <summary>Display name of the section.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Unique identifier for this section.</summary>
        [JsonProperty("sectionId")]
        public string SectionId { get; set; }
        /// <summary>Date when this section starts. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startDate")]
        public string StartDate { get; set; }
        /// <summary>Title of the section.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>Updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier of the view this section belongs to.</summary>
        [JsonProperty("viewId")]
        public string ViewId { get; set; }
    }

    /// <summary>Item displayed within a store section.</summary>
    public class SectionItem
    {
        /// <summary>Unique identifier for the item.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>SKU of the item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
    }

    /// <summary>Cursor-paginated list of store sections.</summary>
    public class SectionPagingSlicedResult
    {
        /// <summary>List of section records on this page.</summary>
        [JsonProperty("data")]
        public List<FullSectionInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Plugin configuration for the section content extension point.</summary>
    public class SectionPluginConfigInfo
    {
        /// <summary>AccelByte app extension configuration.</summary>
        [JsonProperty("appConfig")]
        public AppConfig? AppConfig { get; set; }
        /// <summary>Custom gRPC extension configuration.</summary>
        [JsonProperty("customConfig")]
        public PublicCustomConfigInfo? CustomConfig { get; set; }
        /// <summary>Extension type that controls how the section plugin is called.</summary>
        [JsonProperty("extendType")]
        public SectionPluginConfigInfoExtendType? ExtendType { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SectionPluginConfigInfoExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>Request to update the section plugin configuration.</summary>
    public class SectionPluginConfigUpdate
    {
        /// <summary>AccelByte app extension configuration.</summary>
        [JsonProperty("appConfig")]
        public AppConfig? AppConfig { get; set; }
        /// <summary>Custom gRPC extension configuration.</summary>
        [JsonProperty("customConfig")]
        public BaseCustomConfig? CustomConfig { get; set; }
        /// <summary>Extension type that controls how the section plugin is called.</summary>
        [JsonProperty("extendType")]
        public SectionPluginConfigUpdateExtendType ExtendType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SectionPluginConfigUpdateExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>A DTO object for updating section API call.</summary>
    public class SectionUpdate
    {
        /// <summary>Active, default true</summary>
        [JsonProperty("active")]
        public bool? Active { get; set; }
        /// <summary>Sort order for this section within the view.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Date when this section ends. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        /// <summary>Section extension</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Fixed-period rotation configuration. Required when rotation type is FIXED_PERIOD.</summary>
        [JsonProperty("fixedPeriodRotationConfig")]
        public FixedPeriodRotationConfig? FixedPeriodRotationConfig { get; set; }
        /// <summary>Updated list of items for this section.</summary>
        [JsonProperty("items")]
        public List<SectionItem>? Items { get; set; }
        /// <summary>Localization, key language, value localization content</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>Section name</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Rotation type, default is NONE</summary>
        [JsonProperty("rotationType")]
        public SectionUpdateRotationType? RotationType { get; set; }
        /// <summary>Date when this section starts. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("startDate")]
        public string StartDate { get; set; }
        /// <summary>Unique identifier of the view this section belongs to.</summary>
        [JsonProperty("viewId")]
        public string? ViewId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SectionUpdateRotationType
    {
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "FIXED_PERIOD")]
        FIXEDPERIOD,
        [EnumMember(Value = "NONE")]
        NONE
    }

    /// <summary>Simplified DLC reward item with basic identification.</summary>
    public class SimpleDLCRewardItem
    {
        /// <summary>Display name of the DLC reward item.</summary>
        [JsonProperty("itemName")]
        public string? ItemName { get; set; }
    }

    /// <summary>Simplified entitlement record with essential fields.</summary>
    public class SimpleEntitlement
    {
        /// <summary>Unique identifier for the entitlement.</summary>
        [JsonProperty("entitlementId")]
        public string? EntitlementId { get; set; }
        /// <summary>Campaign or grant code that created this entitlement.</summary>
        [JsonProperty("grantedCode")]
        public string? GrantedCode { get; set; }
        /// <summary>Unique identifier of the item this entitlement grants.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>Namespace where the item is defined.</summary>
        [JsonProperty("itemNamespace")]
        public string? ItemNamespace { get; set; }
        /// <summary>Display name of the entitlement.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Platform origin that granted this entitlement.</summary>
        [JsonProperty("origin")]
        public string? Origin { get; set; }
        /// <summary>SKU of the item this entitlement grants.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Remaining use count for consumable entitlements.</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
    }

    /// <summary>Simplified DLC ownership record for a user.</summary>
    public class SimpleUserDLC
    {
        /// <summary>Unique identifier of the DLC.</summary>
        [JsonProperty("dlcId")]
        public string? DlcId { get; set; }
    }

    /// <summary>Reward content granted from a DLC entitlement.</summary>
    public class SimpleUserDLCRewardContent
    {
        /// <summary>Currency reward granted by this DLC.</summary>
        [JsonProperty("currency")]
        public PlatformRewardCurrency? Currency { get; set; }
        /// <summary>Item reward granted by this DLC.</summary>
        [JsonProperty("item")]
        public SimpleDLCRewardItem? Item { get; set; }
        /// <summary>Timestamp of DLC item acquisition. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("obtainedAt")]
        public string? ObtainedAt { get; set; }
        /// <summary>Quantity if type is ITEM, amount if type is CURRENCY</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
        /// <summary>Reward type</summary>
        [JsonProperty("type")]
        public SimpleUserDLCRewardContentType? Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SimpleUserDLCRewardContentType
    {
        [EnumMember(Value = "CURRENCY")]
        CURRENCY,
        [EnumMember(Value = "ITEM")]
        ITEM
    }

    /// <summary>Response containing the reward contents from a user's DLC entitlements.</summary>
    public class SimpleUserDLCRewardContentsResponse
    {
        /// <summary>List of DLC reward content records.</summary>
        [JsonProperty("data")]
        public List<SimpleUserDLCRewardContent>? Data { get; set; }
    }

    /// <summary>Simplified wallet record showing balance for a currency.</summary>
    public class SimpleWallet
    {
        /// <summary>Total wallet balance.</summary>
        [JsonProperty("balance")]
        public long? Balance { get; set; }
        /// <summary>Origin of the wallet balance.</summary>
        [JsonProperty("balanceOrigin")]
        public string? BalanceOrigin { get; set; }
        /// <summary>ISO 4217 currency code for this wallet.</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>List of time-limited balance entries for this wallet.</summary>
        [JsonProperty("timeLimitedBalances")]
        public List<TimeLimitedBalance>? TimeLimitedBalances { get; set; }
        /// <summary>Unique identifier for this wallet.</summary>
        [JsonProperty("walletId")]
        public string? WalletId { get; set; }
    }

    /// <summary>Media slide for an item's gallery, such as a screenshot or video.</summary>
    public class Slide
    {
        /// <summary>Alt text for the slide image.</summary>
        [JsonProperty("alt")]
        public string? Alt { get; set; }
        /// <summary>URL of the preview image for this slide.</summary>
        [JsonProperty("previewUrl")]
        public string? PreviewUrl { get; set; }
        /// <summary>URL of the thumbnail for this slide.</summary>
        [JsonProperty("thumbnailUrl")]
        public string? ThumbnailUrl { get; set; }
        /// <summary>Slide type</summary>
        [JsonProperty("type")]
        public SlideType? Type { get; set; }
        /// <summary>URL of the full-size media asset.</summary>
        [JsonProperty("url")]
        public string? Url { get; set; }
        /// <summary>Source platform or provider for the video.</summary>
        [JsonProperty("videoSource")]
        public SlideVideoSource? VideoSource { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SlideType
    {
        [EnumMember(Value = "image")]
        Image,
        [EnumMember(Value = "video")]
        Video
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SlideVideoSource
    {
        [EnumMember(Value = "generic")]
        Generic,
        [EnumMember(Value = "vimeo")]
        Vimeo,
        [EnumMember(Value = "youtube")]
        Youtube
    }

    /// <summary>Stackable entitlement with accumulated use count.</summary>
    public class StackableEntitlementInfo
    {
        /// <summary>AppId if entitlement is an app</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>AppType if entitlement is an app</summary>
        [JsonProperty("appType")]
        public StackableEntitlementInfoAppType? AppType { get; set; }
        /// <summary>Entitlement class</summary>
        [JsonProperty("clazz")]
        public StackableEntitlementInfoClazz Clazz { get; set; }
        /// <summary>Entitlement collection id</summary>
        [JsonProperty("collectionId")]
        public string? CollectionId { get; set; }
        /// <summary>Entitlement created at</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Entitlement end date</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Entitlement features</summary>
        [JsonProperty("features")]
        public List<string>? Features { get; set; }
        /// <summary>Entitlement granted at</summary>
        [JsonProperty("grantedAt")]
        public string? GrantedAt { get; set; }
        /// <summary>GrantedCode, the granted code</summary>
        [JsonProperty("grantedCode")]
        public string? GrantedCode { get; set; }
        /// <summary>Entitlement id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>ItemId of the entitlement</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>ItemNamespace for the purchased item</summary>
        [JsonProperty("itemNamespace")]
        public string ItemNamespace { get; set; }
        /// <summary>Item details snapshot recorded at entitlement grant time.</summary>
        [JsonProperty("itemSnapshot")]
        public ItemSnapshot? ItemSnapshot { get; set; }
        /// <summary>Entitlement name</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Entitlement namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Whether entitlement have origin</summary>
        [JsonProperty("noOrigin")]
        public bool? NoOrigin { get; set; }
        /// <summary>Entitlement origin</summary>
        [JsonProperty("origin")]
        public StackableEntitlementInfoOrigin? Origin { get; set; }
        /// <summary>Whether this entitlement is available on the current platform.</summary>
        [JsonProperty("platformAvailable")]
        public bool? PlatformAvailable { get; set; }
        /// <summary>Sku for purchased item</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Entitlement source</summary>
        [JsonProperty("source")]
        public StackableEntitlementInfoSource? Source { get; set; }
        /// <summary>Whether the CONSUMABLE entitlement is stackable</summary>
        [JsonProperty("stackable")]
        public bool? Stackable { get; set; }
        /// <summary>CONSUMABLE entitlement stacked use count</summary>
        [JsonProperty("stackedUseCount")]
        public int? StackedUseCount { get; set; }
        /// <summary>Entitlement start date</summary>
        [JsonProperty("startDate")]
        public string? StartDate { get; set; }
        /// <summary>Entitlement status</summary>
        [JsonProperty("status")]
        public StackableEntitlementInfoStatus Status { get; set; }
        /// <summary>StoreId of the item, published store if omitted</summary>
        [JsonProperty("storeId")]
        public string? StoreId { get; set; }
        /// <summary>Entitlement type</summary>
        [JsonProperty("type")]
        public StackableEntitlementInfoType? Type { get; set; }
        /// <summary>Entitlement updated at</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>UseCount for entitlement</summary>
        [JsonProperty("useCount")]
        public int? UseCount { get; set; }
        /// <summary>UserId for this entitlement</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StackableEntitlementInfoAppType
    {
        [EnumMember(Value = "DEMO")]
        DEMO,
        [EnumMember(Value = "DLC")]
        DLC,
        [EnumMember(Value = "GAME")]
        GAME,
        [EnumMember(Value = "SOFTWARE")]
        SOFTWARE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StackableEntitlementInfoClazz
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CODE")]
        CODE,
        [EnumMember(Value = "ENTITLEMENT")]
        ENTITLEMENT,
        [EnumMember(Value = "LOOTBOX")]
        LOOTBOX,
        [EnumMember(Value = "MEDIA")]
        MEDIA,
        [EnumMember(Value = "OPTIONBOX")]
        OPTIONBOX,
        [EnumMember(Value = "SUBSCRIPTION")]
        SUBSCRIPTION
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StackableEntitlementInfoOrigin
    {
        [EnumMember(Value = "Epic")]
        Epic,
        [EnumMember(Value = "GooglePlay")]
        GooglePlay,
        [EnumMember(Value = "IOS")]
        IOS,
        [EnumMember(Value = "Nintendo")]
        Nintendo,
        [EnumMember(Value = "Oculus")]
        Oculus,
        [EnumMember(Value = "Other")]
        Other,
        [EnumMember(Value = "Playstation")]
        Playstation,
        [EnumMember(Value = "Steam")]
        Steam,
        [EnumMember(Value = "System")]
        System,
        [EnumMember(Value = "Twitch")]
        Twitch,
        [EnumMember(Value = "Xbox")]
        Xbox
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StackableEntitlementInfoSource
    {
        [EnumMember(Value = "ACHIEVEMENT")]
        ACHIEVEMENT,
        [EnumMember(Value = "GIFT")]
        GIFT,
        [EnumMember(Value = "IAP")]
        IAP,
        [EnumMember(Value = "OTHER")]
        OTHER,
        [EnumMember(Value = "PROMOTION")]
        PROMOTION,
        [EnumMember(Value = "PURCHASE")]
        PURCHASE,
        [EnumMember(Value = "REDEEM_CODE")]
        REDEEMCODE,
        [EnumMember(Value = "REFERRAL_BONUS")]
        REFERRALBONUS,
        [EnumMember(Value = "REWARD")]
        REWARD
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StackableEntitlementInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "CONSUMED")]
        CONSUMED,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "SOLD")]
        SOLD
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum StackableEntitlementInfoType
    {
        [EnumMember(Value = "CONSUMABLE")]
        CONSUMABLE,
        [EnumMember(Value = "DURABLE")]
        DURABLE
    }

    public class SteamAbnormalTransactionPagingSlicedResult { }

    /// <summary>Steam achievement identifier and unlock value.</summary>
    public class SteamAchievement
    {
        /// <summary>Steam achievement ID.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Achievement unlock value (1 to unlock, 0 to lock).</summary>
        [JsonProperty("value")]
        public long? Value { get; set; }
    }

    /// <summary>A DTO object for unlock steam achievement API</summary>
    public class SteamAchievementUpdateRequest
    {
        /// <summary>List of achievements to update.</summary>
        [JsonProperty("achievements")]
        public List<SteamAchievement>? Achievements { get; set; }
        /// <summary>the steam app id the achievement belongs to. Optional while the namespace serves a single steam app, required once multiple app ids is enabled</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Steam user ID to update achievements for.</summary>
        [JsonProperty("steamUserId")]
        public string? SteamUserId { get; set; }
    }

    /// <summary>Request to sync Steam DLC entitlements for a user.</summary>
    public class SteamDLCSyncRequest
    {
        /// <summary>Steam app ID. Deprecated.</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Steam ID of the user</summary>
        [JsonProperty("steamId")]
        public string SteamId { get; set; }
    }

    /// <summary>Steam IAP configuration for a namespace.</summary>
    public class SteamIAPConfig
    {
        /// <summary>Steam application ID.</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        [JsonProperty("appIds")]
        public List<string>? AppIds { get; set; }
        /// <summary>Timestamp when the configuration was created. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        [JsonProperty("effectiveAppIds")]
        public List<string>? EffectiveAppIds { get; set; }
        [JsonProperty("enableMultipleAppIds")]
        public bool? EnableMultipleAppIds { get; set; }
        /// <summary>Steam environment. Valid values: LIVE, SANDBOX.</summary>
        [JsonProperty("env")]
        public SteamIAPConfigEnv? Env { get; set; }
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Steam publisher authentication key for validating IAP transactions.</summary>
        [JsonProperty("publisherAuthenticationKey")]
        public string? PublisherAuthenticationKey { get; set; }
        /// <summary>Record version number for optimistic concurrency control.</summary>
        [JsonProperty("rvn")]
        public int? Rvn { get; set; }
        /// <summary>Sync mode for Steam IAP. Valid values: INVENTORY, TRANSACTION.</summary>
        [JsonProperty("syncMode")]
        public SteamIAPConfigSyncMode? SyncMode { get; set; }
        /// <summary>Timestamp when the configuration was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SteamIAPConfigEnv
    {
        [EnumMember(Value = "LIVE")]
        LIVE,
        [EnumMember(Value = "SANDBOX")]
        SANDBOX
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SteamIAPConfigSyncMode
    {
        [EnumMember(Value = "INVENTORY")]
        INVENTORY,
        [EnumMember(Value = "TRANSACTION")]
        TRANSACTION
    }

    /// <summary>Steam IAP configuration for a namespace, including app ID and publisher authentication key.</summary>
    public class SteamIAPConfigInfo
    {
        /// <summary>Steam app id</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>the allowed steam app ids, only used when enableMultipleAppIds is true</summary>
        [JsonProperty("appIds")]
        public List<string>? AppIds { get; set; }
        /// <summary>whether this namespace serves more than one steam app</summary>
        [JsonProperty("enableMultipleAppIds")]
        public bool? EnableMultipleAppIds { get; set; }
        /// <summary>Steam env</summary>
        [JsonProperty("env")]
        public SteamIAPConfigInfoEnv? Env { get; set; }
        /// <summary>arbitrary JSON metadata, returned as stored and omitted when never set. Not interpreted here and has no schema; may contain keys written by other clients, so check presence and type before reading. Example: {"appIdNames":{"480320":"Nebula Drift","570840":"Nebula Drift: Outlands"}}</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Steam publisher authentication key</summary>
        [JsonProperty("publisherAuthenticationKey")]
        public string PublisherAuthenticationKey { get; set; }
        /// <summary>Steam sync mode</summary>
        [JsonProperty("syncMode")]
        public SteamIAPConfigInfoSyncMode? SyncMode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SteamIAPConfigInfoEnv
    {
        [EnumMember(Value = "LIVE")]
        LIVE,
        [EnumMember(Value = "SANDBOX")]
        SANDBOX
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SteamIAPConfigInfoSyncMode
    {
        [EnumMember(Value = "INVENTORY")]
        INVENTORY,
        [EnumMember(Value = "TRANSACTION")]
        TRANSACTION
    }

    /// <summary>Configuration request for Steam IAP integration, specifying the app ID and publisher authentication key.</summary>
    public class SteamIAPConfigRequest
    {
        /// <summary>Unique identifier for the Steam application.</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>appIds</summary>
        [JsonProperty("appIds")]
        public List<string>? AppIds { get; set; }
        /// <summary>enableMultipleAppIds</summary>
        [JsonProperty("enableMultipleAppIds")]
        public bool? EnableMultipleAppIds { get; set; }
        /// <summary>Steam env, required if sync mode is inventory</summary>
        [JsonProperty("env")]
        public SteamIAPConfigRequestEnv? Env { get; set; }
        /// <summary>ext</summary>
        [JsonProperty("ext")]
        public Dictionary<string, object>? Ext { get; set; }
        /// <summary>Publisher authentication key used to verify Steam IAP transactions.</summary>
        [JsonProperty("publisherAuthenticationKey")]
        public string? PublisherAuthenticationKey { get; set; }
        /// <summary>Steam sync mode, default is INVENTORY</summary>
        [JsonProperty("syncMode")]
        public SteamIAPConfigRequestSyncMode? SyncMode { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SteamIAPConfigRequestEnv
    {
        [EnumMember(Value = "LIVE")]
        LIVE,
        [EnumMember(Value = "SANDBOX")]
        SANDBOX
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SteamIAPConfigRequestSyncMode
    {
        [EnumMember(Value = "INVENTORY")]
        INVENTORY,
        [EnumMember(Value = "TRANSACTION")]
        TRANSACTION
    }

    public class SteamReportInfoPagingSlicedResult { }

    /// <summary>Steam report job status and scheduling details.</summary>
    public class SteamReportJobInfo
    {
        /// <summary>The steam app id this cursor belongs to. One row is returned per env per configured app id.</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>The environment in which the report is running.</summary>
        [JsonProperty("env")]
        public SteamReportJobInfoEnv? Env { get; set; }
        /// <summary>The unique identifier (UUID) for the report.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Last start time of the report. Defaults to 1970-01-01T00:00:00Z on the first run.</summary>
        [JsonProperty("lastTime")]
        public string? LastTime { get; set; }
        /// <summary>The AGS namespace associated with the report.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SteamReportJobInfoEnv
    {
        [EnumMember(Value = "LIVE")]
        LIVE,
        [EnumMember(Value = "SANDBOX")]
        SANDBOX
    }

    /// <summary>Request to sync a Steam purchase by transaction ID.</summary>
    public class SteamSyncByTransactionRequest
    {
        /// <summary>The steam app id that owns the order. Optional: it is resolved from the stored order when omitted, and falls back to the namespace default app id</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Unique 64-bit ID for steam order</summary>
        [JsonProperty("orderId")]
        public string OrderId { get; set; }
    }

    /// <summary>Request to sync Steam IAP entitlements for a user.</summary>
    public class SteamSyncRequest
    {
        /// <summary>Steam app id</summary>
        [JsonProperty("appId")]
        public string AppId { get; set; }
        /// <summary>Product price currency</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Language value from language tag. Allowed format: en, en-US. Supported language tags follow RFC5646 and IETF standards.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Product price</summary>
        [JsonProperty("price")]
        public double? Price { get; set; }
        /// <summary>Steamdefid</summary>
        [JsonProperty("productId")]
        public string? ProductId { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Steam ID of the user</summary>
        [JsonProperty("steamId")]
        public string SteamId { get; set; }
    }

    /// <summary>Backup record for a store, including auto-backup status and store identifier.</summary>
    public class StoreBackupInfo
    {
        /// <summary>Whether this backup was created automatically.</summary>
        [JsonProperty("autoBackup")]
        public bool AutoBackup { get; set; }
        /// <summary>Backup created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Backup id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Backup name</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Backup store id</summary>
        [JsonProperty("storeId")]
        public string StoreId { get; set; }
        /// <summary>Backup updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>A DTO object for creating store API call.</summary>
    public class StoreCreate
    {
        /// <summary>Default language, BCP 47 language tag, default is en</summary>
        [JsonProperty("defaultLanguage")]
        public string? DefaultLanguage { get; set; }
        /// <summary>Default region, should be ISO3166-1 alpha-2 two letter, default is US</summary>
        [JsonProperty("defaultRegion")]
        public string? DefaultRegion { get; set; }
        /// <summary>Description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Languages, BCP 47 language tag</summary>
        [JsonProperty("supportedLanguages")]
        public List<string>? SupportedLanguages { get; set; }
        /// <summary>Store supported regions, should be ISO3166-1 alpha-2 two letter</summary>
        [JsonProperty("supportedRegions")]
        public List<string>? SupportedRegions { get; set; }
        /// <summary>Title, it should starts and ends with alphabets uppercase/lowercase or numeric, allowed separators ',.- and white-space, max length is 127</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Details of a store configuration, including language, region, and publication status.</summary>
    public class StoreInfo
    {
        /// <summary>Store created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Default language for the store, used when a locale-specific version is unavailable.</summary>
        [JsonProperty("defaultLanguage")]
        public string DefaultLanguage { get; set; }
        /// <summary>Default region for the store, used when a region-specific price is unavailable.</summary>
        [JsonProperty("defaultRegion")]
        public string DefaultRegion { get; set; }
        /// <summary>Store description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Whether the store is published and visible to players.</summary>
        [JsonProperty("published")]
        public bool Published { get; set; }
        /// <summary>Store published time</summary>
        [JsonProperty("publishedTime")]
        public string? PublishedTime { get; set; }
        /// <summary>Unique identifier for the store.</summary>
        [JsonProperty("storeId")]
        public string StoreId { get; set; }
        /// <summary>Store supported language</summary>
        [JsonProperty("supportedLanguages")]
        public List<string> SupportedLanguages { get; set; }
        /// <summary>Store supported regions</summary>
        [JsonProperty("supportedRegions")]
        public List<string> SupportedRegions { get; set; }
        /// <summary>Store title</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>Store updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>A DTO object for updating store API call.</summary>
    public class StoreUpdate
    {
        /// <summary>Default language, BCP 47 language tag</summary>
        [JsonProperty("defaultLanguage")]
        public string? DefaultLanguage { get; set; }
        /// <summary>Default region, should be ISO3166-1 alpha-2 two letter</summary>
        [JsonProperty("defaultRegion")]
        public string? DefaultRegion { get; set; }
        /// <summary>Description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Languages, BCP 47 language tag</summary>
        [JsonProperty("supportedLanguages")]
        public List<string>? SupportedLanguages { get; set; }
        /// <summary>Store supported regions, should be ISO3166-1 alpha-2 two letter</summary>
        [JsonProperty("supportedRegions")]
        public List<string>? SupportedRegions { get; set; }
        /// <summary>Title, it should starts and ends with alphabets uppercase/lowercase or numeric, allowed separators ',.- and white-space, max length is 127</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }

    /// <summary>Event from the payment event stream.</summary>
    public class StreamEvent
    {
        [JsonProperty("body")]
        public StreamEventBody? Body { get; set; }
        /// <summary>Domain that generated the event.</summary>
        [JsonProperty("eventDomain")]
        public string? EventDomain { get; set; }
        /// <summary>Source service that emitted the event.</summary>
        [JsonProperty("eventSource")]
        public string? EventSource { get; set; }
        /// <summary>Type of event emitted.</summary>
        [JsonProperty("eventType")]
        public string? EventType { get; set; }
        /// <summary>Version number of the event schema.</summary>
        [JsonProperty("eventVersion")]
        public int? EventVersion { get; set; }
        /// <summary>Unique identifier for the event.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Timestamp when the event occurred. Format: ISO 8601.</summary>
        [JsonProperty("timestamp")]
        public string? Timestamp { get; set; }
    }

    /// <summary>Body of a payment stream event containing purchase details.</summary>
    public class StreamEventBody
    {
        /// <summary>Account identifier associated with the purchase.</summary>
        [JsonProperty("account")]
        public string? Account { get; set; }
        [JsonProperty("additionalData")]
        public EventAdditionalData? AdditionalData { get; set; }
        /// <summary>Original title name of the purchased item before any localization.</summary>
        [JsonProperty("originalTitleName")]
        public string? OriginalTitleName { get; set; }
        /// <summary>SKU of the payment product purchased.</summary>
        [JsonProperty("paymentProductSKU")]
        public string? PaymentProductSKU { get; set; }
        /// <summary>Date and time of the purchase. Format: ISO 8601.</summary>
        [JsonProperty("purchaseDate")]
        public string? PurchaseDate { get; set; }
        /// <summary>Unique identifier of the source order line item.</summary>
        [JsonProperty("sourceOrderItemId")]
        public string? SourceOrderItemId { get; set; }
        /// <summary>Display name of the purchased title.</summary>
        [JsonProperty("titleName")]
        public string? TitleName { get; set; }
    }

    /// <summary>A DTO object for updating stripe config.</summary>
    public class StripeConfig
    {
        /// <summary>Payment methods allowed when creating a payment intent.</summary>
        [JsonProperty("allowedPaymentMethodTypes")]
        public List<string>? AllowedPaymentMethodTypes { get; set; }
        /// <summary>Publishable key, max length is 4096</summary>
        [JsonProperty("publishableKey")]
        public string? PublishableKey { get; set; }
        /// <summary>Secret key, max length is 4096</summary>
        [JsonProperty("secretKey")]
        public string? SecretKey { get; set; }
        /// <summary>Webhook secret max length is 4096</summary>
        [JsonProperty("webhookSecret")]
        public string? WebhookSecret { get; set; }
    }

    /// <summary>Available price for a sub-item, including item details and quantity.</summary>
    public class SubItemAvailablePrice
    {
        /// <summary>Current discounted price per item</summary>
        [JsonProperty("discountedPrice")]
        public int DiscountedPrice { get; set; }
        /// <summary>Unique identifier for the item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Display name of the item.</summary>
        [JsonProperty("itemName")]
        public string ItemName { get; set; }
        /// <summary>SKU of the item.</summary>
        [JsonProperty("itemSku")]
        public string ItemSku { get; set; }
        /// <summary>Whether owns this durable item id, consumable item is always false or null.</summary>
        [JsonProperty("owned")]
        public bool? Owned { get; set; }
        /// <summary>Full price per item</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>Number of units available at this price.</summary>
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }
    }

    /// <summary>Subscription eligibility status for an item.</summary>
    public class Subscribable
    {
        /// <summary>Whether the item is available for subscription.</summary>
        [JsonProperty("subscribable")]
        public bool SubscribableValue { get; set; }
    }

    /// <summary>Request to create a subscription for an item.</summary>
    public class SubscribeRequest
    {
        /// <summary>Currency code, should match currency code in item region data</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Unique identifier for the item to subscribe to.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Language value from language tag. Allowed format: en, en-US. Supported language tags follow RFC5646 and IETF standards.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Custom return URL for real payments. Users are redirected to this URL after payment completes.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Subscription source</summary>
        [JsonProperty("source")]
        public string? Source { get; set; }
    }

    /// <summary>Record of a subscription lifecycle event, capturing the operator and timestamps.</summary>
    public class SubscriptionActivityInfo
    {
        /// <summary>Subscription action</summary>
        [JsonProperty("action")]
        public SubscriptionActivityInfoAction Action { get; set; }
        /// <summary>Subscription already charged cycle</summary>
        [JsonProperty("chargedCycles")]
        public int ChargedCycles { get; set; }
        /// <summary>Timestamp when the activity record was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Subscription current cycle number</summary>
        [JsonProperty("currentCycle")]
        public int CurrentCycle { get; set; }
        /// <summary>Subscription grant days, negative indicates decrease</summary>
        [JsonProperty("grantDays")]
        public int? GrantDays { get; set; }
        /// <summary>Subscription in fixed cycle trial or not</summary>
        [JsonProperty("inFixedCycleTrial")]
        public bool? InFixedCycleTrial { get; set; }
        /// <summary>Subscription in fixed free days or not</summary>
        [JsonProperty("inFixedFreeDays")]
        public bool? InFixedFreeDays { get; set; }
        /// <summary>Subscription namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>User or system that performed the subscription action.</summary>
        [JsonProperty("operator")]
        public string Operator { get; set; }
        /// <summary>Subscription action reason</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Subscription subscribed by</summary>
        [JsonProperty("subscribedBy")]
        public SubscriptionActivityInfoSubscribedBy SubscribedBy { get; set; }
        /// <summary>Unique identifier for the subscription.</summary>
        [JsonProperty("subscriptionId")]
        public string SubscriptionId { get; set; }
        /// <summary>Subscription already trialed cycles if exist</summary>
        [JsonProperty("trialedCycles")]
        public int? TrialedCycles { get; set; }
        /// <summary>Timestamp when the activity record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Subscription user id</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SubscriptionActivityInfoAction
    {
        [EnumMember(Value = "CANCEL")]
        CANCEL,
        [EnumMember(Value = "CHANGE_BILLING_ACCOUNT")]
        CHANGEBILLINGACCOUNT,
        [EnumMember(Value = "GRANT_DAYS")]
        GRANTDAYS,
        [EnumMember(Value = "IMMEDIATE_CANCEL")]
        IMMEDIATECANCEL,
        [EnumMember(Value = "RESUBSCRIBE")]
        RESUBSCRIBE,
        [EnumMember(Value = "SUBSCRIBE")]
        SUBSCRIBE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SubscriptionActivityInfoSubscribedBy
    {
        [EnumMember(Value = "PLATFORM")]
        PLATFORM,
        [EnumMember(Value = "USER")]
        USER
    }

    /// <summary>Paginated result containing subscription activity records.</summary>
    public class SubscriptionActivityPagingSlicedResult
    {
        /// <summary>List of subscription activity records in the current page.</summary>
        [JsonProperty("data")]
        public List<SubscriptionActivityInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Full details of a user subscription, including billing cycle, status, and payment information.</summary>
    public class SubscriptionInfo
    {
        /// <summary>Saved payment method used for recurring charges.</summary>
        [JsonProperty("billingAccount")]
        public BillingAccount? BillingAccount { get; set; }
        /// <summary>Current charge status of the subscription. Valid values: CHARGED, CHARGE_FAILED, NEVER, RECURRING_CHARGING, SETUP.</summary>
        [JsonProperty("chargeStatus")]
        public SubscriptionInfoChargeStatus ChargeStatus { get; set; }
        /// <summary>Already charged cycles</summary>
        [JsonProperty("chargedCycles")]
        public int? ChargedCycles { get; set; }
        /// <summary>Timestamp when the subscription was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Currency code used for subscription billing.</summary>
        [JsonProperty("currency")]
        public CurrencySummary? Currency { get; set; }
        /// <summary>Current billing cycle number.</summary>
        [JsonProperty("currentCycle")]
        public int? CurrentCycle { get; set; }
        /// <summary>End date of the current billing period. Format: ISO 8601.</summary>
        [JsonProperty("currentPeriodEnd")]
        public string? CurrentPeriodEnd { get; set; }
        /// <summary>Start date of the current billing period. Format: ISO 8601.</summary>
        [JsonProperty("currentPeriodStart")]
        public string? CurrentPeriodStart { get; set; }
        /// <summary>description</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>End date time if exist, at current it's not used</summary>
        [JsonProperty("end")]
        public string? End { get; set; }
        /// <summary>Granted entitlement summary</summary>
        [JsonProperty("entitlements")]
        public List<EntitlementSummary>? Entitlements { get; set; }
        /// <summary>Is first subscribe, will enjoy trial if trial available if it's first time subscribe</summary>
        [JsonProperty("firstSubscribe")]
        public bool? FirstSubscribe { get; set; }
        /// <summary>Unique identifier for the subscription.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Whether in fixed cycle trial</summary>
        [JsonProperty("inFixedCycleTrial")]
        public bool InFixedCycleTrial { get; set; }
        /// <summary>Whether in fixed free days</summary>
        [JsonProperty("inFixedFreeDays")]
        public bool InFixedFreeDays { get; set; }
        /// <summary>Unique identifier for the subscribed item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Snapshot of the item details at the time of subscription.</summary>
        [JsonProperty("itemSnapshot")]
        public ItemSnapshot? ItemSnapshot { get; set; }
        /// <summary>Created language</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Date of the next scheduled billing charge. Format: ISO 8601.</summary>
        [JsonProperty("nextBillingDate")]
        public string? NextBillingDate { get; set; }
        /// <summary>Whether user paid from the subscription start</summary>
        [JsonProperty("paid")]
        public bool? Paid { get; set; }
        /// <summary>Whether need to go to payment station for payment</summary>
        [JsonProperty("paymentFlowRequired")]
        public bool PaymentFlowRequired { get; set; }
        /// <summary>Order number of the most recent payment transaction.</summary>
        [JsonProperty("paymentOrderNo")]
        public string? PaymentOrderNo { get; set; }
        /// <summary>URL of the payment station for processing payments.</summary>
        [JsonProperty("paymentStationUrl")]
        public string? PaymentStationUrl { get; set; }
        /// <summary>Normal price</summary>
        [JsonProperty("price")]
        public int? Price { get; set; }
        /// <summary>Recurring billing configuration for the subscription.</summary>
        [JsonProperty("recurring")]
        public Recurring Recurring { get; set; }
        /// <summary>Created region</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
        /// <summary>Payment retry attempted</summary>
        [JsonProperty("retryAttempted")]
        public int? RetryAttempted { get; set; }
        /// <summary>Payment returnUrl for payment station</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
        /// <summary>Is sandbox mode</summary>
        [JsonProperty("sandbox")]
        public bool? Sandbox { get; set; }
        /// <summary>Item SKU associated with the subscription.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Source that initiated the subscription.</summary>
        [JsonProperty("source")]
        public string? Source { get; set; }
        /// <summary>Start date time, it will record the first time subscribed</summary>
        [JsonProperty("start")]
        public string? Start { get; set; }
        /// <summary>Current status of the subscription. Valid values: ACTIVE, CANCELLED, EXPIRED, INIT.</summary>
        [JsonProperty("status")]
        public SubscriptionInfoStatus Status { get; set; }
        /// <summary>Subscribed date time</summary>
        [JsonProperty("subscribedAt")]
        public string? SubscribedAt { get; set; }
        /// <summary>Subscribed by PLATFORM(system granted) or USER(subscribed by userself)</summary>
        [JsonProperty("subscribedBy")]
        public SubscriptionInfoSubscribedBy? SubscribedBy { get; set; }
        /// <summary>Display title of the subscribed item.</summary>
        [JsonProperty("title")]
        public string? Title { get; set; }
        /// <summary>Price during the trial period.</summary>
        [JsonProperty("trialPrice")]
        public int? TrialPrice { get; set; }
        /// <summary>Already trialed cycles if exist fixedCycleTrial</summary>
        [JsonProperty("trialedCycles")]
        public int? TrialedCycles { get; set; }
        /// <summary>Reason provided when the user unsubscribed.</summary>
        [JsonProperty("unsubscribeReason")]
        public string? UnsubscribeReason { get; set; }
        /// <summary>Unsubscribed date time</summary>
        [JsonProperty("unsubscribedAt")]
        public string? UnsubscribedAt { get; set; }
        /// <summary>Timestamp when the subscription was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID of the subscriber.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SubscriptionInfoChargeStatus
    {
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CHARGE_FAILED")]
        CHARGEFAILED,
        [EnumMember(Value = "NEVER")]
        NEVER,
        [EnumMember(Value = "RECURRING_CHARGING")]
        RECURRINGCHARGING,
        [EnumMember(Value = "SETUP")]
        SETUP
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SubscriptionInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "CANCELLED")]
        CANCELLED,
        [EnumMember(Value = "EXPIRED")]
        EXPIRED,
        [EnumMember(Value = "INIT")]
        INIT
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SubscriptionInfoSubscribedBy
    {
        [EnumMember(Value = "PLATFORM")]
        PLATFORM,
        [EnumMember(Value = "USER")]
        USER
    }

    /// <summary>Paginated result containing subscription records.</summary>
    public class SubscriptionPagingSlicedResult
    {
        /// <summary>List of subscription records in the current page.</summary>
        [JsonProperty("data")]
        public List<SubscriptionInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Summary of a user subscription, including billing period, item, and status.</summary>
    public class SubscriptionSummary
    {
        /// <summary>End date of the current billing period. Format: ISO 8601.</summary>
        [JsonProperty("currentPeriodEnd")]
        public string? CurrentPeriodEnd { get; set; }
        /// <summary>Start date of the current billing period. Format: ISO 8601.</summary>
        [JsonProperty("currentPeriodStart")]
        public string? CurrentPeriodStart { get; set; }
        /// <summary>Subscription id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Unique identifier for the subscribed item.</summary>
        [JsonProperty("itemId")]
        public string ItemId { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Item SKU associated with the subscription.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Current status of the subscription. Valid values: ACTIVE, CANCELLED, EXPIRED, INIT.</summary>
        [JsonProperty("status")]
        public SubscriptionSummaryStatus Status { get; set; }
        /// <summary>Subscribed by PLATFORM(system granted) or USER(subscribed by userself)</summary>
        [JsonProperty("subscribedBy")]
        public SubscriptionSummarySubscribedBy? SubscribedBy { get; set; }
        /// <summary>AccelByte user ID of the subscriber.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SubscriptionSummaryStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "CANCELLED")]
        CANCELLED,
        [EnumMember(Value = "EXPIRED")]
        EXPIRED,
        [EnumMember(Value = "INIT")]
        INIT
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum SubscriptionSummarySubscribedBy
    {
        [EnumMember(Value = "PLATFORM")]
        PLATFORM,
        [EnumMember(Value = "USER")]
        USER
    }

    /// <summary>Tax calculation result for a payment, including the tax amount and state.</summary>
    public class TaxResult
    {
        /// <summary>If enable tax</summary>
        [JsonProperty("enableTax")]
        public bool? EnableTax { get; set; }
        /// <summary>Human-readable formatted tax amount.</summary>
        [JsonProperty("formattedTax")]
        public string? FormattedTax { get; set; }
        /// <summary>State or region used for tax calculation.</summary>
        [JsonProperty("state")]
        public string? State { get; set; }
        /// <summary>Calculated tax amount.</summary>
        [JsonProperty("tax")]
        public int? Tax { get; set; }
    }

    /// <summary>Result of a configuration test operation.</summary>
    public class TestResult
    {
        /// <summary>Error message</summary>
        [JsonProperty("msg")]
        public string? Msg { get; set; }
        /// <summary>Whether the configuration test passed.</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>Request to create a third-party subscription group.</summary>
    public class ThirdPartySubscriptionGroupCreate
    {
        /// <summary>Subscription group sku, allowed characters from a-zA-Z0-9_:- and start/end in alphanumeric, max length is 32</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
    }

    /// <summary>Details of a third-party subscription group.</summary>
    public class ThirdPartySubscriptionGroupInfo
    {
        /// <summary>Subscription group sku, unique identification</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
    }

    /// <summary>Ownership record for a third-party subscription.</summary>
    public class ThirdPartySubscriptionOwnership
    {
        /// <summary>Ownership</summary>
        [JsonProperty("owned")]
        public bool Owned { get; set; }
    }

    /// <summary>Request to create a tier within a third-party subscription group.</summary>
    public class ThirdPartySubscriptionTierCreate
    {
        /// <summary>SKU of the subscription group this tier belongs to.</summary>
        [JsonProperty("groupSku")]
        public string? GroupSku { get; set; }
        /// <summary>Tier sku, allowed characters from a-zA-Z0-9_:- and start/end in alphanumeric, max length is 32</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
    }

    /// <summary>Details of a tier within a third-party subscription group.</summary>
    public class ThirdPartySubscriptionTierInfo
    {
        /// <summary>SKU of the subscription group this tier belongs to.</summary>
        [JsonProperty("groupSku")]
        public string? GroupSku { get; set; }
        /// <summary>Tier sku</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
    }

    /// <summary>Historical transaction record for a third-party subscription.</summary>
    public class ThirdPartySubscriptionTransactionHistoryInfo
    {
        /// <summary>Created time</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Subscription current expired time</summary>
        [JsonProperty("expiredAt")]
        public string? ExpiredAt { get; set; }
        /// <summary>Unique Id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>The userId of the third party subscription</summary>
        [JsonProperty("lastTransactionId")]
        public string? LastTransactionId { get; set; }
        /// <summary>The namespace of the third party subscription</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>User or system that triggered the transaction.</summary>
        [JsonProperty("operator")]
        public string? Operator { get; set; }
        /// <summary>Reason for the transaction, such as renewal or cancellation.</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Status of the transaction.</summary>
        [JsonProperty("status")]
        public ThirdPartySubscriptionTransactionHistoryInfoStatus Status { get; set; }
        /// <summary>Unique identifier for the subscription product.</summary>
        [JsonProperty("subscriptionProductId")]
        public string? SubscriptionProductId { get; set; }
        /// <summary>Unique identifier for the third-party subscription.</summary>
        [JsonProperty("thirdPartySubscriptionId")]
        public string ThirdPartySubscriptionId { get; set; }
        /// <summary>Updated time</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>The userId of the third party subscription</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ThirdPartySubscriptionTransactionHistoryInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "BILLING_RETRY_PERIOD")]
        BILLINGRETRYPERIOD,
        [EnumMember(Value = "CANCELED")]
        CANCELED,
        [EnumMember(Value = "EXPIRED")]
        EXPIRED,
        [EnumMember(Value = "IN_GRACE_PERIOD")]
        INGRACEPERIOD,
        [EnumMember(Value = "ON_HOLD")]
        ONHOLD,
        [EnumMember(Value = "PAUSED")]
        PAUSED,
        [EnumMember(Value = "PENDING")]
        PENDING,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN
    }

    /// <summary>Paginated result containing third-party subscription transaction history records.</summary>
    public class ThirdPartySubscriptionTransactionHistoryPagingSlicedResult
    {
        /// <summary>List of transaction history records in the current page.</summary>
        [JsonProperty("data")]
        public List<ThirdPartySubscriptionTransactionHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Current transaction details for a third-party subscription.</summary>
    public class ThirdPartySubscriptionTransactionInfo
    {
        /// <summary>Subscription whether active</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Created Time</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Third Party Subscription expired date</summary>
        [JsonProperty("expiredAt")]
        public string ExpiredAt { get; set; }
        /// <summary>Unique Id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Unique identifier of the most recent transaction.</summary>
        [JsonProperty("lastTransactionId")]
        public string? LastTransactionId { get; set; }
        /// <summary>Third Party Subscription namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Third Party Subscription original transaction id</summary>
        [JsonProperty("originalTransactionId")]
        public string OriginalTransactionId { get; set; }
        /// <summary>Third Party Subscription platform</summary>
        [JsonProperty("platform")]
        public ThirdPartySubscriptionTransactionInfoPlatform Platform { get; set; }
        /// <summary>Token identifying the third-party subscription purchase.</summary>
        [JsonProperty("purchaseToken")]
        public string? PurchaseToken { get; set; }
        /// <summary>Third Party Subscription expired date</summary>
        [JsonProperty("startAt")]
        public string? StartAt { get; set; }
        /// <summary>Third Party  Subscription status</summary>
        [JsonProperty("status")]
        public ThirdPartySubscriptionTransactionInfoStatus Status { get; set; }
        /// <summary>Third Party Subscription group id</summary>
        [JsonProperty("subscriptionGroupId")]
        public string? SubscriptionGroupId { get; set; }
        /// <summary>Third Party Subscription product id</summary>
        [JsonProperty("subscriptionProductId")]
        public string SubscriptionProductId { get; set; }
        /// <summary>Updated Time</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>Third Party Subscription user</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ThirdPartySubscriptionTransactionInfoPlatform
    {
        [EnumMember(Value = "APPLE")]
        APPLE,
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "GOOGLE")]
        GOOGLE,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PLAYSTATION")]
        PLAYSTATION,
        [EnumMember(Value = "STADIA")]
        STADIA,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "TWITCH")]
        TWITCH,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ThirdPartySubscriptionTransactionInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "BILLING_RETRY_PERIOD")]
        BILLINGRETRYPERIOD,
        [EnumMember(Value = "CANCELED")]
        CANCELED,
        [EnumMember(Value = "EXPIRED")]
        EXPIRED,
        [EnumMember(Value = "IN_GRACE_PERIOD")]
        INGRACEPERIOD,
        [EnumMember(Value = "ON_HOLD")]
        ONHOLD,
        [EnumMember(Value = "PAUSED")]
        PAUSED,
        [EnumMember(Value = "PENDING")]
        PENDING,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN
    }

    /// <summary>Paginated result containing third-party subscription transaction records.</summary>
    public class ThirdPartySubscriptionTransactionPagingSlicedResult
    {
        /// <summary>List of transaction records in the current page.</summary>
        [JsonProperty("data")]
        public List<ThirdPartySubscriptionTransactionInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Third-party subscription information for a user.</summary>
    public class ThirdPartyUserSubscriptionInfo
    {
        /// <summary>User subscription whether active</summary>
        [JsonProperty("active")]
        public bool Active { get; set; }
        /// <summary>Created Time</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>Current Third Party Subscription expired date</summary>
        [JsonProperty("expiredAt")]
        public string ExpiredAt { get; set; }
        /// <summary>Unique Id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Last AGS Third Party Subscription id</summary>
        [JsonProperty("lastTransactionId")]
        public string? LastTransactionId { get; set; }
        /// <summary>Third Party user subscription namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Third Party user subscription platform</summary>
        [JsonProperty("platform")]
        public ThirdPartyUserSubscriptionInfoPlatform Platform { get; set; }
        /// <summary>Current Third Party Subscription start at</summary>
        [JsonProperty("startAt")]
        public string? StartAt { get; set; }
        /// <summary>Current Third Party user Subscription status</summary>
        [JsonProperty("status")]
        public ThirdPartyUserSubscriptionInfoStatus Status { get; set; }
        /// <summary>Current Third Party Subscription group id</summary>
        [JsonProperty("subscriptionGroupId")]
        public string? SubscriptionGroupId { get; set; }
        /// <summary>Current Third Party Subscription product id</summary>
        [JsonProperty("subscriptionProductId")]
        public string SubscriptionProductId { get; set; }
        /// <summary>Updated Time</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>Third Party user subscription user</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ThirdPartyUserSubscriptionInfoPlatform
    {
        [EnumMember(Value = "APPLE")]
        APPLE,
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "GOOGLE")]
        GOOGLE,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PLAYSTATION")]
        PLAYSTATION,
        [EnumMember(Value = "STADIA")]
        STADIA,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "TWITCH")]
        TWITCH,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ThirdPartyUserSubscriptionInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "BILLING_RETRY_PERIOD")]
        BILLINGRETRYPERIOD,
        [EnumMember(Value = "CANCELED")]
        CANCELED,
        [EnumMember(Value = "EXPIRED")]
        EXPIRED,
        [EnumMember(Value = "IN_GRACE_PERIOD")]
        INGRACEPERIOD,
        [EnumMember(Value = "ON_HOLD")]
        ONHOLD,
        [EnumMember(Value = "PAUSED")]
        PAUSED,
        [EnumMember(Value = "PENDING")]
        PENDING,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "UNKNOWN")]
        UNKNOWN
    }

    /// <summary>Paginated result containing third-party user subscription records.</summary>
    public class ThirdPartyUserSubscriptionPagingSlicedResult
    {
        /// <summary>List of third-party user subscription records in the current page.</summary>
        [JsonProperty("data")]
        public List<ThirdPartyUserSubscriptionInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Request to acquire tickets from a ticket booth.</summary>
    public class TicketAcquireRequest
    {
        /// <summary>Number of tickets to acquire.</summary>
        [JsonProperty("count")]
        public int Count { get; set; }
        /// <summary>Order number associated with the ticket acquisition.</summary>
        [JsonProperty("orderNo")]
        public string OrderNo { get; set; }
    }

    /// <summary>Result of a ticket acquisition request.</summary>
    public class TicketAcquireResult
    {
        /// <summary>Acquired values</summary>
        [JsonProperty("values")]
        public List<string>? Values { get; set; }
    }

    /// <summary>Identifier for a ticket booth, including its ID and type.</summary>
    public class TicketBoothID
    {
        /// <summary>Unique identifier for the ticket booth.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Type of ticket booth. Valid values: CAMPAIGN, KEYGROUP.</summary>
        [JsonProperty("type")]
        public TicketBoothIDType Type { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum TicketBoothIDType
    {
        [EnumMember(Value = "CAMPAIGN")]
        CAMPAIGN,
        [EnumMember(Value = "KEYGROUP")]
        KEYGROUP
    }

    /// <summary>Dynamic availability information for a ticket.</summary>
    public class TicketDynamicInfo
    {
        /// <summary>The available sale count, -1 means UNLIMITED</summary>
        [JsonProperty("availableSaleCount")]
        public int AvailableSaleCount { get; set; }
    }

    /// <summary>Request to decrement the sale count of a ticket.</summary>
    public class TicketSaleDecrementRequest
    {
        /// <summary>Order number associated with the sale to decrement.</summary>
        [JsonProperty("orderNo")]
        public string OrderNo { get; set; }
    }

    /// <summary>Request to increment the sale count of a ticket.</summary>
    public class TicketSaleIncrementRequest
    {
        /// <summary>Increment</summary>
        [JsonProperty("count")]
        public int Count { get; set; }
        /// <summary>Order number associated with the sale to increment.</summary>
        [JsonProperty("orderNo")]
        public string OrderNo { get; set; }
    }

    /// <summary>Result of a ticket sale increment operation.</summary>
    public class TicketSaleIncrementResult
    {
        /// <summary>Maximum number of times the ticket may be sold.</summary>
        [JsonProperty("maxSaleCount")]
        public int MaxSaleCount { get; set; }
        /// <summary>Operation result</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>Ownership record with a time limit on the entitlement.</summary>
    public class TimedOwnership
    {
        /// <summary>Date when ownership expires. Format: ISO 8601.</summary>
        [JsonProperty("endDate")]
        public string? EndDate { get; set; }
        /// <summary>Ownership</summary>
        [JsonProperty("owned")]
        public bool Owned { get; set; }
    }

    /// <summary>Wallet balance with an expiry, including balance amount and source.</summary>
    public class TimeLimitedBalance
    {
        /// <summary>Balance amount.</summary>
        [JsonProperty("balance")]
        public long? Balance { get; set; }
        /// <summary>Source of the balance, such as a purchase or grant.</summary>
        [JsonProperty("balanceSource")]
        public string? BalanceSource { get; set; }
        /// <summary>Balance expire time</summary>
        [JsonProperty("expireAt")]
        public string? ExpireAt { get; set; }
    }

    /// <summary>TLS configuration for secure connections, including the root certificate.</summary>
    public class TLSConfig
    {
        /// <summary>Base64-encoded bytes of the root certificate file.</summary>
        [JsonProperty("rootCertFileBytes")]
        public List<string>? RootCertFileBytes { get; set; }
        /// <summary>File name of the root certificate.</summary>
        [JsonProperty("rootCertFileName")]
        public string? RootCertFileName { get; set; }
    }

    /// <summary>Paginated result containing trade action records.</summary>
    public class TradeActionPagingSlicedResult
    {
        /// <summary>List of trade action records in the current page.</summary>
        [JsonProperty("data")]
        public List<TradeChainActionHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>Historical record of a chained trade action transaction.</summary>
    public class TradeChainActionHistoryInfo
    {
        /// <summary>Chained actions</summary>
        [JsonProperty("actions")]
        public List<Action>? Actions { get; set; }
        /// <summary>Additional metadata attached to the trade action.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Status of the whole chained actions</summary>
        [JsonProperty("status")]
        public TradeChainActionHistoryInfoStatus? Status { get; set; }
        /// <summary>Failed reason</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Transaction Id provided by submitter</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>Type defined by submitted</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
        /// <summary>User Ids involved</summary>
        [JsonProperty("userIds")]
        public List<string>? UserIds { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum TradeChainActionHistoryInfoStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "SUCCESS")]
        SUCCESS
    }

    /// <summary>Represents the request to commit a chained trade action.</summary>
    public class TradeChainedActionCommitRequest
    {
        /// <summary>List of actions to execute as part of the chained trade transaction.</summary>
        [JsonProperty("actions")]
        public List<ActionRequest>? Actions { get; set; }
        /// <summary>Additional metadata to attach to the trade transaction.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Whether to perform a pre-check validation before committing the transaction.</summary>
        [JsonProperty("needPreCheck")]
        public bool? NeedPreCheck { get; set; }
        /// <summary>Unique identifier for the transaction.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>Type of the chained trade action.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    /// <summary>Payment trade notification sent when a payment order changes state.</summary>
    public class TradeNotification
    {
        /// <summary>Extra data attached to the notification.</summary>
        [JsonProperty("additionalData")]
        public AdditionalData? AdditionalData { get; set; }
        /// <summary>The time of the order authorised</summary>
        [JsonProperty("authorisedTime")]
        public string? AuthorisedTime { get; set; }
        /// <summary>The time of the order chargeback reversed</summary>
        [JsonProperty("chargebackReversedTime")]
        public string? ChargebackReversedTime { get; set; }
        /// <summary>The time of the order chargeback</summary>
        [JsonProperty("chargebackTime")]
        public string? ChargebackTime { get; set; }
        /// <summary>The time of the order charged</summary>
        [JsonProperty("chargedTime")]
        public string? ChargedTime { get; set; }
        /// <summary>The time of the order created</summary>
        [JsonProperty("createdTime")]
        public string? CreatedTime { get; set; }
        /// <summary>Currency details for the payment order.</summary>
        [JsonProperty("currency")]
        public CurrencySummary Currency { get; set; }
        /// <summary>User custom parameters</summary>
        [JsonProperty("customParameters")]
        public Dictionary<string, object>? CustomParameters { get; set; }
        /// <summary>External order number from the payment provider.</summary>
        [JsonProperty("extOrderNo")]
        public string ExtOrderNo { get; set; }
        /// <summary>External transaction id</summary>
        [JsonProperty("extTxId")]
        public string? ExtTxId { get; set; }
        /// <summary>Optional, external user id, can be the character id</summary>
        [JsonProperty("extUserId")]
        public string? ExtUserId { get; set; }
        /// <summary>Event issued at</summary>
        [JsonProperty("issuedAt")]
        public string IssuedAt { get; set; }
        /// <summary>Additional metadata attached to the notification.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, string>? Metadata { get; set; }
        /// <summary>Namespace which event issues from</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Random string</summary>
        [JsonProperty("nonceStr")]
        public string NonceStr { get; set; }
        /// <summary>Payment-specific data for the order.</summary>
        [JsonProperty("paymentData")]
        public PaymentData? PaymentData { get; set; }
        /// <summary>Payment method used for the order.</summary>
        [JsonProperty("paymentMethod")]
        public string? PaymentMethod { get; set; }
        /// <summary>Fee charged by the payment method.</summary>
        [JsonProperty("paymentMethodFee")]
        public int? PaymentMethodFee { get; set; }
        /// <summary>Internal payment order number.</summary>
        [JsonProperty("paymentOrderNo")]
        public string PaymentOrderNo { get; set; }
        /// <summary>Payment provider that processed the order.</summary>
        [JsonProperty("paymentProvider")]
        public TradeNotificationPaymentProvider PaymentProvider { get; set; }
        /// <summary>Fee charged by the payment provider.</summary>
        [JsonProperty("paymentProviderFee")]
        public int? PaymentProviderFee { get; set; }
        /// <summary>URL of the payment station used for the order.</summary>
        [JsonProperty("paymentStationUrl")]
        public string? PaymentStationUrl { get; set; }
        /// <summary>Payment order price</summary>
        [JsonProperty("price")]
        public int Price { get; set; }
        /// <summary>The time of the order refunded</summary>
        [JsonProperty("refundedTime")]
        public string? RefundedTime { get; set; }
        /// <summary>Payment order sales tax</summary>
        [JsonProperty("salesTax")]
        public int? SalesTax { get; set; }
        /// <summary>Whether the order ran in sandbox mode.</summary>
        [JsonProperty("sandbox")]
        public bool Sandbox { get; set; }
        /// <summary>Optional, unique identity for the item</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Payment order status</summary>
        [JsonProperty("status")]
        public TradeNotificationStatus Status { get; set; }
        /// <summary>Payment order status reason</summary>
        [JsonProperty("statusReason")]
        public string? StatusReason { get; set; }
        /// <summary>Subscription id if exist</summary>
        [JsonProperty("subscriptionId")]
        public string? SubscriptionId { get; set; }
        /// <summary>Subtotal price before taxes and fees.</summary>
        [JsonProperty("subtotalPrice")]
        public int? SubtotalPrice { get; set; }
        /// <summary>Target namespace for the notification, typically the game namespace.</summary>
        [JsonProperty("targetNamespace")]
        public string? TargetNamespace { get; set; }
        /// <summary>Target user ID for the notification, typically the user ID in the game namespace.</summary>
        [JsonProperty("targetUserId")]
        public string? TargetUserId { get; set; }
        /// <summary>Payment total tax</summary>
        [JsonProperty("tax")]
        public int? Tax { get; set; }
        /// <summary>Total price including taxes and fees.</summary>
        [JsonProperty("totalPrice")]
        public int? TotalPrice { get; set; }
        /// <summary>Total tax amount applied to the order.</summary>
        [JsonProperty("totalTax")]
        public int? TotalTax { get; set; }
        /// <summary>Transaction end date time</summary>
        [JsonProperty("txEndTime")]
        public string? TxEndTime { get; set; }
        /// <summary>Notification type: payment</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
        /// <summary>User id in namespace, will be null if there's targetUserId</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        /// <summary>Payment order VAT</summary>
        [JsonProperty("vat")]
        public int? Vat { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum TradeNotificationPaymentProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum TradeNotificationStatus
    {
        [EnumMember(Value = "AUTHORISED")]
        AUTHORISED,
        [EnumMember(Value = "AUTHORISE_FAILED")]
        AUTHORISEFAILED,
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGED")]
        CHARGED,
        [EnumMember(Value = "CHARGE_FAILED")]
        CHARGEFAILED,
        [EnumMember(Value = "DELETED")]
        DELETED,
        [EnumMember(Value = "INIT")]
        INIT,
        [EnumMember(Value = "NOTIFICATION_OF_CHARGEBACK")]
        NOTIFICATIONOFCHARGEBACK,
        [EnumMember(Value = "REFUNDED")]
        REFUNDED,
        [EnumMember(Value = "REFUNDING")]
        REFUNDING,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED,
        [EnumMember(Value = "REQUEST_FOR_INFORMATION")]
        REQUESTFORINFORMATION
    }

    /// <summary>Payment transaction record including provider details, fees, and status.</summary>
    public class Transaction
    {
        [JsonProperty("additionalData")]
        public AdditionalData? AdditionalData { get; set; }
        /// <summary>Transaction amount.</summary>
        [JsonProperty("amount")]
        public int? Amount { get; set; }
        [JsonProperty("currency")]
        public CurrencySummary? Currency { get; set; }
        /// <summary>Message from the external payment provider.</summary>
        [JsonProperty("extMessage")]
        public string? ExtMessage { get; set; }
        /// <summary>Status code returned by the external payment provider.</summary>
        [JsonProperty("extStatusCode")]
        public string? ExtStatusCode { get; set; }
        /// <summary>External transaction ID from the payment provider.</summary>
        [JsonProperty("extTxId")]
        public string? ExtTxId { get; set; }
        /// <summary>Unique identifier for the merchant.</summary>
        [JsonProperty("merchantId")]
        public string? MerchantId { get; set; }
        /// <summary>Whether the service has sent the notification for this transaction.</summary>
        [JsonProperty("notified")]
        public bool? Notified { get; set; }
        [JsonProperty("paymentData")]
        public PaymentData? PaymentData { get; set; }
        /// <summary>Payment method used for the transaction.</summary>
        [JsonProperty("paymentMethod")]
        public string? PaymentMethod { get; set; }
        /// <summary>Fee charged by the payment method.</summary>
        [JsonProperty("paymentMethodFee")]
        public int? PaymentMethodFee { get; set; }
        /// <summary>Fee charged by the payment provider.</summary>
        [JsonProperty("paymentProviderFee")]
        public int? PaymentProviderFee { get; set; }
        /// <summary>Payment provider that processed the transaction.</summary>
        [JsonProperty("provider")]
        public TransactionProvider? Provider { get; set; }
        /// <summary>Sales tax applied to the transaction.</summary>
        [JsonProperty("salesTax")]
        public int? SalesTax { get; set; }
        /// <summary>Status of the transaction. Valid values: FAILED, FINISHED.</summary>
        [JsonProperty("status")]
        public TransactionStatus? Status { get; set; }
        /// <summary>Tax amount applied to the transaction.</summary>
        [JsonProperty("tax")]
        public int? Tax { get; set; }
        /// <summary>Timestamp when the transaction completed. Format: ISO 8601.</summary>
        [JsonProperty("txEndTime")]
        public string? TxEndTime { get; set; }
        /// <summary>Unique identifier for the transaction.</summary>
        [JsonProperty("txId")]
        public string? TxId { get; set; }
        /// <summary>Type of transaction. Valid values: AUTHORISATION, CHARGE, CHARGEBACK, CHARGEBACK_REVERSED, CHARGE_FAILED.</summary>
        [JsonProperty("type")]
        public TransactionType? Type { get; set; }
        /// <summary>VAT amount applied to the transaction.</summary>
        [JsonProperty("vat")]
        public int? Vat { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum TransactionProvider
    {
        [EnumMember(Value = "ADYEN")]
        ADYEN,
        [EnumMember(Value = "ALIPAY")]
        ALIPAY,
        [EnumMember(Value = "CHECKOUT")]
        CHECKOUT,
        [EnumMember(Value = "NEONPAY")]
        NEONPAY,
        [EnumMember(Value = "PAYPAL")]
        PAYPAL,
        [EnumMember(Value = "STRIPE")]
        STRIPE,
        [EnumMember(Value = "WALLET")]
        WALLET,
        [EnumMember(Value = "WXPAY")]
        WXPAY,
        [EnumMember(Value = "XSOLLA")]
        XSOLLA
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum TransactionStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "FINISHED")]
        FINISHED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum TransactionType
    {
        [EnumMember(Value = "AUTHORISATION")]
        AUTHORISATION,
        [EnumMember(Value = "CHARGE")]
        CHARGE,
        [EnumMember(Value = "CHARGEBACK")]
        CHARGEBACK,
        [EnumMember(Value = "CHARGEBACK_REVERSED")]
        CHARGEBACKREVERSED,
        [EnumMember(Value = "CHARGE_FAILED")]
        CHARGEFAILED,
        [EnumMember(Value = "NOTIFICATION_OF_CHARGEBACK")]
        NOTIFICATIONOFCHARGEBACK,
        [EnumMember(Value = "REFUND")]
        REFUND,
        [EnumMember(Value = "REFUND_FAILED")]
        REFUNDFAILED,
        [EnumMember(Value = "REQUEST_FOR_INFORMATION")]
        REQUESTFORINFORMATION
    }

    /// <summary>Breakdown of transaction amounts by wallet and origin.</summary>
    public class TransactionAmountDetails
    {
        /// <summary>Amount used in this part of the transaction.</summary>
        [JsonProperty("amount")]
        public long? Amount { get; set; }
        /// <summary>Timestamp when this balance amount expires. Format: ISO 8601.</summary>
        [JsonProperty("expireAt")]
        public string? ExpireAt { get; set; }
        /// <summary>Origin of the funds used in the transaction.</summary>
        [JsonProperty("origin")]
        public string? Origin { get; set; }
        /// <summary>Unique identifier for the wallet.</summary>
        [JsonProperty("walletId")]
        public string? WalletId { get; set; }
    }

    /// <summary>Twitch IAP configuration for a namespace, including client and organization IDs.</summary>
    public class TwitchIAPConfigInfo
    {
        /// <summary>Twitch client id</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Twitch client secret</summary>
        [JsonProperty("clientSecret")]
        public string? ClientSecret { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Twitch organization Id</summary>
        [JsonProperty("organizationId")]
        public string? OrganizationId { get; set; }
    }

    /// <summary>Configuration request for Twitch IAP integration.</summary>
    public class TwitchIAPConfigRequest
    {
        /// <summary>Twitch client id</summary>
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        /// <summary>Twitch client secret</summary>
        [JsonProperty("clientSecret")]
        public string? ClientSecret { get; set; }
        /// <summary>Twitch organization Id</summary>
        [JsonProperty("organizationId")]
        public string? OrganizationId { get; set; }
    }

    /// <summary>Request to sync Twitch IAP entitlements for a user.</summary>
    public class TwitchSyncRequest
    {
        /// <summary>Unique identifier for the Twitch game.</summary>
        [JsonProperty("gameId")]
        public string? GameId { get; set; }
        /// <summary>Language value from language tag. Allowed format: en, en-US. Supported language tags follow RFC5646 and IETF standards.</summary>
        [JsonProperty("language")]
        public string? Language { get; set; }
        /// <summary>Country value from ISO countries</summary>
        [JsonProperty("region")]
        public string? Region { get; set; }
    }

    /// <summary>Result of a Twitch IAP sync operation.</summary>
    public class TwitchSyncResult
    {
        /// <summary>Status of the IAP order from the sync result.</summary>
        [JsonProperty("iapOrderStatus")]
        public TwitchSyncResultIapOrderStatus? IapOrderStatus { get; set; }
        /// <summary>SKU of the item granted by the sync.</summary>
        [JsonProperty("itemSku")]
        public string? ItemSku { get; set; }
        /// <summary>Twitch entitlement id</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum TwitchSyncResultIapOrderStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "PARTIAL_REVOKED")]
        PARTIALREVOKED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED,
        [EnumMember(Value = "VERIFIED")]
        VERIFIED
    }

    /// <summary>DLC ownership record for a user, including platform and revision details.</summary>
    public class UserDLC
    {
        /// <summary>Timestamp when the DLC record was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>List of DLC items associated with the user.</summary>
        [JsonProperty("dlcs")]
        public List<DLCRecord>? Dlcs { get; set; }
        /// <summary>Unique identifier for the user DLC record.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Platform from which the user acquired the DLC.</summary>
        [JsonProperty("platform")]
        public UserDLCPlatform? Platform { get; set; }
        /// <summary>Revision number of the DLC record.</summary>
        [JsonProperty("rvn")]
        public int? Rvn { get; set; }
        /// <summary>Timestamp when the DLC record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>AccelByte user ID of the DLC owner.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserDLCPlatform
    {
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PSN")]
        PSN,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    /// <summary>Individual DLC record for a user, including entitlement summaries, rewards, and sync status.</summary>
    public class UserDLCRecord
    {
        /// <summary>Version of the DLC reward configuration.</summary>
        [JsonProperty("dlcRewardVersion")]
        public int? DlcRewardVersion { get; set; }
        /// <summary>Result of the entitlement origin sync operation.</summary>
        [JsonProperty("entitlementOriginSyncResult")]
        public List<EntitlementOriginSyncResult>? EntitlementOriginSyncResult { get; set; }
        /// <summary>Status of the entitlement origin sync.</summary>
        [JsonProperty("entitlementOriginSyncStatus")]
        public UserDLCRecordEntitlementOriginSyncStatus? EntitlementOriginSyncStatus { get; set; }
        /// <summary>Summaries of entitlements granted by this DLC.</summary>
        [JsonProperty("entitlementSummaries")]
        public List<EntitlementSummary>? EntitlementSummaries { get; set; }
        /// <summary>Unique identifier for the DLC record.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Additional metadata attached to the DLC record.</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
        /// <summary>Timestamp of DLC acquisition. Format: ISO 8601.</summary>
        [JsonProperty("obtainedAt")]
        public string? ObtainedAt { get; set; }
        /// <summary>Platform from which the user obtained the DLC.</summary>
        [JsonProperty("platform")]
        public UserDLCRecordPlatform? Platform { get; set; }
        [JsonProperty("revocationResult")]
        public RevocationResult? RevocationResult { get; set; }
        /// <summary>Results of the DLC revocation operation.</summary>
        [JsonProperty("revokeResults")]
        public List<RevokeResult>? RevokeResults { get; set; }
        /// <summary>Timestamp of DLC revocation. Format: ISO 8601.</summary>
        [JsonProperty("revokedAt")]
        public string? RevokedAt { get; set; }
        /// <summary>Rewards granted by this DLC.</summary>
        [JsonProperty("rewards")]
        public List<PlatformReward>? Rewards { get; set; }
        /// <summary>Source identifiers for the DLC.</summary>
        [JsonProperty("sources")]
        public List<string>? Sources { get; set; }
        /// <summary>Status of the DLC record. Valid values: FULFILLED, REVOKED, REVOKE_FAILED.</summary>
        [JsonProperty("status")]
        public UserDLCRecordStatus? Status { get; set; }
        /// <summary>Unique identifier for the transaction that granted this DLC.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>AccelByte user ID.</summary>
        [JsonProperty("userId")]
        public string? UserId { get; set; }
        /// <summary>Version number of the DLC record.</summary>
        [JsonProperty("version")]
        public int? Version { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserDLCRecordEntitlementOriginSyncStatus
    {
        [EnumMember(Value = "NOT_SYNCED")]
        NOTSYNCED,
        [EnumMember(Value = "SYNCED")]
        SYNCED,
        [EnumMember(Value = "SYNCED_FAILED")]
        SYNCEDFAILED
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserDLCRecordPlatform
    {
        [EnumMember(Value = "EPICGAMES")]
        EPICGAMES,
        [EnumMember(Value = "OCULUS")]
        OCULUS,
        [EnumMember(Value = "PSN")]
        PSN,
        [EnumMember(Value = "STEAM")]
        STEAM,
        [EnumMember(Value = "XBOX")]
        XBOX
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum UserDLCRecordStatus
    {
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED
    }

    /// <summary>Paginated result containing user entitlement history records.</summary>
    public class UserEntitlementHistoryPagingSlicedResult
    {
        /// <summary>List of entitlement history records in the current page.</summary>
        [JsonProperty("data")]
        public List<PublicEntitlementHistoryInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>A DTO object for user season summary.</summary>
    public class UserSeasonSummary
    {
        /// <summary>whether cleared all tiers</summary>
        [JsonProperty("cleared")]
        public bool? Cleared { get; set; }
        /// <summary>created at</summary>
        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }
        /// <summary>gained exp for current tier</summary>
        [JsonProperty("currentExp")]
        public int? CurrentExp { get; set; }
        /// <summary>current tier index, zero based</summary>
        [JsonProperty("currentTierIndex")]
        public int? CurrentTierIndex { get; set; }
        /// <summary>enroll date time</summary>
        [JsonProperty("enrolledAt")]
        public string? EnrolledAt { get; set; }
        /// <summary>enrolled passes</summary>
        [JsonProperty("enrolledPasses")]
        public List<string>? EnrolledPasses { get; set; }
        /// <summary>id</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>last tier index, zero based</summary>
        [JsonProperty("lastTierIndex")]
        public int? LastTierIndex { get; set; }
        /// <summary>namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>required exp for current tier</summary>
        [JsonProperty("requiredExp")]
        public int? RequiredExp { get; set; }
        /// <summary>season id</summary>
        [JsonProperty("seasonId")]
        public string? SeasonId { get; set; }
        /// <summary>updated at</summary>
        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }
        /// <summary>user id</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Error details for a validation failure, including field-level error messages.</summary>
    public class ValidationErrorEntity
    {
        /// <summary>Numeric error code</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the validation error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
        /// <summary>List of field-level validation errors.</summary>
        [JsonProperty("errors")]
        public List<FieldValidationError>? Errors { get; set; }
    }

    /// <summary>A DTO object for creating view API call.</summary>
    public class ViewCreate
    {
        /// <summary>Sort order of the view in the storefront.</summary>
        [JsonProperty("displayOrder")]
        public int DisplayOrder { get; set; }
        /// <summary>Localization, key language, value localization content</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization> Localizations { get; set; }
        /// <summary>View name</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Details of a store view, including display order and localized content.</summary>
    public class ViewInfo
    {
        /// <summary>View created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>description info</summary>
        [JsonProperty("description")]
        public string? Description { get; set; }
        /// <summary>Sort order of the view in the storefront.</summary>
        [JsonProperty("displayOrder")]
        public int DisplayOrder { get; set; }
        /// <summary>Locale-specific extension data for the view.</summary>
        [JsonProperty("localExt")]
        public Dictionary<string, object>? LocalExt { get; set; }
        /// <summary>Extended description of the view.</summary>
        [JsonProperty("longDescription")]
        public string? LongDescription { get; set; }
        /// <summary>View name</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>View namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Display title of the view.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }
        /// <summary>View updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Unique identifier for the view.</summary>
        [JsonProperty("viewId")]
        public string ViewId { get; set; }
    }

    /// <summary>A DTO object for updating view API call.</summary>
    public class ViewUpdate
    {
        /// <summary>Sort order of the view in the storefront.</summary>
        [JsonProperty("displayOrder")]
        public int? DisplayOrder { get; set; }
        /// <summary>Localization, key language, value localization content</summary>
        [JsonProperty("localizations")]
        public Dictionary<string, Localization>? Localizations { get; set; }
        /// <summary>View name</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Wallet configuration for a namespace, including expiration settings for paid virtual currency.</summary>
    public class WalletConfigInfo
    {
        /// <summary>Whether to expire virtual currency purchased with real money.</summary>
        [JsonProperty("enablePaidForVCExpiration")]
        public bool? EnablePaidForVCExpiration { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string? Namespace { get; set; }
    }

    /// <summary>Request to update wallet configuration settings.</summary>
    public class WalletConfigUpdate
    {
        /// <summary>Whether to expire virtual currency purchased with real money.</summary>
        [JsonProperty("enablePaidForVCExpiration")]
        public bool EnablePaidForVCExpiration { get; set; }
    }

    /// <summary>Wallet details for a user, including balances and currency information.</summary>
    public class WalletInfo
    {
        /// <summary>Total balance, include effective time-limited balance</summary>
        [JsonProperty("balance")]
        public long Balance { get; set; }
        /// <summary>Origin of the wallet balance, such as a system grant or purchase.</summary>
        [JsonProperty("balanceOrigin")]
        public string BalanceOrigin { get; set; }
        /// <summary>Timestamp when the wallet was created. Format: ISO 8601.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Currency code of the wallet.</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Display symbol for the currency.</summary>
        [JsonProperty("currencySymbol")]
        public string CurrencySymbol { get; set; }
        /// <summary>Wallet id</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Wallet namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Status of the wallet. Valid values: ACTIVE, INACTIVE.</summary>
        [JsonProperty("status")]
        public WalletInfoStatus Status { get; set; }
        /// <summary>Time-limited balances info</summary>
        [JsonProperty("timeLimitedBalances")]
        public List<TimeLimitedBalance>? TimeLimitedBalances { get; set; }
        /// <summary>Total balance that does not expire.</summary>
        [JsonProperty("totalPermanentBalance")]
        public long? TotalPermanentBalance { get; set; }
        /// <summary>Total balance that will expire.</summary>
        [JsonProperty("totalTimeLimitedBalance")]
        public long? TotalTimeLimitedBalance { get; set; }
        /// <summary>Timestamp when the wallet was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>AccelByte user ID of the wallet owner.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum WalletInfoStatus
    {
        [EnumMember(Value = "ACTIVE")]
        ACTIVE,
        [EnumMember(Value = "INACTIVE")]
        INACTIVE
    }

    /// <summary>Configuration settings for wallet revocation behavior.</summary>
    public class WalletRevocationConfig
    {
        /// <summary>Will do revocation if enabled, otherwise will skip do revocation.</summary>
        [JsonProperty("enabled")]
        public bool? Enabled { get; set; }
        /// <summary>Wallet revocation strategy</summary>
        [JsonProperty("strategy")]
        public WalletRevocationConfigStrategy? Strategy { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum WalletRevocationConfigStrategy
    {
        [EnumMember(Value = "ALWAYS_REVOKE")]
        ALWAYSREVOKE,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM,
        [EnumMember(Value = "REVOKE_OR_REPORT")]
        REVOKEORREPORT
    }

    /// <summary>Details of a wallet transaction, including amount breakdown and currency.</summary>
    public class WalletTransactionInfo
    {
        /// <summary>Transaction amount, it is absolute value.</summary>
        [JsonProperty("amount")]
        public long Amount { get; set; }
        /// <summary>The source of credit</summary>
        [JsonProperty("balanceSource")]
        public string? BalanceSource { get; set; }
        /// <summary>Transaction created time</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Transaction currency code</summary>
        [JsonProperty("currencyCode")]
        public string CurrencyCode { get; set; }
        /// <summary>Wallet transaction metadata</summary>
        [JsonProperty("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }
        /// <summary>Wallet namespace</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Operator userId or ClientId</summary>
        [JsonProperty("operator")]
        public string Operator { get; set; }
        /// <summary>Reason of the transaction</summary>
        [JsonProperty("reason")]
        public string? Reason { get; set; }
        /// <summary>Breakdown of the transaction amount by wallet and origin.</summary>
        [JsonProperty("transactionAmountDetails")]
        public List<TransactionAmountDetails>? TransactionAmountDetails { get; set; }
        /// <summary>Transaction updated time</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Wallet owner's userId</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
        /// <summary>Action type, remove expired limited time balance will not have wallet action.</summary>
        [JsonProperty("walletAction")]
        public WalletTransactionInfoWalletAction? WalletAction { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum WalletTransactionInfoWalletAction
    {
        [EnumMember(Value = "CREDIT")]
        CREDIT,
        [EnumMember(Value = "DEBIT")]
        DEBIT,
        [EnumMember(Value = "PAYMENT")]
        PAYMENT
    }

    /// <summary>Paginated result containing wallet transaction records.</summary>
    public class WalletTransactionPagingSlicedResult
    {
        /// <summary>List of wallet transaction records in the current page.</summary>
        [JsonProperty("data")]
        public List<WalletTransactionInfo> Data { get; set; }
        [JsonProperty("paging")]
        public Paging? Paging { get; set; }
    }

    /// <summary>A DTO object for wxpay config.</summary>
    public class WxPayConfigInfo
    {
        /// <summary>Wxpay appId</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Wxpay cert file name</summary>
        [JsonProperty("certPath")]
        public string? CertPath { get; set; }
        /// <summary>Wxpay key</summary>
        [JsonProperty("key")]
        public string? Key { get; set; }
        /// <summary>Wxpay mchid</summary>
        [JsonProperty("mchid")]
        public string? Mchid { get; set; }
        /// <summary>Return URL after payment completion.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
    }

    /// <summary>A DTO object for updating wxpay config.</summary>
    public class WxPayConfigRequest
    {
        /// <summary>Wxpay appId</summary>
        [JsonProperty("appId")]
        public string? AppId { get; set; }
        /// <summary>Wxpay key</summary>
        [JsonProperty("key")]
        public string? Key { get; set; }
        /// <summary>Wxpay mchid</summary>
        [JsonProperty("mchid")]
        public string? Mchid { get; set; }
        /// <summary>Return URL after payment completion.</summary>
        [JsonProperty("returnUrl")]
        public string? ReturnUrl { get; set; }
    }

    /// <summary>A DTO object for update xbox achievement complete percentage API</summary>
    public class XblAchievementUpdateRequest
    {
        /// <summary>Achievements to update.</summary>
        [JsonProperty("achievements")]
        public List<XboxAchievement>? Achievements { get; set; }
        /// <summary>Service configuration ID for the Xbox achievement service.</summary>
        [JsonProperty("serviceConfigId")]
        public string? ServiceConfigId { get; set; }
        /// <summary>Title ID for the Xbox game.</summary>
        [JsonProperty("titleId")]
        public string? TitleId { get; set; }
        /// <summary>Xbox live user id</summary>
        [JsonProperty("xboxUserId")]
        public string? XboxUserId { get; set; }
    }

    /// <summary>Xbox clawback contract data for a purchase event.</summary>
    public class XblClawbackContract
    {
        /// <summary>Date when the clawback event occurred.</summary>
        [JsonProperty("eventDate")]
        public string? EventDate { get; set; }
        /// <summary>State of the clawback event.</summary>
        [JsonProperty("eventState")]
        public string EventState { get; set; }
        /// <summary>Unique identifier for the order line item.</summary>
        [JsonProperty("lineItemId")]
        public string LineItemId { get; set; }
        /// <summary>Unique identifier for the Xbox order.</summary>
        [JsonProperty("orderId")]
        public string OrderId { get; set; }
        /// <summary>Unique identifier for the product.</summary>
        [JsonProperty("productId")]
        public string ProductId { get; set; }
        /// <summary>Type of the product.</summary>
        [JsonProperty("productType")]
        public string? ProductType { get; set; }
        /// <summary>Date of the product purchase.</summary>
        [JsonProperty("purchasedDate")]
        public string? PurchasedDate { get; set; }
        /// <summary>Sandbox identifier for the environment.</summary>
        [JsonProperty("sandboxId")]
        public string? SandboxId { get; set; }
        /// <summary>Unique identifier for the product SKU.</summary>
        [JsonProperty("skuId")]
        public string? SkuId { get; set; }
        [JsonProperty("subscriptionData")]
        public XblClawbackEventSubscriptionData? SubscriptionData { get; set; }
    }

    /// <summary>Xbox clawback event in CloudEvents format.</summary>
    public class XblClawbackEvent
    {
        [JsonProperty("data")]
        public XblClawbackContract Data { get; set; }
        /// <summary>Content type of the event data.</summary>
        [JsonProperty("datacontenttype")]
        public string? Datacontenttype { get; set; }
        /// <summary>Unique identifier for the event.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Source URI of the event.</summary>
        [JsonProperty("source")]
        public string Source { get; set; }
        /// <summary>CloudEvents spec version.</summary>
        [JsonProperty("specVersion")]
        public string? SpecVersion { get; set; }
        /// <summary>Subject of the event.</summary>
        [JsonProperty("subject")]
        public string? Subject { get; set; }
        /// <summary>Timestamp of the event. Format: ISO 8601.</summary>
        [JsonProperty("time")]
        public string? Time { get; set; }
        /// <summary>Trace parent identifier for distributed tracing.</summary>
        [JsonProperty("traceparent")]
        public string? Traceparent { get; set; }
        /// <summary>Type of the clawback event.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Subscription data associated with an Xbox clawback event.</summary>
    public class XblClawbackEventSubscriptionData
    {
        /// <summary>Number of subscription days already consumed.</summary>
        [JsonProperty("consumedDurationInDays")]
        public int? ConsumedDurationInDays { get; set; }
        /// <summary>Timestamp of the subscription event. Format: ISO 8601.</summary>
        [JsonProperty("dateTime")]
        public string? DateTime { get; set; }
        /// <summary>Total duration of the subscription in days.</summary>
        [JsonProperty("durationInDays")]
        public int? DurationInDays { get; set; }
        /// <summary>Unique identifier for the subscription recurrence.</summary>
        [JsonProperty("recurrenceId")]
        public string? RecurrenceId { get; set; }
    }

    /// <summary>Request to sync Xbox DLC entitlements for a user.</summary>
    public class XblDLCSyncRequest
    {
        /// <summary>XSTS token used to authenticate the Xbox user.</summary>
        [JsonProperty("xstsToken")]
        public string? XstsToken { get; set; }
    }

    /// <summary>Request to check Xbox entitlement ownership for a user.</summary>
    public class XblEntitlementOwnershipRequest
    {
        /// <summary>Delegation token used to check Xbox entitlement ownership.</summary>
        [JsonProperty("delegationToken")]
        public string? DelegationToken { get; set; }
        /// <summary>Sandbox identifier for the Xbox environment.</summary>
        [JsonProperty("sandboxId")]
        public string? SandboxId { get; set; }
    }

    /// <summary>Xbox IAP configuration for a namespace, including Microsoft Entra credentials.</summary>
    public class XblIAPConfigInfo
    {
        /// <summary>Expiry time of the business partner certificate. Format: ISO 8601.</summary>
        [JsonProperty("businessPartnerCertExpiredTime")]
        public string? BusinessPartnerCertExpiredTime { get; set; }
        /// <summary>File name of the business partner certificate.</summary>
        [JsonProperty("businessPartnerCertFileName")]
        public string? BusinessPartnerCertFileName { get; set; }
        /// <summary>Enable XBL stream event job, will enable stream event job to sync XBL refund chargeback etc event if it's true</summary>
        [JsonProperty("enableClawback")]
        public bool? EnableClawback { get; set; }
        /// <summary>Microsoft Entra application client ID.</summary>
        [JsonProperty("entraAppClientId")]
        public string? EntraAppClientId { get; set; }
        /// <summary>Microsoft Entra application client secret.</summary>
        [JsonProperty("entraAppClientSecret")]
        public string? EntraAppClientSecret { get; set; }
        /// <summary>Microsoft Entra tenant ID.</summary>
        [JsonProperty("entraTenantId")]
        public string? EntraTenantId { get; set; }
        /// <summary>Game namespace.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Password for the business partner account.</summary>
        [JsonProperty("password")]
        public string? Password { get; set; }
        /// <summary>Deprecated - relyingPartyCert</summary>
        [JsonProperty("relyingPartyCert")]
        public string? RelyingPartyCert { get; set; }
    }

    /// <summary>Configuration request for Xbox IAP integration using Microsoft Entra credentials.</summary>
    public class XblIAPConfigRequest
    {
        /// <summary>Enable XBL stream event job, will enable stream event job to sync XBL refund chargeback etc event if it's true</summary>
        [JsonProperty("enableClawback")]
        public bool? EnableClawback { get; set; }
        /// <summary>Microsoft Entra application client ID.</summary>
        [JsonProperty("entraAppClientId")]
        public string? EntraAppClientId { get; set; }
        /// <summary>Microsoft Entra application client secret.</summary>
        [JsonProperty("entraAppClientSecret")]
        public string? EntraAppClientSecret { get; set; }
        /// <summary>Microsoft Entra tenant ID.</summary>
        [JsonProperty("entraTenantId")]
        public string? EntraTenantId { get; set; }
        /// <summary>Deprecated - relyingPartyCert</summary>
        [JsonProperty("relyingPartyCert")]
        public string? RelyingPartyCert { get; set; }
    }

    /// <summary>Request to reconcile Xbox IAP purchases for a user.</summary>
    public class XblReconcileRequest
    {
        /// <summary>Product price currency</summary>
        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }
        /// <summary>Product price</summary>
        [JsonProperty("price")]
        public double? Price { get; set; }
        /// <summary>Unique identifier for the Xbox product.</summary>
        [JsonProperty("productId")]
        public string? ProductId { get; set; }
        /// <summary>XSTS token used to authenticate the Xbox user.</summary>
        [JsonProperty("xstsToken")]
        public string? XstsToken { get; set; }
    }

    /// <summary>Result of an Xbox IAP reconciliation, including granted item and transaction details.</summary>
    public class XblReconcileResult
    {
        /// <summary>Status of the IAP order from the reconciliation result.</summary>
        [JsonProperty("iapOrderStatus")]
        public XblReconcileResultIapOrderStatus? IapOrderStatus { get; set; }
        /// <summary>Unique identifier for the granted item.</summary>
        [JsonProperty("itemId")]
        public string? ItemId { get; set; }
        /// <summary>SKU of the granted item.</summary>
        [JsonProperty("sku")]
        public string? Sku { get; set; }
        /// <summary>Unique identifier for the transaction.</summary>
        [JsonProperty("transactionId")]
        public string? TransactionId { get; set; }
        /// <summary>Unique identifier for the Xbox product.</summary>
        [JsonProperty("xboxProductId")]
        public string? XboxProductId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum XblReconcileResultIapOrderStatus
    {
        [EnumMember(Value = "FAILED")]
        FAILED,
        [EnumMember(Value = "FULFILLED")]
        FULFILLED,
        [EnumMember(Value = "PARTIAL_REVOKED")]
        PARTIALREVOKED,
        [EnumMember(Value = "REVOKED")]
        REVOKED,
        [EnumMember(Value = "REVOKE_FAILED")]
        REVOKEFAILED,
        [EnumMember(Value = "VERIFIED")]
        VERIFIED
    }

    /// <summary>A DTO object for querying xbox user achievements</summary>
    public class XblUserAchievements
    {
        /// <summary>User achievements, including unlocked and in progress</summary>
        [JsonProperty("achievements")]
        public List<AchievementInfo>? Achievements { get; set; }
    }

    /// <summary>A DTO object for xbl user session</summary>
    public class XblUserSessionRequest
    {
        /// <summary>Unique identifier for the game session.</summary>
        [JsonProperty("gameSessionId")]
        public string GameSessionId { get; set; }
        /// <summary>Session objects</summary>
        [JsonProperty("payload")]
        public Dictionary<string, object> Payload { get; set; }
        /// <summary>Service config id</summary>
        [JsonProperty("scid")]
        public string Scid { get; set; }
        /// <summary>Name of the session template used for the Xbox session.</summary>
        [JsonProperty("sessionTemplateName")]
        public string SessionTemplateName { get; set; }
    }

    /// <summary>Xbox achievement data including ID and percentage complete.</summary>
    public class XboxAchievement
    {
        /// <summary>Achievement id</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Complete percentage</summary>
        [JsonProperty("percentComplete")]
        public long? PercentComplete { get; set; }
    }

    /// <summary>A DTO object for updating xsolla config.</summary>
    public class XsollaConfig
    {
        /// <summary>Api key, max length is 4096</summary>
        [JsonProperty("apiKey")]
        public string? ApiKey { get; set; }
        /// <summary>Flow completion url, max length is 2000</summary>
        [JsonProperty("flowCompletionUrl")]
        public string? FlowCompletionUrl { get; set; }
        /// <summary>Merchant identifier in the Xsolla system.</summary>
        [JsonProperty("merchantId")]
        public int? MerchantId { get; set; }
        /// <summary>Project identifier in the Xsolla system.</summary>
        [JsonProperty("projectId")]
        public int? ProjectId { get; set; }
        /// <summary>Project secret key, max length is 4096</summary>
        [JsonProperty("projectSecretKey")]
        public string? ProjectSecretKey { get; set; }
    }

    /// <summary>UI configuration for the Xsolla paywall widget.</summary>
    public class XsollaPaywallConfig
    {
        /// <summary>Device type for the paywall UI. Valid values: DESKTOP, MOBILE.</summary>
        [JsonProperty("device")]
        public XsollaPaywallConfigDevice Device { get; set; }
        /// <summary>Whether to show the close button in the paywall.</summary>
        [JsonProperty("showCloseButton")]
        public bool ShowCloseButton { get; set; }
        /// <summary>Size of the paywall UI. Valid values: LARGE, MEDIUM, SMALL.</summary>
        [JsonProperty("size")]
        public XsollaPaywallConfigSize Size { get; set; }
        /// <summary>Theme of the paywall UI. Valid values: DARK, DEFAULT, DEFAULT_DARK.</summary>
        [JsonProperty("theme")]
        public XsollaPaywallConfigTheme Theme { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum XsollaPaywallConfigDevice
    {
        [EnumMember(Value = "DESKTOP")]
        DESKTOP,
        [EnumMember(Value = "MOBILE")]
        MOBILE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum XsollaPaywallConfigSize
    {
        [EnumMember(Value = "LARGE")]
        LARGE,
        [EnumMember(Value = "MEDIUM")]
        MEDIUM,
        [EnumMember(Value = "SMALL")]
        SMALL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum XsollaPaywallConfigTheme
    {
        [EnumMember(Value = "DARK")]
        DARK,
        [EnumMember(Value = "DEFAULT")]
        DEFAULT,
        [EnumMember(Value = "DEFAULT_DARK")]
        DEFAULTDARK
    }

    /// <summary>Request to update the Xsolla paywall widget configuration.</summary>
    public class XsollaPaywallConfigRequest
    {
        /// <summary>Payment UI device type, DESKTOP for default</summary>
        [JsonProperty("device")]
        public XsollaPaywallConfigRequestDevice? Device { get; set; }
        /// <summary>Whether to show a Close button in pay station. false by default</summary>
        [JsonProperty("showCloseButton")]
        public bool? ShowCloseButton { get; set; }
        /// <summary>Payment UI size, MEDIUM for default.</summary>
        [JsonProperty("size")]
        public XsollaPaywallConfigRequestSize? Size { get; set; }
        /// <summary>Payment UI theme, DEFAULT for default.</summary>
        [JsonProperty("theme")]
        public XsollaPaywallConfigRequestTheme? Theme { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum XsollaPaywallConfigRequestDevice
    {
        [EnumMember(Value = "DESKTOP")]
        DESKTOP,
        [EnumMember(Value = "MOBILE")]
        MOBILE
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum XsollaPaywallConfigRequestSize
    {
        [EnumMember(Value = "LARGE")]
        LARGE,
        [EnumMember(Value = "MEDIUM")]
        MEDIUM,
        [EnumMember(Value = "SMALL")]
        SMALL
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum XsollaPaywallConfigRequestTheme
    {
        [EnumMember(Value = "DARK")]
        DARK,
        [EnumMember(Value = "DEFAULT")]
        DEFAULT,
        [EnumMember(Value = "DEFAULT_DARK")]
        DEFAULTDARK
    }

}