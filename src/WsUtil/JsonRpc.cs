// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
// JSON-RPC 2.0 helpers for the Chat WebSocket service.
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Threading;

namespace AccelByte.SDK.WsUtil
{
    /// <summary>The Chat v2 framing markers.</summary>
    public static class JsonRpcFrame
    {
        public const string Start = "CaSr";
        public const string End   = "CaEd";
    }

    /// <summary>Parsed JSON-RPC 2.0 envelope.</summary>
    public class JsonRpcEnvelope
    {
        [JsonProperty("jsonrpc")] public string   JsonRpc { get; set; }
        [JsonProperty("id")]      public string   Id      { get; set; }   // normalised to string
        [JsonProperty("method")]  public string   Method  { get; set; }
        [JsonProperty("params")]  public JToken   Params  { get; set; }
        [JsonProperty("result")]  public JToken   Result  { get; set; }
        [JsonProperty("error")]   public JToken   Error   { get; set; }
    }

    public static class JsonRpc
    {
        private static long idGen;

        /// <summary>Returns a unique string ID for a JSON-RPC request.</summary>
        public static string NewId() => Interlocked.Increment(ref idGen).ToString();

        /// <summary>
        /// Strips the CaSr / CaEd framing markers and parses the inner JSON-RPC 2.0 envelope.
        /// </summary>
        public static JsonRpcEnvelope Parse(string raw)
        {
            // Strip framing
            string inner = raw;
            if (inner.StartsWith(JsonRpcFrame.Start))
                inner = inner.Substring(JsonRpcFrame.Start.Length);
            if (inner.EndsWith(JsonRpcFrame.End))
                inner = inner.Substring(0, inner.Length - JsonRpcFrame.End.Length);
            inner = inner.Trim();

            if (string.IsNullOrEmpty(inner))
                throw new FormatException("jsonrpc: empty message");

            // Parse raw JSON to normalise id (might be number or string on wire)
            // Keep date-looking strings as strings: a field typed string (BanChatNotif.endDate) must keep the wire text.
            JObject jObj;
            using (var reader = new JsonTextReader(new System.IO.StringReader(inner)) { DateParseHandling = DateParseHandling.None })
                jObj = JObject.Load(reader);

            var env = new JsonRpcEnvelope
            {
                JsonRpc = (string)jObj["jsonrpc"],
                Method  = (string)jObj["method"],
                Params  = jObj["params"],
                Result  = jObj["result"],
                Error   = jObj["error"],
            };

            var rawId = jObj["id"];
            if (rawId != null && rawId.Type != JTokenType.Null)
                env.Id = rawId.Type == JTokenType.String
                    ? (string)rawId
                    : rawId.ToString();

            return env;
        }

        /// <summary>
        /// Serialises a JSON-RPC 2.0 request and wraps it in CaSr/CaEd framing markers.
        /// </summary>
        public static string Encode(string id, string method, object parameters)
        {
            if (parameters == null) parameters = new { };
            var msg = new
            {
                jsonrpc = "2.0",
                id,
                method,
                @params = parameters,
            };
            string json = JsonConvert.SerializeObject(msg, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
            });
            // Client sends plain JSON — no envelope framing.
            // The CaSr/CaEd headers tell the SERVER to wrap its outgoing messages;
            // they do NOT mean the client should wrap its requests.
            return json;
        }
    }
}
