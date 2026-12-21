// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace AccelByte.SDK.Services.Ugc.Models
{
    /// <summary>Download count increment result for a content entry.</summary>
    public class ModelsAddDownloadCountResponse
    {
        /// <summary>Unique identifier for the content.</summary>
        [JsonProperty("contentId")]
        public string ContentId { get; set; }
    }

    /// <summary>Content creation parameters for admin-managed entries in the V2 format.</summary>
    public class ModelsAdminContentRequest
    {
        /// <summary>S3 content type</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Custom key-value attributes for the content entry.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the content file, such as png or mp4.</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>Display name of the content entry.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Share code for the content entry.</summary>
        [JsonProperty("shareCode")]
        public string? ShareCode { get; set; }
        /// <summary>Sub-type classification of the content.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>List of tags associated with the content entry.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Type classification of the content.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    /// <summary>Bulk content retrieval request for admin operations.</summary>
    public class ModelsAdminGetContentBulkRequest
    {
        /// <summary>List of content IDs to retrieve.</summary>
        [JsonProperty("contentIds")]
        public List<string> ContentIds { get; set; }
    }

    /// <summary>Content update parameters for admin-managed V2 entries.</summary>
    public class ModelsAdminUpdateContentRequest
    {
        /// <summary>Custom key-value attributes for the content entry.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Display name of the content entry.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Share code for the content entry.</summary>
        [JsonProperty("shareCode")]
        public string? ShareCode { get; set; }
        /// <summary>Sub-type classification of the content.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>List of tags associated with the content entry.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Type classification of the content.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    /// <summary>Content update parameters for admin-managed entries.</summary>
    public class ModelsAdminUpdateContentRequestV1
    {
        /// <summary>Content MIME type.</summary>
        [JsonProperty("contentType")]
        public string ContentType { get; set; }
        /// <summary>Custom key-value attributes for the content entry.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the content file.</summary>
        [JsonProperty("fileExtension")]
        public string FileExtension { get; set; }
        /// <summary>Display name of the content entry.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Extended metadata or custom attributes for the content entry.</summary>
        [JsonProperty("payload")]
        public string Payload { get; set; }
        /// <summary>Preview is legacy code, please use Screenshot instead</summary>
        [JsonProperty("preview")]
        public string Preview { get; set; }
        [JsonProperty("previewMetadata")]
        public ModelsPreviewMetadata? PreviewMetadata { get; set; }
        /// <summary>Share code for the content entry.</summary>
        [JsonProperty("shareCode")]
        public string? ShareCode { get; set; }
        /// <summary>Sub-type classification of the content.</summary>
        [JsonProperty("subType")]
        public string SubType { get; set; }
        /// <summary>List of tags associated with the content entry.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Type classification of the content.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
        /// <summary>Whether to update the content file when modifying the entry. Defaults to false when not specified.</summary>
        [JsonProperty("updateContentFile")]
        public bool UpdateContentFile { get; set; }
    }

    /// <summary>Staging content approval or rejection details.</summary>
    public class ModelsApproveStagingContentRequest
    {
        /// <summary>Whether to approve the staging content. Defaults to false when not specified.</summary>
        [JsonProperty("approved")]
        public bool Approved { get; set; }
        /// <summary>Review note or reason for the approval or rejection decision.</summary>
        [JsonProperty("note")]
        public string? Note { get; set; }
    }

    /// <summary>Channel creation or update parameters.</summary>
    public class ModelsChannelRequest
    {
        /// <summary>Unique identifier for the channel.</summary>
        [JsonProperty("id")]
        public string? Id { get; set; }
        /// <summary>Name of the channel.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Channel details returned from channel operations.</summary>
    public class ModelsChannelResponse
    {
        /// <summary>Unique identifier for the channel.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Name of the channel.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the channel belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Parent namespace of the channel.</summary>
        [JsonProperty("parentNamespace")]
        public string? ParentNamespace { get; set; }
        /// <summary>AccelByte user ID of the channel owner.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>UGC configuration key-value pair.</summary>
    public class ModelsConfigResponse
    {
        /// <summary>Configuration key name.</summary>
        [JsonProperty("key")]
        public string Key { get; set; }
        /// <summary>Namespace the configuration applies to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Current value for the configuration key.</summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    /// <summary>Record of a user who downloaded a content entry.</summary>
    public class ModelsContentDownloaderResponse
    {
        /// <summary>Unique identifier for the content.</summary>
        [JsonProperty("contentId")]
        public string ContentId { get; set; }
        /// <summary>Download timestamp in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        /// <summary>Identifier of the user who downloaded the content.</summary>
        [JsonProperty("downloadedBy")]
        public string DownloadedBy { get; set; }
        /// <summary>Namespace the content belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>V2 content entry details including download and metadata information.</summary>
    public class ModelsContentDownloadResponse
    {
        /// <summary>Unique identifier for the channel.</summary>
        [JsonProperty("channelId")]
        public string ChannelId { get; set; }
        /// <summary>Creation timestamp in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        [JsonProperty("creatorFollowState")]
        public ModelsCreatorFollowState CreatorFollowState { get; set; }
        /// <summary>Custom key-value attributes for the content entry.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Total number of downloads for the content entry.</summary>
        [JsonProperty("downloadCount")]
        public int DownloadCount { get; set; }
        /// <summary>File extension of the content file.</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>List of groups this content belongs to.</summary>
        [JsonProperty("groups")]
        public List<string>? Groups { get; set; }
        /// <summary>Unique identifier for the content.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Hides the content entry from public listings when true.</summary>
        [JsonProperty("isHidden")]
        public bool IsHidden { get; set; }
        /// <summary>Whether the content is official.</summary>
        [JsonProperty("isOfficial")]
        public bool IsOfficial { get; set; }
        /// <summary>Number of likes the content has received.</summary>
        [JsonProperty("likeCount")]
        public int LikeCount { get; set; }
        [JsonProperty("likeState")]
        public ModelsLikeState? LikeState { get; set; }
        /// <summary>Display name of the content entry.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the content belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>List of download URLs for the content file.</summary>
        [JsonProperty("payloadURL")]
        public List<ModelsPayloadURL>? PayloadURL { get; set; }
        /// <summary>List of screenshots for the content entry.</summary>
        [JsonProperty("screenshots")]
        public List<ModelsScreenshotResponse>? Screenshots { get; set; }
        /// <summary>Share code for the content entry.</summary>
        [JsonProperty("shareCode")]
        public string ShareCode { get; set; }
        /// <summary>Sub-type classification of the content.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>List of tags associated with the content entry.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Type classification of the content.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
        /// <summary>Timestamp when the content was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedTime")]
        public string? UpdatedTime { get; set; }
        /// <summary>AccelByte user ID of the content creator.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Content entry details including download and metadata information.</summary>
    public class ModelsContentDownloadResponseV1
    {
        /// <summary>Unique identifier for the channel.</summary>
        [JsonProperty("channelId")]
        public string ChannelId { get; set; }
        /// <summary>Creation timestamp in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        [JsonProperty("creatorFollowState")]
        public ModelsCreatorFollowState CreatorFollowState { get; set; }
        /// <summary>Deprecated. The creator name is no longer populated.</summary>
        [JsonProperty("creatorName")]
        public string CreatorName { get; set; }
        /// <summary>Custom key-value attributes for the content entry.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Total number of downloads for the content entry.</summary>
        [JsonProperty("downloadCount")]
        public int DownloadCount { get; set; }
        /// <summary>File extension of the content file.</summary>
        [JsonProperty("fileExtension")]
        public string FileExtension { get; set; }
        /// <summary>List of groups this content belongs to.</summary>
        [JsonProperty("groups")]
        public List<string>? Groups { get; set; }
        /// <summary>Unique identifier for the content.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Hides the content entry from public listings when true.</summary>
        [JsonProperty("isHidden")]
        public bool IsHidden { get; set; }
        /// <summary>Whether the content is official.</summary>
        [JsonProperty("isOfficial")]
        public bool IsOfficial { get; set; }
        /// <summary>Number of likes the content has received.</summary>
        [JsonProperty("likeCount")]
        public int LikeCount { get; set; }
        [JsonProperty("likeState")]
        public ModelsLikeState? LikeState { get; set; }
        /// <summary>Display name of the content entry.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the content belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Extended metadata or custom attributes for the content entry.</summary>
        [JsonProperty("payload")]
        public string? Payload { get; set; }
        /// <summary>List of download URLs for the content file.</summary>
        [JsonProperty("payloadURL")]
        public List<ModelsPayloadURL>? PayloadURL { get; set; }
        /// <summary>List of preview image URLs.</summary>
        [JsonProperty("previewURL")]
        public List<ModelsPreviewURL>? PreviewURL { get; set; }
        /// <summary>List of screenshots for the content entry.</summary>
        [JsonProperty("screenshots")]
        public List<ModelsScreenshotResponse>? Screenshots { get; set; }
        /// <summary>Share code for the content entry.</summary>
        [JsonProperty("shareCode")]
        public string ShareCode { get; set; }
        /// <summary>Sub-type classification of the content.</summary>
        [JsonProperty("subType")]
        public string SubType { get; set; }
        /// <summary>List of tags associated with the content entry.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Type classification of the content.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
        /// <summary>Timestamp when the content was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedTime")]
        public string UpdatedTime { get; set; }
        /// <summary>AccelByte user ID of the content creator.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Like or unlike status update for a content entry.</summary>
    public class ModelsContentLikeRequest
    {
        /// <summary>Whether to like the content. Set to true to like, false to unlike.</summary>
        [JsonProperty("likeStatus")]
        public bool LikeStatus { get; set; }
    }

    /// <summary>Result of a like status update for a content entry.</summary>
    public class ModelsContentLikeResponse
    {
        /// <summary>Unique identifier for the content.</summary>
        [JsonProperty("contentId")]
        public string ContentId { get; set; }
        /// <summary>Whether the user has liked this content entry.</summary>
        [JsonProperty("likeStatus")]
        public bool LikeStatus { get; set; }
    }

    /// <summary>Record of a user who liked a content entry.</summary>
    public class ModelsContentLikersResponse
    {
        /// <summary>Unique identifier for the content.</summary>
        [JsonProperty("contentId")]
        public string ContentId { get; set; }
        /// <summary>Like timestamp in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        /// <summary>Identifier of the user who liked the content.</summary>
        [JsonProperty("likedBy")]
        public string LikedBy { get; set; }
        /// <summary>Namespace the content belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
    }

    /// <summary>Content creation parameters in the V2 format.</summary>
    public class ModelsContentRequest
    {
        /// <summary>S3 content type</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Custom key-value attributes for the content entry.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the content file.</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>Display name of the content entry.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Sub-type classification of the content.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>List of tags associated with the content entry.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Type classification of the content.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    /// <summary>Snapshot metadata for a content file, including its URL and file extension.</summary>
    public class ModelsContentSnapshot
    {
        /// <summary>File extension of the snapshot file.</summary>
        [JsonProperty("fileExtension")]
        public string FileExtension { get; set; }
        /// <summary>Name of the content snapshot.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>URL of the content snapshot file.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>A snapshot of a content entry at a specific version, including the version identifier, content state, and last updated timestamp.</summary>
    public class ModelsContentVersionResponse
    {
        [JsonProperty("content")]
        public ModelsContentSnapshot Content { get; set; }
        /// <summary>Unique identifier for the content version.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Timestamp when the version was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
        /// <summary>Version identifier for the content.</summary>
        [JsonProperty("version")]
        public string Version { get; set; }
    }

    /// <summary>Parameters for copying a content entry to a different channel.</summary>
    public class ModelsCopyContentRequest
    {
        /// <summary>Custom key-value attributes for the copied content entry.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>Display name for the copied content entry.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Sub-type classification of the content.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>List of tags associated with the copied content entry.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Unique identifier of the target channel to copy the content into.</summary>
        [JsonProperty("targetChannelId")]
        public string TargetChannelId { get; set; }
        /// <summary>Type classification of the content.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    /// <summary>Details for creating UGC content via S3 direct upload, including metadata and optional categorisation.</summary>
    public class ModelsCreateContentRequestS3
    {
        /// <summary>Content MIME type.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Arbitrary key-value metadata attached to the content.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the uploaded content (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>Display name of the content.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Preview is legacy code, please use Screenshot instead</summary>
        [JsonProperty("preview")]
        public string Preview { get; set; }
        [JsonProperty("previewMetadata")]
        public ModelsPreviewMetadata? PreviewMetadata { get; set; }
        /// <summary>Short alphanumeric code used to share the content with other users.</summary>
        [JsonProperty("shareCode")]
        public string? ShareCode { get; set; }
        /// <summary>Sub-category of the content type.</summary>
        [JsonProperty("subType")]
        public string SubType { get; set; }
        /// <summary>List of tags associated with the content.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Top-level category of the content.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Response returned after successfully creating V2 UGC content, including identifiers, metadata, and download URLs.</summary>
    public class ModelsCreateContentResponse
    {
        /// <summary>Unique identifier for the channel the content belongs to.</summary>
        [JsonProperty("channelId")]
        public string ChannelId { get; set; }
        /// <summary>Publication status of the content.</summary>
        [JsonProperty("contentStatus")]
        public ModelsCreateContentResponseContentStatus ContentStatus { get; set; }
        /// <summary>S3 content type</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Creation timestamp in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        /// <summary>Arbitrary key-value metadata attached to the content.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the content (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>Storage location path of the content file.</summary>
        [JsonProperty("fileLocation")]
        public string FileLocation { get; set; }
        /// <summary>Unique identifier for the content.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Hides the content entry from public listings when true. Defaults to false.</summary>
        [JsonProperty("isHidden")]
        public bool IsHidden { get; set; }
        /// <summary>Whether an administrator has marked the content as official. Defaults to false.</summary>
        [JsonProperty("isOfficial")]
        public bool IsOfficial { get; set; }
        /// <summary>Display name of the content.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the content belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Parent namespace of the content, used in cross-namespace scenarios.</summary>
        [JsonProperty("parentNamespace")]
        public string ParentNamespace { get; set; }
        /// <summary>List of signed download URLs for the content file.</summary>
        [JsonProperty("payloadURL")]
        public List<ModelsPayloadURL>? PayloadURL { get; set; }
        /// <summary>ShareCode will be empty if content is under review</summary>
        [JsonProperty("shareCode")]
        public string ShareCode { get; set; }
        /// <summary>Sub-category of the content type.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>List of tags associated with the content.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Top-level category of the content.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
        /// <summary>Timestamp when the content was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedTime")]
        public string? UpdatedTime { get; set; }
        /// <summary>AccelByte user ID of the content creator.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsCreateContentResponseContentStatus
    {
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED,
        [EnumMember(Value = "UNDER_REVIEW")]
        UNDERREVIEW
    }

    /// <summary>Response returned after successfully creating UGC content, including identifiers, metadata, and download URLs.</summary>
    public class ModelsCreateContentResponseV1
    {
        /// <summary>Unique identifier for the channel the content belongs to.</summary>
        [JsonProperty("channelId")]
        public string ChannelId { get; set; }
        /// <summary>Publication status of the content.</summary>
        [JsonProperty("contentStatus")]
        public ModelsCreateContentResponseV1ContentStatus? ContentStatus { get; set; }
        /// <summary>Content MIME type.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Creation timestamp in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        /// <summary>Deprecated. The creator name is no longer populated.</summary>
        [JsonProperty("creatorName")]
        public string CreatorName { get; set; }
        /// <summary>Arbitrary key-value metadata attached to the content.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the content (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string FileExtension { get; set; }
        /// <summary>Unique identifier for the content.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Hides the content entry from public listings when true. Defaults to false.</summary>
        [JsonProperty("isHidden")]
        public bool IsHidden { get; set; }
        /// <summary>Whether an administrator has marked the content as official. Defaults to false.</summary>
        [JsonProperty("isOfficial")]
        public bool IsOfficial { get; set; }
        /// <summary>Display name of the content.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the content belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Parent namespace of the content, used in cross-namespace scenarios.</summary>
        [JsonProperty("parentNamespace")]
        public string ParentNamespace { get; set; }
        /// <summary>List of signed download URLs for the content file.</summary>
        [JsonProperty("payloadURL")]
        public List<ModelsPayloadURL>? PayloadURL { get; set; }
        /// <summary>Preview is legacy code, please use Screenshot instead</summary>
        [JsonProperty("preview")]
        public string Preview { get; set; }
        /// <summary>List of signed URLs for downloading the content preview.</summary>
        [JsonProperty("previewURL")]
        public List<ModelsPreviewURL>? PreviewURL { get; set; }
        /// <summary>ShareCode will be empty if content is under review</summary>
        [JsonProperty("shareCode")]
        public string ShareCode { get; set; }
        /// <summary>Sub-category of the content type.</summary>
        [JsonProperty("subType")]
        public string SubType { get; set; }
        /// <summary>List of tags associated with the content.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Top-level category of the content.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
        /// <summary>Timestamp when the content was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedTime")]
        public string UpdatedTime { get; set; }
        /// <summary>AccelByte user ID of the content creator.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsCreateContentResponseV1ContentStatus
    {
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED,
        [EnumMember(Value = "UNDER_REVIEW")]
        UNDERREVIEW
    }

    /// <summary>Details for creating a content group, specifying its name and member content IDs.</summary>
    public class ModelsCreateGroupRequest
    {
        /// <summary>List of content entries to include in the group.</summary>
        [JsonProperty("contents")]
        public List<string> Contents { get; set; }
        /// <summary>Display name of the content group.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Response returned after successfully creating a content group.</summary>
    public class ModelsCreateGroupResponse
    {
        /// <summary>List of content entries in the group.</summary>
        [JsonProperty("contents")]
        public List<string> Contents { get; set; }
        /// <summary>Creation timestamp in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdAt")]
        public string CreatedAt { get; set; }
        /// <summary>Unique identifier for the content group.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Display name of the content group.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the group belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Parent namespace of the group, used in cross-namespace scenarios.</summary>
        [JsonProperty("parentNamespace")]
        public string ParentNamespace { get; set; }
        /// <summary>AccelByte user ID of the group creator.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Details for uploading screenshots associated with content.</summary>
    public class ModelsCreateScreenshotRequest
    {
        /// <summary>List of screenshot entries to upload.</summary>
        [JsonProperty("screenshots")]
        public List<ModelsCreateScreenshotRequestItem> Screenshots { get; set; }
    }

    /// <summary>A single screenshot entry for upload, including file metadata and an optional caption.</summary>
    public class ModelsCreateScreenshotRequestItem
    {
        /// <summary>MIME format of the screenshot.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Optional caption or description for the screenshot.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>File extension of the screenshot (e.g. png, jpg).</summary>
        [JsonProperty("fileExtension")]
        public ModelsCreateScreenshotRequestItemFileExtension FileExtension { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsCreateScreenshotRequestItemFileExtension
    {
        [EnumMember(Value = "bmp")]
        Bmp,
        [EnumMember(Value = "jfif")]
        Jfif,
        [EnumMember(Value = "jpeg")]
        Jpeg,
        [EnumMember(Value = "jpg")]
        Jpg,
        [EnumMember(Value = "pjp")]
        Pjp,
        [EnumMember(Value = "png")]
        Png
    }

    /// <summary>Response returned after successfully uploading content screenshots.</summary>
    public class ModelsCreateScreenshotResponse
    {
        /// <summary>List of uploaded screenshot entries with their metadata.</summary>
        [JsonProperty("screenshots")]
        public List<ModelsScreenshotResponse> Screenshots { get; set; }
    }

    /// <summary>Details for creating a UGC tag.</summary>
    public class ModelsCreateTagRequest
    {
        /// <summary>The tag string to create.</summary>
        [JsonProperty("tag")]
        public string Tag { get; set; }
    }

    /// <summary>Response returned after successfully creating a UGC tag.</summary>
    public class ModelsCreateTagResponse
    {
        /// <summary>Unique identifier for the tag.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the tag belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>The tag string value.</summary>
        [JsonProperty("tag")]
        public string Tag { get; set; }
    }

    /// <summary>Details for creating a UGC content type with optional sub-types.</summary>
    public class ModelsCreateTypeRequest
    {
        /// <summary>List of sub-type strings belonging to this content type.</summary>
        [JsonProperty("subtype")]
        public List<string> Subtype { get; set; }
        /// <summary>Name of the content type to create.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Response returned after successfully creating a UGC content type.</summary>
    public class ModelsCreateTypeResponse
    {
        /// <summary>Unique identifier for the content type.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the content type belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Parent namespace of the content type, used in cross-namespace scenarios.</summary>
        [JsonProperty("parentNamespace")]
        public string ParentNamespace { get; set; }
        /// <summary>List of sub-type strings belonging to this content type.</summary>
        [JsonProperty("subtype")]
        public List<string> Subtype { get; set; }
        /// <summary>Name of the content type.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Follow state between the current user and a content creator.</summary>
    public class ModelsCreatorFollowState
    {
        /// <summary>Whether the current user is following the creator.</summary>
        [JsonProperty("state")]
        public bool State { get; set; }
        /// <summary>AccelByte user ID of the creator.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Summary profile of a UGC content creator including follower counts and liked content totals.</summary>
    public class ModelsCreatorOverviewResponse
    {
        /// <summary>Number of followers</summary>
        [JsonProperty("followCount")]
        public int FollowCount { get; set; }
        /// <summary>Number of other creators this creator is following.</summary>
        [JsonProperty("followingCount")]
        public int FollowingCount { get; set; }
        /// <summary>Unique identifier for the creator.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the creator belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Parent namespace of the creator, used in cross-namespace scenarios.</summary>
        [JsonProperty("parentNamespace")]
        public string ParentNamespace { get; set; }
        /// <summary>Total all other user's like to creator content</summary>
        [JsonProperty("totalLikedContent")]
        public long TotalLikedContent { get; set; }
    }

    /// <summary>Full profile of a UGC content creator including follower counts, liked content totals, and follow state.</summary>
    public class ModelsCreatorResponse
    {
        [JsonProperty("creatorFollowState")]
        public ModelsCreatorFollowState CreatorFollowState { get; set; }
        /// <summary>Number of followers</summary>
        [JsonProperty("followCount")]
        public int FollowCount { get; set; }
        /// <summary>Number of other creators this creator is following.</summary>
        [JsonProperty("followingCount")]
        public int FollowingCount { get; set; }
        /// <summary>Unique identifier for the creator.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Namespace the creator belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Parent namespace of the creator, used in cross-namespace scenarios.</summary>
        [JsonProperty("parentNamespace")]
        public string ParentNamespace { get; set; }
        /// <summary>Total all other user's like to creator content</summary>
        [JsonProperty("totalLikedContent")]
        public long TotalLikedContent { get; set; }
    }

    /// <summary>Details for generating a pre-signed S3 upload URL for UGC content.</summary>
    public class ModelsGenerateContentUploadURLRequest
    {
        /// <summary>S3 content type</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>File extension of the content to upload (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
    }

    /// <summary>Response containing the pre-signed S3 upload URL for UGC content.</summary>
    public class ModelsGenerateContentUploadURLResponse
    {
        /// <summary>S3 content type</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>File extension of the content to upload (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>S3 file location</summary>
        [JsonProperty("fileLocation")]
        public string FileLocation { get; set; }
        /// <summary>Pre-signed URL for uploading the content file directly to S3.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>Details for bulk-fetching content by share codes.</summary>
    public class ModelsGetContentBulkByShareCodesRequest
    {
        /// <summary>List of share codes identifying the content items to retrieve.</summary>
        [JsonProperty("shareCodes")]
        public List<string> ShareCodes { get; set; }
    }

    /// <summary>Response containing the preview data and URL for UGC content.</summary>
    public class ModelsGetContentPreviewResponse
    {
        /// <summary>Preview is legacy code, please use Screenshot instead</summary>
        [JsonProperty("preview")]
        public string Preview { get; set; }
        [JsonProperty("previewURL")]
        public ModelsPreviewURL? PreviewURL { get; set; }
    }

    /// <summary>Details for toggling the visibility of UGC content.</summary>
    public class ModelsHideContentRequest
    {
        /// <summary>Whether to hide the content from public listing. Set to true to hide, false to show.</summary>
        [JsonProperty("isHidden")]
        public bool IsHidden { get; set; }
    }

    /// <summary>Like state between the current user and a content item.</summary>
    public class ModelsLikeState
    {
        /// <summary>Whether the current user has liked the content.</summary>
        [JsonProperty("state")]
        public bool State { get; set; }
        /// <summary>AccelByte user ID of the user.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Response containing the list of versions for a UGC content item.</summary>
    public class ModelsListContentVersionsResponse
    {
        /// <summary>List of content version entries.</summary>
        [JsonProperty("data")]
        public List<ModelsContentVersionResponse> Data { get; set; }
    }

    /// <summary>Paginated list of users who have downloaded a content item.</summary>
    public class ModelsPaginatedContentDownloaderResponse
    {
        /// <summary>List of downloader entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsContentDownloaderResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of V2 content download entries.</summary>
    public class ModelsPaginatedContentDownloadResponse
    {
        /// <summary>List of V2 content download entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsContentDownloadResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of content download entries.</summary>
    public class ModelsPaginatedContentDownloadResponseV1
    {
        /// <summary>List of content download entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsContentDownloadResponseV1> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of users who have liked a content item.</summary>
    public class ModelsPaginatedContentLikersResponse
    {
        /// <summary>List of liker entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsContentLikersResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of creator overview profiles.</summary>
    public class ModelsPaginatedCreatorOverviewResponse
    {
        /// <summary>List of creator overview entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsCreatorOverviewResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of UGC channels.</summary>
    public class ModelsPaginatedGetChannelResponse
    {
        /// <summary>List of channel entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsChannelResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of UGC configuration entries.</summary>
    public class ModelsPaginatedGetConfigsResponse
    {
        /// <summary>List of configuration entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsConfigResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of UGC tags.</summary>
    public class ModelsPaginatedGetTagResponse
    {
        /// <summary>List of tag entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsCreateTagResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of UGC content types.</summary>
    public class ModelsPaginatedGetTypeResponse
    {
        /// <summary>List of content type entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsCreateTypeResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of UGC content groups.</summary>
    public class ModelsPaginatedGroupResponse
    {
        /// <summary>List of content group entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsCreateGroupResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Paginated list of staging content items awaiting review.</summary>
    public class ModelsPaginatedListStagingContentResponse
    {
        /// <summary>List of staging content entries for the current page.</summary>
        [JsonProperty("data")]
        public List<ModelsStagingContentResponse> Data { get; set; }
        [JsonProperty("paging")]
        public ModelsPagingCursor Paging { get; set; }
    }

    /// <summary>Cursor-based pagination envelope providing navigation links for the result set.</summary>
    public class ModelsPagingCursor
    {
        /// <summary>Cursor pointing to the first page of results.</summary>
        [JsonProperty("first")]
        public string First { get; set; }
        /// <summary>Cursor pointing to the last page of results.</summary>
        [JsonProperty("last")]
        public string Last { get; set; }
        /// <summary>Cursor pointing to the next page of results. Absent when on the last page.</summary>
        [JsonProperty("next")]
        public string Next { get; set; }
        /// <summary>Cursor pointing to the previous page of results. Absent when on the first page.</summary>
        [JsonProperty("previous")]
        public string Previous { get; set; }
    }

    /// <summary>Signed URL for downloading a content file.</summary>
    public class ModelsPayloadURL
    {
        /// <summary>Storage source identifier for the content file.</summary>
        [JsonProperty("source")]
        public string Source { get; set; }
        /// <summary>Signed URL for downloading the content file.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>Metadata describing the format of the content preview file.</summary>
    public class ModelsPreviewMetadata
    {
        /// <summary>MIME format of the preview.</summary>
        [JsonProperty("previewContentType")]
        public string PreviewContentType { get; set; }
        /// <summary>Extension used to determine the preview file format, such as jpg or png.</summary>
        [JsonProperty("previewFileExtension")]
        public string PreviewFileExtension { get; set; }
    }

    /// <summary>Signed URL for downloading a content preview file.</summary>
    public class ModelsPreviewURL
    {
        /// <summary>Storage source identifier for the preview.</summary>
        [JsonProperty("source")]
        public string? Source { get; set; }
        /// <summary>Signed URL for downloading the preview file.</summary>
        [JsonProperty("url")]
        public string? Url { get; set; }
    }

    /// <summary>Details for creating or updating a UGC channel.</summary>
    public class ModelsPublicChannelRequest
    {
        /// <summary>Display name of the channel.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Details for publicly creating UGC content via S3 direct upload.</summary>
    public class ModelsPublicCreateContentRequestS3
    {
        /// <summary>Content MIME type.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Arbitrary key-value metadata attached to the content.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the uploaded content (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>Display name of the content.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Preview is legacy code, please use Screenshot instead</summary>
        [JsonProperty("preview")]
        public string Preview { get; set; }
        [JsonProperty("previewMetadata")]
        public ModelsPreviewMetadata? PreviewMetadata { get; set; }
        /// <summary>Sub-category of the content type.</summary>
        [JsonProperty("subType")]
        public string SubType { get; set; }
        /// <summary>List of tags associated with the content.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Top-level category of the content.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }

    /// <summary>Details for bulk-fetching public content by content IDs.</summary>
    public class ModelsPublicGetContentBulkRequest
    {
        /// <summary>List of content IDs to retrieve.</summary>
        [JsonProperty("contentIds")]
        public List<string> ContentIds { get; set; }
    }

    /// <summary>Metadata and download URL for a single content screenshot.</summary>
    public class ModelsScreenshotResponse
    {
        /// <summary>MIME format of the screenshot.</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>User-provided text describing the screenshot.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>File extension of the screenshot (e.g. png, jpg).</summary>
        [JsonProperty("fileExtension")]
        public string FileExtension { get; set; }
        /// <summary>Unique identifier for the screenshot.</summary>
        [JsonProperty("screenshotId")]
        public string ScreenshotId { get; set; }
        /// <summary>Storage source identifier for the screenshot file.</summary>
        [JsonProperty("source")]
        public string Source { get; set; }
        /// <summary>Signed URL for downloading the screenshot.</summary>
        [JsonProperty("url")]
        public string Url { get; set; }
    }

    /// <summary>Details of a UGC content item in the staging queue, including its approval status and review note.</summary>
    public class ModelsStagingContentResponse
    {
        /// <summary>Unique identifier for the channel the staged content belongs to.</summary>
        [JsonProperty("channelId")]
        public string ChannelId { get; set; }
        /// <summary>Submission timestamp in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        /// <summary>Arbitrary key-value metadata attached to the staged content.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the staged content (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>Unique identifier for the staged content entry.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Display name of the staged content.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the staged content belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Note from the reviewer explaining the approval or rejection decision.</summary>
        [JsonProperty("note")]
        public string? Note { get; set; }
        /// <summary>List of signed download URLs for the staged content file.</summary>
        [JsonProperty("payloadURL")]
        public string? PayloadURL { get; set; }
        /// <summary>List of screenshots associated with the staged content.</summary>
        [JsonProperty("screenshots")]
        public List<ModelsScreenshotResponse>? Screenshots { get; set; }
        /// <summary>Current review status of the staged content (e.g. PENDING, APPROVED, REJECTED).</summary>
        [JsonProperty("status")]
        public ModelsStagingContentResponseStatus Status { get; set; }
        /// <summary>Sub-category of the content type.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>List of tags associated with the staged content.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Top-level category of the content.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
        /// <summary>Timestamp when the staged content was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedTime")]
        public string? UpdatedTime { get; set; }
        /// <summary>AccelByte user ID of the content submitter.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsStagingContentResponseStatus
    {
        [EnumMember(Value = "APPROVED")]
        APPROVED,
        [EnumMember(Value = "PENDING")]
        PENDING,
        [EnumMember(Value = "REJECTED")]
        REJECTED
    }

    /// <summary>Details for updating a UGC channel.</summary>
    public class ModelsUpdateChannelRequest
    {
        /// <summary>New display name for the channel.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>Details for updating a UGC configuration value.</summary>
    public class ModelsUpdateConfigRequest
    {
        /// <summary>New configuration value to set.</summary>
        [JsonProperty("value")]
        public string Value { get; set; }
    }

    /// <summary>Details for updating existing V2 UGC content metadata.</summary>
    public class ModelsUpdateContentRequest
    {
        /// <summary>Arbitrary key-value metadata attached to the content.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>New display name for the content.</summary>
        [JsonProperty("name")]
        public string? Name { get; set; }
        /// <summary>Sub-category of the content type.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>List of tags associated with the content.</summary>
        [JsonProperty("tags")]
        public List<string>? Tags { get; set; }
        /// <summary>Top-level category of the content.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    /// <summary>Details for updating existing UGC content metadata and optional file replacement.</summary>
    public class ModelsUpdateContentRequestV1
    {
        /// <summary>Content MIME type.</summary>
        [JsonProperty("contentType")]
        public string ContentType { get; set; }
        /// <summary>Arbitrary key-value metadata attached to the content.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the content (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string FileExtension { get; set; }
        /// <summary>New display name for the content.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Storage path of the new content file, if replacing the existing one.</summary>
        [JsonProperty("payload")]
        public string Payload { get; set; }
        /// <summary>Preview is legacy code, please use Screenshot instead</summary>
        [JsonProperty("preview")]
        public string Preview { get; set; }
        [JsonProperty("previewMetadata")]
        public ModelsPreviewMetadata? PreviewMetadata { get; set; }
        /// <summary>Sub-category of the content type.</summary>
        [JsonProperty("subType")]
        public string SubType { get; set; }
        /// <summary>List of tags associated with the content.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Top-level category of the content.</summary>
        [JsonProperty("type")]
        public string Type { get; set; }
        /// <summary>Whether to replace the existing content file. Set to true to upload a new file.</summary>
        [JsonProperty("updateContentFile")]
        public bool UpdateContentFile { get; set; }
    }

    /// <summary>Response returned after successfully updating V2 UGC content, including identifiers, metadata, and download URLs.</summary>
    public class ModelsUpdateContentResponse
    {
        /// <summary>Unique identifier for the channel the content belongs to.</summary>
        [JsonProperty("channelId")]
        public string ChannelId { get; set; }
        /// <summary>Publication status of the content.</summary>
        [JsonProperty("contentStatus")]
        public ModelsUpdateContentResponseContentStatus ContentStatus { get; set; }
        /// <summary>S3 content type</summary>
        [JsonProperty("contentType")]
        public string? ContentType { get; set; }
        /// <summary>Creation timestamp in ISO 8601 (RFC 3339) format.</summary>
        [JsonProperty("createdTime")]
        public string CreatedTime { get; set; }
        /// <summary>Arbitrary key-value metadata attached to the content.</summary>
        [JsonProperty("customAttributes")]
        public Dictionary<string, object>? CustomAttributes { get; set; }
        /// <summary>File extension of the content (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>Storage location path of the content file.</summary>
        [JsonProperty("fileLocation")]
        public string FileLocation { get; set; }
        /// <summary>Unique identifier for the content.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }
        /// <summary>Hides the content entry from public listings when true. Defaults to false.</summary>
        [JsonProperty("isHidden")]
        public bool IsHidden { get; set; }
        /// <summary>Whether an administrator has marked the content as official. Defaults to false.</summary>
        [JsonProperty("isOfficial")]
        public bool IsOfficial { get; set; }
        /// <summary>Display name of the content.</summary>
        [JsonProperty("name")]
        public string Name { get; set; }
        /// <summary>Namespace the content belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }
        /// <summary>Parent namespace of the content, used in cross-namespace scenarios.</summary>
        [JsonProperty("parentNamespace")]
        public string ParentNamespace { get; set; }
        /// <summary>List of signed download URLs for the content file.</summary>
        [JsonProperty("payloadURL")]
        public List<ModelsPayloadURL>? PayloadURL { get; set; }
        /// <summary>Short alphanumeric code used to share the content with other users.</summary>
        [JsonProperty("shareCode")]
        public string ShareCode { get; set; }
        /// <summary>Sub-category of the content type.</summary>
        [JsonProperty("subType")]
        public string? SubType { get; set; }
        /// <summary>List of tags associated with the content.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }
        /// <summary>Top-level category of the content.</summary>
        [JsonProperty("type")]
        public string? Type { get; set; }
        /// <summary>Timestamp when the content was last updated. Format: ISO 8601 (RFC 3339).</summary>
        [JsonProperty("updatedTime")]
        public string? UpdatedTime { get; set; }
        /// <summary>AccelByte user ID of the content creator.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    [Newtonsoft.Json.JsonConverter(typeof(AccelByte.SDK.Json.SafeStringEnumConverter))]
    public enum ModelsUpdateContentResponseContentStatus
    {
        [EnumMember(Value = "PUBLISHED")]
        PUBLISHED,
        [EnumMember(Value = "UNDER_REVIEW")]
        UNDERREVIEW
    }

    /// <summary>Details for updating the share code of a content item.</summary>
    public class ModelsUpdateContentShareCodeRequest
    {
        /// <summary>New short alphanumeric code for sharing the content.</summary>
        [JsonProperty("shareCode")]
        public string ShareCode { get; set; }
    }

    /// <summary>Details for updating the file location of V2 UGC content.</summary>
    public class ModelsUpdateFileLocationRequest
    {
        /// <summary>File extension of the new content file (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>New storage location path for the content file.</summary>
        [JsonProperty("fileLocation")]
        public string FileLocation { get; set; }
    }

    /// <summary>A single screenshot entry for update, including the screenshot ID and optional new caption.</summary>
    public class ModelsUpdateScreenshot
    {
        /// <summary>Optional new caption or description for the screenshot.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }
        /// <summary>Unique identifier of the screenshot to update.</summary>
        [JsonProperty("screenshotId")]
        public string ScreenshotId { get; set; }
    }

    /// <summary>Details for updating metadata of existing content screenshots.</summary>
    public class ModelsUpdateScreenshotRequest
    {
        /// <summary>List of screenshot entries with updated metadata.</summary>
        [JsonProperty("screenshots")]
        public List<ModelsUpdateScreenshot> Screenshots { get; set; }
    }

    /// <summary>Response returned after successfully updating content screenshots.</summary>
    public class ModelsUpdateScreenshotResponse
    {
        /// <summary>List of updated screenshot entries with their metadata.</summary>
        [JsonProperty("screenshots")]
        public List<ModelsUpdateScreenshot> Screenshots { get; set; }
    }

    /// <summary>Details for updating file details of a staged content item.</summary>
    public class ModelsUpdateStagingContentRequest
    {
        /// <summary>File extension of the new content file (e.g. png, mp4).</summary>
        [JsonProperty("fileExtension")]
        public string? FileExtension { get; set; }
        /// <summary>New storage location path for the staged content file.</summary>
        [JsonProperty("fileLocation")]
        public string FileLocation { get; set; }
    }

    /// <summary>Details for following or unfollowing a creator.</summary>
    public class ModelsUserFollowRequest
    {
        /// <summary>Whether to follow (true) or unfollow (false) the creator.</summary>
        [JsonProperty("followStatus")]
        public bool FollowStatus { get; set; }
    }

    /// <summary>Response returned after a follow or unfollow action.</summary>
    public class ModelsUserFollowResponse
    {
        /// <summary>Whether the current user is now following the creator.</summary>
        [JsonProperty("followStatus")]
        public bool FollowStatus { get; set; }
        /// <summary>AccelByte user ID of the creator the user is following or unfollowing.</summary>
        [JsonProperty("userId")]
        public string UserId { get; set; }
    }

    /// <summary>Standard error response containing an error code and message.</summary>
    public class ResponseError
    {
        /// <summary>Numeric error code identifying the error type.</summary>
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }
        /// <summary>Human-readable message describing the error.</summary>
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }
    }

}