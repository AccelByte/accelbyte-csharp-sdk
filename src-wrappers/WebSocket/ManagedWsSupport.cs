// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Shared plumbing for the ManagedXxxService wrappers (Porting Guide 6a):
    /// one connection per service, wrapped in <see cref="WsResilientConnection"/> so reconnect,
    /// backoff and fresh-token re-auth actually run.
    /// </summary>
    public static class ManagedWsSupport
    {
        /// <summary>
        /// Builds a dedicated connection for one WS service. <paramref name="socket"/> (or a new
        /// <see cref="DefaultWebSocketConnection"/>) is wrapped in a resilient connection that
        /// re-reads the bearer token from the instance's credential manager on every reconnect
        /// (<paramref name="authenticated"/> = false skips the token, for the unauthenticated Watchdog).
        /// </summary>
        /// <param name="sdk">Owning instance (credentials, scheduler, debugger, settings).</param>
        /// <param name="socket">Custom transport, or null for a new <see cref="DefaultWebSocketConnection"/>.</param>
        /// <param name="policy">Reconnect policy.</param>
        /// <param name="authenticated">False for services that send no bearer token (Watchdog); reconnects then reuse the first-connect headers.</param>
        /// <returns>The resilient connection wrapping the transport.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="sdk"/> or <paramref name="policy"/> is null.</exception>
        public static WsResilientConnection CreateConnection(
            AccelByteInstance sdk, IWebSocketConnection? socket, WsReconnectPolicy policy, bool authenticated = true)
        {
            if (sdk == null) throw new ArgumentNullException(nameof(sdk));
            if (policy == null) throw new ArgumentNullException(nameof(policy));
            var inner = socket ?? new DefaultWebSocketConnection(TimeSpan.FromMilliseconds(sdk.Settings.WsPingIntervalMs));
            return new WsResilientConnection(
                inner,
                policy,
                sdk.Scheduler,
                // Unauthenticated services (Watchdog) reuse the first-connect headers: no token fetch on reconnect.
                authenticated
                    ? async ct =>
                    {
                        var token = await sdk.Credentials.GetValidTokenAsync(ct).ConfigureAwait(false);
                        return new Dictionary<string, string> { ["Authorization"] = "Bearer " + token };
                    }
                    : (Func<CancellationToken, Task<Dictionary<string, string>>>?)null,
                sdk.Debugger);
        }

        /// <summary>Idempotent async dispose: the first call runs <paramref name="disconnect"/>, later calls do nothing. Close errors are swallowed.</summary>
        /// <param name="disposed">Flag shared with the caller; set to 1 by the first call.</param>
        /// <param name="disconnect">Close action to run once.</param>
        /// <returns>A task that completes when the close finished; already complete on repeat calls.</returns>
        public static System.Threading.Tasks.ValueTask DisposeAsyncCore(ref int disposed, Func<Task> disconnect)
        {
            if (System.Threading.Interlocked.Exchange(ref disposed, 1) != 0) return default;
            return new System.Threading.Tasks.ValueTask(CloseQuietly(disconnect));
        }

        private static async Task CloseQuietly(Func<Task> disconnect)
        {
            try { await disconnect().ConfigureAwait(false); } catch { }
        }

        /// <summary>Idempotent sync dispose; runs the close on the thread pool and waits at most 5 seconds. Close errors are swallowed.</summary>
        /// <param name="disposed">Flag shared with the caller; set to 1 by the first call.</param>
        /// <param name="disconnect">Close action to run once.</param>
        public static void DisposeBlocking(ref int disposed, Func<Task> disconnect)
        {
            if (System.Threading.Interlocked.Exchange(ref disposed, 1) != 0) return;
            try { Task.Run(disconnect).Wait(TimeSpan.FromSeconds(5)); } catch { }
        }

        /// <summary>
        /// Constructs a generated WS service whose (AccelByteInstance, IWebSocketConnection)
        /// constructor is not public. Temporary: remove once the template emits public constructors.
        /// </summary>
        /// <typeparam name="T">The generated WS service type.</typeparam>
        /// <param name="sdk">Owning instance, passed to the constructor.</param>
        /// <param name="conn">Connection, passed to the constructor.</param>
        /// <returns>The new service instance.</returns>
        /// <exception cref="InvalidOperationException"><typeparamref name="T"/> has no <c>(AccelByteInstance, IWebSocketConnection)</c> constructor.</exception>
        public static T CreateInternal<T>(AccelByteInstance sdk, IWebSocketConnection conn) where T : class
        {
            var ctor = typeof(T).GetConstructor(
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                new[] { typeof(AccelByteInstance), typeof(IWebSocketConnection) },
                null);
            if (ctor == null)
                throw new InvalidOperationException(
                    typeof(T).Name + " has no (AccelByteInstance, IWebSocketConnection) constructor.");
            return (T)ctor.Invoke(new object[] { sdk, conn });
        }
    }
}
