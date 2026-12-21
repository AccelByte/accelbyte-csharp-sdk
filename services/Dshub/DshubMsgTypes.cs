// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.

namespace AccelByte.SDK.Services.Dshub
{
    /// <summary>WS message type constants — wire strings used for dispatch.</summary>
    internal static class DshubMsgTypes
    {
        // ── Requests (client → server) ───────────────────────────────────────

        // ── Responses (server → client, correlated by id) ────────────────────

        // ── Notifications (server → client, unsolicited) ─────────────────────
        public const string ConnectedNotif = "DSHUB_CONNECTED";
        public const string DisconnectedNotif = "DSHUB_DISCONNECTED";
        public const string ServerClaimedNotif = "serverClaimed";
        public const string BackfillProposalNotif = "BACKFILL_PROPOSAL";
        public const string SessionMemberChangedNotif = "SESSION_MEMBER_CHANGED";
        public const string SessionEndedNotif = "SESSION_ENDED_NOTIF";
        public const string SessionServerSecretNotif = "SESSION_SERVER_SECRET";
        public const string BackfillTicketExpireNotif = "BACKFILL_TICKET_EXPIRE";

        // ── Unclassified ─────────────────────────────────────────────────────
        public const string MatchingAlly = "matchingAlly";
        public const string MatchingParty = "matchingParty";
        public const string MatchingPartyMember = "matchingPartyMember";
        public const string ProposedTeam = "proposedTeam";
        public const string BackfillTicket = "backfillTicket";
        public const string BackfillTicketPlayer = "backfillTicketPlayer";
        public const string SessionMember = "sessionMember";
        public const string SessionTeam = "sessionTeam";
        public const string SessionDSInformation = "sessionDSInformation";
        public const string SessionServer = "sessionServer";
        public const string SessionConfiguration = "sessionConfiguration";
    }
}