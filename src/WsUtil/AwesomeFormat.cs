// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
// AccelByte "AwesomeFormat" — the text-based key-value WebSocket framing
// used by the Lobby service.
//
// Wire format (server → client):
//   type: <messageType>\n
//   id: <correlationId>\n
//   code: <errorCode>\n
//   \n
//   field1: value1\n
//   field2: value2\n
//
// The blank line separates the header block (type, id, code) from the payload.
// Client → server messages omit the blank-line separator.
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace AccelByte.SDK.WsUtil
{
    /// <summary>Parsed AwesomeFormat message.</summary>
    public class AwesomeMessage
    {
        public string                      Type   { get; set; }
        public long                        Id     { get; set; } = -1;
        public int                         Code   { get; set; }
        public Dictionary<string, string>  Fields { get; } = new Dictionary<string, string>();
    }

    public static class AwesomeFormat
    {
        /// <summary>Parses a raw AwesomeFormat string into an <see cref="AwesomeMessage"/>.</summary>
        /// <exception cref="FormatException">Thrown when the 'type' field is missing.</exception>
        public static AwesomeMessage Parse(string raw)
        {
            var msg       = new AwesomeMessage();
            bool inPayload = false;

            var lines = raw.Replace("\r\n", "\n").Split('\n');
            foreach (var line in lines)
            {
                if (line == "")
                {
                    inPayload = true;
                    continue;
                }

                int sep = line.IndexOf(": ", StringComparison.Ordinal);
                string k, v;
                if (sep < 0)
                {
                    k = line.Trim();
                    v = "";
                }
                else
                {
                    k = line.Substring(0, sep);
                    v = line.Substring(sep + 2);
                }

                if (inPayload)
                {
                    msg.Fields[k] = v;
                    continue;
                }

                switch (k)
                {
                    case "type":
                        msg.Type = v;
                        break;
                    case "id":
                        if (long.TryParse(v, out long idVal))
                            msg.Id = idVal;
                        break;
                    case "code":
                        if (int.TryParse(v, out int codeVal))
                            msg.Code = codeVal;
                        break;
                    default:
                        msg.Fields[k] = v;
                        break;
                }
            }

            if (string.IsNullOrEmpty(msg.Type))
                throw new FormatException("awesomeformat: missing 'type' field");

            return msg;
        }

        /// <summary>
        /// Decodes an AwesomeFormat array field value into a string list.
        /// Wire format: [elem1,elem2,elem3,] — bracket-wrapped, comma-separated,
        /// trailing comma before closing bracket. Empty string → empty list.
        /// Mirrors justice-lobby-server marshaller.go array encoding: [a,b,] for presence lists,
        /// [a, b] (joined with ", ") for party lists; elements are trimmed.
        /// </summary>
        public static List<string> DecodeArray(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return new List<string>();
            var inner = raw.TrimStart('[').TrimEnd(']');
            var result = new List<string>();
            foreach (var part in inner.Split(','))
            {
                // The party lists are joined with ", " (justice-lobby-server marshaller), so trim each element.
                var item = part.Trim();
                if (item.Length > 0)
                    result.Add(item);
            }
            return result;
        }

        /// <summary>
        /// Decodes an AwesomeFormat dictionary field. The wire value is JSON text, e.g. <c>{"k":"v"}</c>.
        /// <typeparamref name="TDict"/> is the full dictionary type, as the generator emits it:
        /// <c>DecodeDict&lt;Dictionary&lt;string, object&gt;&gt;(raw)</c>. Returns null for null, empty, whitespace or
        /// unparsable input (including a value that does not fit <typeparamref name="TDict"/>); never throws.
        /// </summary>
        public static TDict? DecodeDict<TDict>(string raw) where TDict : class
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            try
            {
                return JsonConvert.DeserializeObject<TDict>(raw, DictSettings);
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Keep date-looking strings as strings: an object-valued dictionary must return the wire text unchanged.
        private static readonly JsonSerializerSettings DictSettings = new JsonSerializerSettings
        {
            DateParseHandling = DateParseHandling.None,
        };

        /// <summary>
        /// Serialises a message to AwesomeFormat wire format (client → server,
        /// no blank-line separator).
        /// </summary>
        public static string Encode(string msgType, long id, Dictionary<string, string> fields)
        {
            var sb = new StringBuilder();
            sb.Append("type: ").Append(msgType).Append('\n');
            if (id >= 0)
                sb.Append("id: ").Append(id).Append('\n');

            if (fields != null)
                foreach (var kv in fields)
                    sb.Append(kv.Key).Append(": ").Append(kv.Value).Append('\n');

            return sb.ToString();
        }
    }

    /// <summary>Thread-safe auto-incrementing message ID generator.</summary>
    public class AwesomeIdGen
    {
        private long counter;
        public long Next() => Interlocked.Increment(ref counter);
    }
}
