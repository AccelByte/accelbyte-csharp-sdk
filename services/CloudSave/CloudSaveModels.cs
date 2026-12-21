// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.CloudSave.Models
{
    /// <summary>Admin OCC write data. Includes the new record value, the `updatedAt` precondition for concurrency control, and optional record configuration.</summary>
    public class ModelsAdminConcurrentRecordRequest
    {
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsAdminConcurrentRecordRequestSetBy SetBy { get; set; }
        /// <summary>Tagging for the record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>TTL configuration for the game record</summary>
        [JsonProperty("ttl_config")]
        public ModelsTTLConfigDTO? TtlConfig { get; set; }
        /// <summary>Precondition for concurrent request, updatedAt should be the same as record's updatedAt</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsAdminConcurrentRecordRequestSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Admin OCC write data for game records. Includes the new record value, the `updatedAt` precondition for concurrency control, and optional tags and TTL configuration.</summary>
    public class ModelsAdminGameConcurrentRecordRequest
    {
        /// <summary>Tagging for admin game record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>TTL configuration for the admin game record</summary>
        [JsonProperty("ttl_config")]
        public ModelsTTLConfigDTO? TtlConfig { get; set; }
        /// <summary>Precondition for concurrent request, updatedAt should be the same as record's updatedAt</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Admin game record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    public class ModelsAdminGameRecordRequest { }

    /// <summary>Admin game record details including metadata and record value.</summary>
    public class ModelsAdminGameRecordResponse
    {
        /// <summary>Timestamp of record creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>Admin game record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Tagging for admin game record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>TTL configuration for the admin record</summary>
        [JsonProperty("ttl_config")]
        public ModelsTTLConfigDTO? TtlConfig { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
        /// <summary>Admin game record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    /// <summary>Admin OCC write data for player records. Includes the new record value and the `updatedAt` precondition for concurrency control.</summary>
    public class ModelsAdminPlayerConcurrentRecordRequest
    {
        /// <summary>Tagging for admin player record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Precondition for concurrent request, updatedAt should be the same as record's updatedAt</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Admin player record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    /// <summary>Player record key and owner user ID.</summary>
    public class ModelsAdminPlayerRecordKeyInfo
    {
        /// <summary>Unique key identifying the player record.</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>User ID who owns the record</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

    public class ModelsAdminPlayerRecordRequest { }

    /// <summary>Admin player record details including metadata and record value.</summary>
    public class ModelsAdminPlayerRecordResponse
    {
        /// <summary>Timestamp of record creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>Admin player record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Tagging for admin player record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
        /// <summary>User ID who owns the record</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
        /// <summary>Admin player record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    /// <summary>Configuration for an APP-type extend plugin.</summary>
    public class ModelsAppConfig
    {
        /// <summary>Extend app name</summary>
        [JsonProperty("appName")]
        public string AppName { get; set; }
    }

    /// <summary>Binary record metadata including the presigned download URL, file location, and version.</summary>
    public class ModelsBinaryInfoResponse
    {
        /// <summary>MIME content type for the binary file (e.g., `application/octet-stream`, `image/png`).</summary>
        [JsonProperty("content_type")]
        public string ContentType { get; set; }
        /// <summary>Timestamp of record creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>File location of the binary record</summary>
        [JsonProperty("file_location")]
        public string FileLocation { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
        /// <summary>URL for accessing the binary record</summary>
        [JsonProperty("url")]
        public string? Url { get; set; }
        /// <summary>Version of the binary file</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    /// <summary>Request body for updating binary record metadata after upload.</summary>
    public class ModelsBinaryRecordRequest
    {
        /// <summary>MIME content type for the binary file (e.g., `application/octet-stream`, `image/png`).</summary>
        [JsonProperty("content_type")]
        public string ContentType { get; set; }
        /// <summary>File location of the binary record</summary>
        [JsonProperty("file_location")]
        public string FileLocation { get; set; }
    }

    /// <summary>Bulk fetch request for admin game records.</summary>
    public class ModelsBulkGetAdminGameRecordRequest
    {
        /// <summary>Record keys to retrieve.</summary>
        [JsonProperty("keys")]
        public List<string> Keys { get; set; }
    }

    /// <summary>Bulk response containing admin game records.</summary>
    public class ModelsBulkGetAdminGameRecordResponse
    {
        /// <summary>List of admin game records.</summary>
        [JsonProperty("data")]
        public List<ModelsAdminGameRecordResponse> Data { get; set; }
    }

    /// <summary>Bulk fetch request for admin player records.</summary>
    public class ModelsBulkGetAdminPlayerRecordRequest
    {
        /// <summary>Record keys to retrieve.</summary>
        [JsonProperty("keys")]
        public List<string> Keys { get; set; }
    }

    /// <summary>Bulk response containing admin player records.</summary>
    public class ModelsBulkGetAdminPlayerRecordResponse
    {
        /// <summary>List of admin player records.</summary>
        [JsonProperty("data")]
        public List<ModelsAdminPlayerRecordResponse> Data { get; set; }
    }

    /// <summary>Bulk response containing game binary records.</summary>
    public class ModelsBulkGetGameBinaryRecordResponse
    {
        /// <summary>List of game binary records.</summary>
        [JsonProperty("data")]
        public List<ModelsGameBinaryRecordResponse> Data { get; set; }
    }

    /// <summary>Bulk fetch request for game records.</summary>
    public class ModelsBulkGetGameRecordRequest
    {
        /// <summary>Record keys to retrieve.</summary>
        [JsonProperty("keys")]
        public List<string> Keys { get; set; }
    }

    /// <summary>Bulk response containing game records.</summary>
    public class ModelsBulkGetGameRecordResponse
    {
        /// <summary>List of game records.</summary>
        [JsonProperty("data")]
        public List<ModelsGameRecordResponse> Data { get; set; }
    }

    /// <summary>Bulk response containing player binary records.</summary>
    public class ModelsBulkGetPlayerBinaryRecordResponse
    {
        /// <summary>List of player binary records.</summary>
        [JsonProperty("data")]
        public List<ModelsPlayerBinaryRecordResponse> Data { get; set; }
    }

    /// <summary>Bulk response containing player records.</summary>
    public class ModelsBulkGetPlayerRecordResponse
    {
        /// <summary>List of player records.</summary>
        [JsonProperty("data")]
        public List<ModelsPlayerRecordResponse> Data { get; set; }
    }

    /// <summary>Bulk response containing player record sizes.</summary>
    public class ModelsBulkGetPlayerRecordSizeResponse
    {
        /// <summary>List of player record size entries.</summary>
        [JsonProperty("data")]
        public List<ModelsPlayerRecordSizeResponse> Data { get; set; }
    }

    /// <summary>Bulk fetch request for player records.</summary>
    public class ModelsBulkGetPlayerRecordsRequest
    {
        /// <summary>Record keys to retrieve.</summary>
        [JsonProperty("keys")]
        public List<string> Keys { get; set; }
    }

    /// <summary>Player record update detail for a bulk-by-key operation, containing the user ID and new record value.</summary>
    public class ModelsBulkUpdatePlayerRecordByKeyRequestDetail
    {
        /// <summary>User ID who owns the record, should follow UUID version 4 without hyphen format</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
        /// <summary>Player record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    /// <summary>Result of a single player record update in a bulk-by-key operation.</summary>
    public class ModelsBulkUpdatePlayerRecordByKeyResponse
    {
        /// <summary>Detail if the update operation failed</summary>
        [JsonProperty("detail")]
        public Dictionary<string, object> Detail { get; set; }
        /// <summary>Success state of the update operation</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
        /// <summary>User ID who owns the record</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

    /// <summary>Player record update detail for a bulk operation, containing the record key and new value.</summary>
    public class ModelsBulkUpdatePlayerRecordRequestDetail
    {
        /// <summary>Player record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Player record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    /// <summary>Result of a single player record update in a bulk operation.</summary>
    public class ModelsBulkUpdatePlayerRecordResponse
    {
        /// <summary>Detail if the update operation failed</summary>
        [JsonProperty("detail")]
        public Dictionary<string, object> Detail { get; set; }
        /// <summary>Player record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Success state of the update operation</summary>
        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    /// <summary>Bulk player record update request keyed by record key, containing a list of user-value pairs.</summary>
    public class ModelsBulkUpdatePlayerRecordsByKeyRequest
    {
        /// <summary>List of player record update entries.</summary>
        [JsonProperty("data")]
        public List<ModelsBulkUpdatePlayerRecordByKeyRequestDetail> Data { get; set; }
    }

    /// <summary>Bulk player record update request containing a list of key-value pairs to update.</summary>
    public class ModelsBulkUpdatePlayerRecordsRequest
    {
        /// <summary>List of player record update entries.</summary>
        [JsonProperty("data")]
        public List<ModelsBulkUpdatePlayerRecordRequestDetail> Data { get; set; }
    }

    /// <summary>Bulk request containing a list of user IDs.</summary>
    public class ModelsBulkUserIDsRequest
    {
        /// <summary>User IDs who own the record</summary>
        [JsonProperty("userIds")]
        public List<string> UserIds { get; set; }
    }

    /// <summary>Bulk request containing user IDs and their corresponding record keys.</summary>
    public class ModelsBulkUserKeyRequest
    {
        /// <summary>List of user ID and record key pairs.</summary>
        [JsonProperty("data")]
        public List<ModelsUserKeyRequest> Data { get; set; }
    }

    /// <summary>OCC write data containing the new record value and the `updatedAt` precondition.</summary>
    public class ModelsConcurrentRecordRequest
    {
        /// <summary>Precondition for concurrent request, updatedAt should be the same as record's updatedAt</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    /// <summary>Configuration for a CUSTOM-type extend plugin using a gRPC connection.</summary>
    public class ModelsCustomConfig
    {
        /// <summary>Address of the gRPC server to call (host:port).</summary>
        [JsonProperty("GRPCAddress")]
        public string GRPCAddress { get; set; }
    }

    /// <summary>Flags controlling which CloudSave record lifecycle hooks are active for custom validation via the extend plugin.</summary>
    public class ModelsCustomFunction
    {
        /// <summary>Enable/disable after bulk read game binary record custom validation</summary>
        [JsonProperty("afterBulkReadGameBinaryRecord")]
        public bool AfterBulkReadGameBinaryRecord { get; set; }
        /// <summary>Enable/disable after bulk read game record custom validation</summary>
        [JsonProperty("afterBulkReadGameRecord")]
        public bool AfterBulkReadGameRecord { get; set; }
        /// <summary>Enable/disable after bulk read player binary record custom validation</summary>
        [JsonProperty("afterBulkReadPlayerBinaryRecord")]
        public bool AfterBulkReadPlayerBinaryRecord { get; set; }
        /// <summary>Enable/disable after bulk read player record custom validation</summary>
        [JsonProperty("afterBulkReadPlayerRecord")]
        public bool AfterBulkReadPlayerRecord { get; set; }
        /// <summary>Enable/disable after read game binary record custom validation</summary>
        [JsonProperty("afterReadGameBinaryRecord")]
        public bool AfterReadGameBinaryRecord { get; set; }
        /// <summary>Enable/disable after read game record custom validation</summary>
        [JsonProperty("afterReadGameRecord")]
        public bool AfterReadGameRecord { get; set; }
        /// <summary>Enable/disable after read player binary record custom validation</summary>
        [JsonProperty("afterReadPlayerBinaryRecord")]
        public bool AfterReadPlayerBinaryRecord { get; set; }
        /// <summary>Enable/disable after read player record custom validation</summary>
        [JsonProperty("afterReadPlayerRecord")]
        public bool AfterReadPlayerRecord { get; set; }
        /// <summary>Enable/disable before write admin game record custom validation</summary>
        [JsonProperty("beforeWriteAdminGameRecord")]
        public bool BeforeWriteAdminGameRecord { get; set; }
        /// <summary>Enable/disable before write admin player record custom validation</summary>
        [JsonProperty("beforeWriteAdminPlayerRecord")]
        public bool BeforeWriteAdminPlayerRecord { get; set; }
        /// <summary>Enable/disable before write game binary record custom validation</summary>
        [JsonProperty("beforeWriteGameBinaryRecord")]
        public bool BeforeWriteGameBinaryRecord { get; set; }
        /// <summary>Enable/disable before write game record custom validation</summary>
        [JsonProperty("beforeWriteGameRecord")]
        public bool BeforeWriteGameRecord { get; set; }
        /// <summary>Enable/disable before write player binary record custom validation</summary>
        [JsonProperty("beforeWritePlayerBinaryRecord")]
        public bool BeforeWritePlayerBinaryRecord { get; set; }
        /// <summary>Enable/disable before write player record custom validation</summary>
        [JsonProperty("beforeWritePlayerRecord")]
        public bool BeforeWritePlayerRecord { get; set; }
    }

    /// <summary>Admin view of a game binary record including metadata, binary info, and TTL configuration.</summary>
    public class ModelsGameBinaryRecordAdminResponse
    {
        [JsonProperty("binary_info")]
        public ModelsBinaryInfoResponse? BinaryInfo { get; set; }
        /// <summary>Timestamp of record creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>Unique key identifying the game binary record.</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsGameBinaryRecordAdminResponseSetBy? SetBy { get; set; }
        /// <summary>Tagging for game binary record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>TTL configuration for the game record</summary>
        [JsonProperty("ttl_config")]
        public ModelsTTLConfigDTO? TtlConfig { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGameBinaryRecordAdminResponseSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Request body for creating a new game binary record.</summary>
    public class ModelsGameBinaryRecordCreate
    {
        /// <summary>File extension identifying the binary format (e.g., `png`, `json`, `bin`).</summary>
        [JsonProperty("file_type")]
        public string FileType { get; set; }
        /// <summary>Game binary record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsGameBinaryRecordCreateSetBy SetBy { get; set; }
        /// <summary>TTL configuration for the game record</summary>
        [JsonProperty("ttl_config")]
        public ModelsTTLConfigDTO? TtlConfig { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGameBinaryRecordCreateSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Request body for updating game binary record metadata.</summary>
    public class ModelsGameBinaryRecordMetadataRequest
    {
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsGameBinaryRecordMetadataRequestSetBy SetBy { get; set; }
        /// <summary>Tagging for game binary record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>TTL configuration for the game record</summary>
        [JsonProperty("ttl_config")]
        public ModelsTTLConfigDTO? TtlConfig { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGameBinaryRecordMetadataRequestSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Game binary record details including binary info and metadata.</summary>
    public class ModelsGameBinaryRecordResponse
    {
        [JsonProperty("binary_info")]
        public ModelsBinaryInfoResponse? BinaryInfo { get; set; }
        /// <summary>Timestamp of record creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>Unique key identifying the game binary record.</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsGameBinaryRecordResponseSetBy? SetBy { get; set; }
        /// <summary>Tagging for game binary record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGameBinaryRecordResponseSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Admin view of a game record including metadata, value, and TTL configuration.</summary>
    public class ModelsGameRecordAdminResponse
    {
        /// <summary>Timestamp of record creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>Game record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsGameRecordAdminResponseSetBy? SetBy { get; set; }
        /// <summary>Tagging for game record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>TTL configuration for the game record</summary>
        [JsonProperty("ttl_config")]
        public ModelsTTLConfigDTO? TtlConfig { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
        /// <summary>Game record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGameRecordAdminResponseSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    public class ModelsGameRecordRequest { }

    /// <summary>Game record details including metadata and record value.</summary>
    public class ModelsGameRecordResponse
    {
        /// <summary>Timestamp of record creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>Game record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsGameRecordResponseSetBy? SetBy { get; set; }
        /// <summary>Tagging for game record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
        /// <summary>Game record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsGameRecordResponseSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Paginated list of admin game record keys.</summary>
    public class ModelsListAdminGameRecordKeysResponse
    {
        /// <summary>List of record key entries.</summary>
        [JsonProperty("data")]
        public List<string> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of admin player record keys.</summary>
    public class ModelsListAdminPlayerRecordKeysResponse
    {
        /// <summary>List of player record key entries.</summary>
        [JsonProperty("data")]
        public List<ModelsAdminPlayerRecordKeyInfo> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of game binary records (admin view).</summary>
    public class ModelsListGameBinaryRecordsAdminResponse
    {
        /// <summary>List of game binary record entries.</summary>
        [JsonProperty("data")]
        public List<ModelsGameBinaryRecordAdminResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of game binary records.</summary>
    public class ModelsListGameBinaryRecordsResponse
    {
        /// <summary>List of game binary record entries.</summary>
        [JsonProperty("data")]
        public List<ModelsGameBinaryRecordResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of game record keys.</summary>
    public class ModelsListGameRecordKeysResponse
    {
        /// <summary>List of record key entries.</summary>
        [JsonProperty("data")]
        public List<string> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of player binary records.</summary>
    public class ModelsListPlayerBinaryRecordsResponse
    {
        /// <summary>List of player binary record entries.</summary>
        [JsonProperty("data")]
        public List<ModelsPlayerBinaryRecordResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of player record keys.</summary>
    public class ModelsListPlayerRecordKeysResponse
    {
        /// <summary>List of player record key entries.</summary>
        [JsonProperty("data")]
        public List<ModelsPlayerRecordKeyInfo> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Paginated list of record tags.</summary>
    public class ModelsListTagsResponse
    {
        /// <summary>List of tag entries.</summary>
        [JsonProperty("data")]
        public List<ModelsTagInfo> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagination Paging { get; set; }
    }

    /// <summary>Pagination cursor links for navigating a paginated result set.</summary>
    public class ModelsPagination
    {
        /// <summary>URL of the first page.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>URL of the last page.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>URL of the next page. Empty when on the last page.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>URL of the previous page. Empty when on the first page.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Request body for creating a new player binary record.</summary>
    public class ModelsPlayerBinaryRecordCreate
    {
        /// <summary>File extension identifying the binary format (e.g., `png`, `json`, `bin`).</summary>
        [JsonProperty("file_type")]
        public string FileType { get; set; }
        /// <summary>Whether the record is publicly readable by other users. Defaults to `false`.</summary>
        [JsonProperty("is_public")]
        public bool? IsPublic { get; set; }
        /// <summary>Player binary record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsPlayerBinaryRecordCreateSetBy SetBy { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsPlayerBinaryRecordCreateSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Request body for updating the public visibility of a player binary record.</summary>
    public class ModelsPlayerBinaryRecordMetadataPublicRequest
    {
        /// <summary>Whether the record is publicly readable by other users.</summary>
        [JsonProperty("is_public")]
        public bool? IsPublic { get; set; }
    }

    /// <summary>Request body for updating player binary record metadata.</summary>
    public class ModelsPlayerBinaryRecordMetadataRequest
    {
        /// <summary>Whether the record is publicly readable by other users.</summary>
        [JsonProperty("is_public")]
        public bool? IsPublic { get; set; }
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsPlayerBinaryRecordMetadataRequestSetBy? SetBy { get; set; }
        /// <summary>Tagging for player binary record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsPlayerBinaryRecordMetadataRequestSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Player binary record details including binary info and metadata.</summary>
    public class ModelsPlayerBinaryRecordResponse
    {
        [JsonProperty("binary_info")]
        public ModelsBinaryInfoResponse? BinaryInfo { get; set; }
        /// <summary>Timestamp of record creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>Whether the record is publicly readable by other users.</summary>
        [JsonProperty("is_public")]
        public bool IsPublic { get; set; }
        /// <summary>Player binary record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsPlayerBinaryRecordResponseSetBy? SetBy { get; set; }
        /// <summary>Tagging for player binary record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
        /// <summary>User ID who owns the binary record</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsPlayerBinaryRecordResponseSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Response returned after a successful OCC player record update, containing the new `updatedAt` timestamp.</summary>
    public class ModelsPlayerRecordConcurrentUpdateResponse
    {
        /// <summary>Precondition for concurrent request, required for making the concurrent request</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
    }

    /// <summary>Player record key and owner user ID.</summary>
    public class ModelsPlayerRecordKeyInfo
    {
        /// <summary>Player record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>User ID who owns the record</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

    public class ModelsPlayerRecordRequest { }

    /// <summary>Player record details including metadata and record value.</summary>
    public class ModelsPlayerRecordResponse
    {
        /// <summary>Timestamp of record creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>Whether the record is publicly readable by other users.</summary>
        [JsonProperty("is_public")]
        public bool IsPublic { get; set; }
        /// <summary>Player record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Specifies which party can update the record. Valid values: CLIENT, SERVER.</summary>
        [JsonProperty("set_by")]
        public ModelsPlayerRecordResponseSetBy? SetBy { get; set; }
        /// <summary>Tagging for the player record</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Timestamp when the record was last updated. Format: ISO 8601.</summary>
        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }
        /// <summary>User ID who owns the record</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
        /// <summary>Player record data, should be in valid json format</summary>
        [JsonProperty("value")]
        public Dictionary<string, object> Value { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsPlayerRecordResponseSetBy
    {
        [EnumMember(Value = "CLIENT")]
        CLIENT,
        [EnumMember(Value = "SERVER")]
        SERVER
    }

    /// <summary>Player record size information including current usage and remaining capacity.</summary>
    public class ModelsPlayerRecordSizeResponse
    {
        /// <summary>Player record current size</summary>
        [JsonProperty("current_size")]
        public long CurrentSize { get; set; }
        /// <summary>Player record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Player record remaining size</summary>
        [JsonProperty("remaining_size")]
        public long RemainingSize { get; set; }
        /// <summary>User ID who owns the record</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

    /// <summary>Request body for configuring the CloudSave extend plugin.</summary>
    public class ModelsPluginRequest
    {
        /// <summary>Config for APP extend type</summary>
        [JsonProperty("appConfig")]
        public ModelsAppConfig? AppConfig { get; set; }
        /// <summary>Config for CUSTOM extend type</summary>
        [JsonProperty("customConfig")]
        public ModelsCustomConfig? CustomConfig { get; set; }
        /// <summary>Custom validation hooks available for extension.</summary>
        [JsonProperty("customFunction")]
        public ModelsCustomFunction CustomFunction { get; set; }
        /// <summary>Plugin extend type</summary>
        [JsonProperty("extendType")]
        public ModelsPluginRequestExtendType ExtendType { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsPluginRequestExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>Current configuration of the CloudSave extend plugin.</summary>
    public class ModelsPluginResponse
    {
        /// <summary>Config for APP extend type</summary>
        [JsonProperty("appConfig")]
        public ModelsAppConfig? AppConfig { get; set; }
        /// <summary>Config for CUSTOM extend type</summary>
        [JsonProperty("customConfig")]
        public ModelsCustomConfig? CustomConfig { get; set; }
        /// <summary>Custom validation hooks available for extension.</summary>
        [JsonProperty("customFunction")]
        public ModelsCustomFunction CustomFunction { get; set; }
        /// <summary>Plugin extend type</summary>
        [JsonProperty("extendType")]
        public ModelsPluginResponseExtendType ExtendType { get; set; }
        /// <summary>Namespace of the game</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsPluginResponseExtendType
    {
        [EnumMember(Value = "APP")]
        APP,
        [EnumMember(Value = "CUSTOM")]
        CUSTOM
    }

    /// <summary>Request body for creating a new public game binary record.</summary>
    public class ModelsPublicGameBinaryRecordCreate
    {
        /// <summary>File extension identifying the binary format (e.g., `png`, `json`, `bin`).</summary>
        [JsonProperty("file_type")]
        public string FileType { get; set; }
        /// <summary>Game binary record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
    }

    /// <summary>Request body for creating a new public player binary record.</summary>
    public class ModelsPublicPlayerBinaryRecordCreate
    {
        /// <summary>File extension identifying the binary format (e.g., `png`, `json`, `bin`).</summary>
        [JsonProperty("file_type")]
        public string FileType { get; set; }
        /// <summary>Whether the record is publicly readable by other users. Defaults to `false`.</summary>
        [JsonProperty("is_public")]
        public bool? IsPublic { get; set; }
        /// <summary>Player binary record identifier</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
    }

    /// <summary>Standard error response containing an error code and human-readable message.</summary>
    public class ModelsResponseError
    {
        /// <summary>AccelByte error code identifying the error type.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable description of the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

    /// <summary>Tag entry with its creation timestamp.</summary>
    public class ModelsTagInfo
    {
        /// <summary>Timestamp of tag creation. Format: ISO 8601.</summary>
        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }
        /// <summary>The tag label string applied to categorise records.</summary>
        [JsonProperty("tag")]
        public string Tag { get; set; }
    }

    /// <summary>Request body for creating a record tag.</summary>
    public class ModelsTagRequest
    {
        /// <summary>Tag value to create.</summary>
        [JsonProperty("tag")]
        public string Tag { get; set; }
    }

    /// <summary>Time-to-live configuration controlling record expiry behavior.</summary>
    public class ModelsTTLConfigDTO
    {
        /// <summary>Action taken when the record expires. Valid values: DELETE.</summary>
        [JsonProperty("action")]
        public ModelsTTLConfigDTOAction Action { get; set; }
        /// <summary>Timestamp when the record expires. Format: RFC 3339 (ISO 8601).</summary>
        [JsonProperty("expires_at")]
        public string ExpiresAt { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsTTLConfigDTOAction
    {
        [EnumMember(Value = "DELETE")]
        DELETE
    }

    /// <summary>Request body for initiating a binary record upload.</summary>
    public class ModelsUploadBinaryRecordRequest
    {
        /// <summary>File extension identifying the binary format (e.g., `png`, `json`, `bin`).</summary>
        [JsonProperty("file_type")]
        public string FileType { get; set; }
    }

    /// <summary>Response after initiating a binary record upload, containing the presigned upload URL.</summary>
    public class ModelsUploadBinaryRecordResponse
    {
        /// <summary>MIME type for the upload request (e.g., `application/octet-stream`, `image/png`).</summary>
        [JsonProperty("content_type")]
        public string ContentType { get; set; }
        /// <summary>File location of the binary record</summary>
        [JsonProperty("file_location")]
        public string FileLocation { get; set; }
        /// <summary>URL for accessing the binary record</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
        /// <summary>Version of the binary file</summary>
        [JsonProperty("version")]
        public int Version { get; set; }
    }

    /// <summary>User ID and their corresponding record keys for a bulk operation.</summary>
    public class ModelsUserKeyRequest
    {
        /// <summary>Record keys to retrieve for this user.</summary>
        [JsonProperty("keys")]
        public List<string> Keys { get; set; }
        /// <summary>User ID who owns the record</summary>
        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

}