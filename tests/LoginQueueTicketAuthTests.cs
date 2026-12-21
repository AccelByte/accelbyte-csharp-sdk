// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;
using AccelByte.SDK.Services.IAM;
using AccelByte.SDK.Services.LoginQueue;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>Porting Guide 7 ticketAuth: queue refresh/cancel carry Authorization: Bearer TicketId, never an OAuth token.</summary>
    public class LoginQueueTicketAuthTests
    {
        private class ScriptedHttpClient : IHttpClient
        {
            public readonly List<HttpRequest> Requests = new List<HttpRequest>();
            public Func<HttpRequest, HttpResponse>? Handler;
            public event Action<HttpRequest, Exception> OnNetworkError = delegate { };
            public event Action<HttpRequest, HttpResponse> OnServerError = delegate { };
            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                lock (Requests) Requests.Add(req);
                return Task.FromResult(Handler!(req));
            }
        }

        private static HttpResponse Json(int status, string body)
            => new HttpResponse { StatusCode = status, Body = Encoding.UTF8.GetBytes(body) };

        private const string Ticket202 =
            "{\"ticket\":\"T-1\",\"position\":1,\"playerPollingTimeInSeconds\":1,\"estimatedWaitingTimeInSeconds\":3}";

        private static AccelByteInstance Sdk(IHttpClient http) =>
            new AccelByteInstance(new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io")
                .WithClientID("cid").WithClientSecret("sec").WithNamespace("ns")
                .WithHttpClient(http)
                .WithCredentialManager(new StubCredentialManager()));

        [Test]
        public void GeneratedQueueService_RefreshAndCancel_SendTicketBearer()
        {
            var http = new ScriptedHttpClient
            {
                Handler = r => Json(200, "{\"position\":0}"),
            };
            var q = new QueueResource(Sdk(http));
            Async.Run(() => q.RefreshTicketAsync(new QueueRefreshTicketRequest("T-9")));
            Async.Run(() => q.CancelTicketAsync(new QueueCancelTicketRequest("T-9")));

            Assert.AreEqual("Bearer T-9", http.Requests[0].Headers["Authorization"]);
            Assert.AreEqual("GET", http.Requests[0].Method);
            Assert.AreEqual("Bearer T-9", http.Requests[1].Headers["Authorization"]);
            Assert.AreEqual("DELETE", http.Requests[1].Method);
        }

        [Test]
        public void WrapperPoll_UsesTicketBearer_NotOAuthToken()
        {
            var http = new ScriptedHttpClient();
            http.Handler = r =>
            {
                if (r.Method == "POST" && r.URL.Contains("/iam/v4/oauth/token") && r.Body != null
                    && Encoding.UTF8.GetString(r.Body).Contains("password"))
                    return Json(202, Ticket202);
                if (r.Method == "GET" && r.URL.Contains("/login-queue/"))
                    return Json(200, "{\"position\":0,\"playerPollingTimeInSeconds\":1}");
                // claim: fail so the test does not need a JWT/JWKS
                return Json(500, "{\"errorCode\":1,\"errorMessage\":\"stop\"}");
            };
            var oauth = Sdk(http).IAM().OAuth2();

            Assert.ThrowsAsync<AccelByteServiceException>(() => oauth.LoginWithEmailAsync("u@x.io", "pw"));

            HttpRequest? poll = null;
            lock (http.Requests) poll = http.Requests.Find(r => r.Method == "GET" && r.URL.Contains("/login-queue/"));
            Assert.IsNotNull(poll, "queue was polled");
            Assert.AreEqual("Bearer T-1", poll!.Headers["Authorization"]);
            StringAssert.Contains("/login-queue/v1/namespaces/ns/ticket", poll.URL);
        }

        [Test]
        public void WrapperCancel_DuringDelay_SendsDeleteWithTicketBearer()
        {
            var http = new ScriptedHttpClient();
            using var cts = new CancellationTokenSource();
            http.Handler = r =>
            {
                if (r.Method == "POST") { cts.CancelAfter(100); return Json(202, Ticket202); }
                return Json(204, "");
            };
            var oauth = Sdk(http).IAM().OAuth2();

            Assert.CatchAsync<OperationCanceledException>(() => oauth.LoginWithEmailAsync("u@x.io", "pw", null, cts.Token));

            HttpRequest? del;
            lock (http.Requests) del = http.Requests.Find(r => r.Method == "DELETE");
            Assert.IsNotNull(del, "ticket cancelled");
            Assert.AreEqual("Bearer T-1", del!.Headers["Authorization"]);
        }

        [Test]
        public void WrapperCancel_DuringPollCall_StillCancelsTicket()
        {
            var http = new ScriptedHttpClient();
            using var cts = new CancellationTokenSource();
            http.Handler = r =>
            {
                if (r.Method == "POST") return Json(202, Ticket202);
                if (r.Method == "GET") { cts.Cancel(); throw new TaskCanceledException(); }
                return Json(204, "");
            };
            var oauth = Sdk(http).IAM().OAuth2();

            Assert.CatchAsync<OperationCanceledException>(() => oauth.LoginWithEmailAsync("u@x.io", "pw", null, cts.Token));

            HttpRequest? del;
            lock (http.Requests) del = http.Requests.Find(r => r.Method == "DELETE");
            Assert.IsNotNull(del, "ticket cancelled even though the poll itself was cancelled");
            Assert.AreEqual("Bearer T-1", del!.Headers["Authorization"]);
        }
    }
}
