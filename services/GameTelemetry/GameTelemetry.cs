// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Code generated. DO NOT EDIT.
using System.Collections.Generic;
using System.Threading.Tasks;
using AccelByte.SDK;
using GameTelemetryModels = AccelByte.SDK.Services.GameTelemetry.Models;

namespace AccelByte.SDK.Services.GameTelemetry
{




    public class GameTelemetry : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        // Use the sdk.GameTelemetry() extension method to obtain an instance.
        internal GameTelemetry(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GameTelemetryNamespacesAccessor Namespaces
        {
            get { return new GameTelemetryNamespacesAccessor(_sdk); }
        }

        public GameTelemetryEventsAccessor Events
        {
            get { return new GameTelemetryEventsAccessor(_sdk); }
        }

        public GameTelemetrySteamPlaytimeAccessor SteamPlaytime
        {
            get { return new GameTelemetrySteamPlaytimeAccessor(_sdk); }
        }

    }


    public class GameTelemetryNamespacesAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GameTelemetryNamespacesAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GameTelemetryNamespacesAdminAccessor Admin
        {
            get { return new GameTelemetryNamespacesAdminAccessor(_sdk); }
        }

    }

    public class GameTelemetryNamespacesAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GameTelemetryNamespacesAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GameTelemetryModels.ListBaseResponseStr> ListAsync(
            AdminNamespacesListRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminNamespacesResource(_sdk).ListAsync(req, ct);
        }

    }


    public class GameTelemetryEventsAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GameTelemetryEventsAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public GameTelemetryEventsAdminAccessor Admin
        {
            get { return new GameTelemetryEventsAdminAccessor(_sdk); }
        }

        public Task SaveAsync(
            EventsSaveRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new EventsResource(_sdk).SaveAsync(req, ct);
        }

    }

    public class GameTelemetryEventsAdminAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GameTelemetryEventsAdminAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GameTelemetryModels.PagedResponseGetNamespaceEventResponse> SearchAsync(
            AdminEventsSearchRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new AdminEventsResource(_sdk).SearchAsync(req, ct);
        }

    }


    public class GameTelemetrySteamPlaytimeAccessor
    {
        private readonly IAccelByteInstance _sdk;

        internal GameTelemetrySteamPlaytimeAccessor(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public Task<GameTelemetryModels.PlayTimeResponse> GetAsync(
            SteamPlaytimeGetRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SteamPlaytimeResource(_sdk).GetAsync(req, ct);
        }

        public Task<GameTelemetryModels.PlayTimeResponse> UpdateAsync(
            SteamPlaytimeUpdateRequest req,
            System.Threading.CancellationToken ct = default)
        {
            return new SteamPlaytimeResource(_sdk).UpdateAsync(req, ct);
        }

    }


    public static class GameTelemetryExtensions
    {
        public static GameTelemetry GameTelemetry(this IAccelByteInstance sdk)
        {
            sdk.RegisterService<GameTelemetry>((s) => new GameTelemetry(s));
            return sdk.Get<GameTelemetry>();
        }
    }
}