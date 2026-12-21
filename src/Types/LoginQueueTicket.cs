// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
// Shape matches oauthmodel.LoginQueueTicketResponse (IAM spec /v4/oauth/token 202 response)
// and apimodels.RefreshTicketResponse (loginqueue service spec).
using Newtonsoft.Json;

namespace AccelByte.SDK
{
    /// <summary>
    /// Login queue position snapshot. Passed to the onQueueUpdate callback in
    /// OAuth2Service.GrantTokenAsync on each poll while the server is under load.
    ///
    /// Developers never construct this directly — it is created internally by the SDK
    /// from the IAM /v4/oauth/token 202 response and subsequent queue polls.
    ///
    /// To cancel while queued: cancel the CancellationToken passed to GrantTokenAsync.
    /// The SDK will call DELETE on the ticket internally before propagating cancellation.
    /// </summary>
    public class LoginQueueTicket
    {
        /// <summary>Queue ticket identifier — pass to RefreshTicketAsync and ClaimQueueTicketAsync.</summary>
        [JsonProperty("ticket")]
        public string TicketId { get; set; }

        /// <summary>Current position in the login queue. 0 means ready to claim.</summary>
        [JsonProperty("position")]
        public int Position { get; set; }

        /// <summary>
        /// How often (in seconds) the client should call RefreshTicketAsync.
        /// Use this as the polling interval, NOT EstimatedWaitingTimeInSeconds.
        /// </summary>
        [JsonProperty("playerPollingTimeInSeconds")]
        public int PlayerPollingTimeInSeconds { get; set; }

        /// <summary>Total estimated wait before reaching position 0 (informational only).</summary>
        [JsonProperty("estimatedWaitingTimeInSeconds")]
        public int EstimatedWaitingTimeInSeconds { get; set; }

        /// <summary>Namespace this ticket belongs to.</summary>
        [JsonProperty("namespace")]
        public string Namespace { get; set; }

        /// <summary>
        /// Unix timestamp after which the reconnect window expires.
        /// If the client reconnects after this time, the ticket is invalid.
        /// </summary>
        [JsonProperty("reconnectExpiredAt")]
        public long ReconnectExpiredAt { get; set; }
    }
}
