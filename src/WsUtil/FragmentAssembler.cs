// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
// Reassembles Chat v2 multi-frame messages delimited by CaSr / CaEd envelope
// markers. Ported 1-for-1 from the Go SDK wsutil.FragmentAssembler.

namespace AccelByte.SDK.WsUtil
{
    /// <summary>
    /// Reassembles Chat v2 multi-frame messages delimited by start/end envelope
    /// markers (default: "CaSr" / "CaEd").
    ///
    /// Feed one raw WS text frame per call to <see cref="Process"/>.
    /// Returns (payload, true) when a complete logical message has been assembled,
    /// or (null, false) when more frames are still needed.
    /// </summary>
    public class FragmentAssembler
    {
        public string Start { get; }
        public string End   { get; }

        private string cache = "";

        public FragmentAssembler(string start = "CaSr", string end = "CaEd")
        {
            Start = start;
            End   = end;
        }

        /// <summary>
        /// Feeds one raw WS text frame.
        /// Returns the assembled payload (without markers) and <c>true</c> when
        /// the message is complete; returns <c>(null, false)</c> when more frames
        /// are needed.
        /// </summary>
        public (string payload, bool complete) Process(string frame)
        {
            // No envelope markers — treat each frame as complete.
            if (string.IsNullOrEmpty(Start) || string.IsNullOrEmpty(End))
            {
                string msg = frame;
                if (!string.IsNullOrEmpty(Start) && msg.StartsWith(Start))
                    msg = msg.Substring(Start.Length);
                if (!string.IsNullOrEmpty(End) && msg.EndsWith(End))
                    msg = msg.Substring(0, msg.Length - End.Length);
                cache = "";
                return (msg, true);
            }

            bool hasStart = frame.StartsWith(Start);
            bool hasEnd   = frame.EndsWith(End);

            // Complete single-frame message (CaSr...CaEd).
            if (hasStart && hasEnd)
            {
                string inner = frame.Substring(Start.Length, frame.Length - Start.Length - End.Length);
                cache = "";
                return (inner, true);
            }

            // Unframed message — server may send responses without envelope markers.
            // Treat as complete immediately (only when no partial assembly is in progress).
            if (!hasStart && !hasEnd && string.IsNullOrEmpty(cache))
            {
                return (frame, true);
            }

            // Fragment without the end marker — accumulate.
            if (!hasEnd)
            {
                cache = hasStart ? frame.Substring(Start.Length) : cache + frame;
                return (null, false);
            }

            // Fragment with end marker — message is now complete.
            string complete = cache + frame.Substring(0, frame.Length - End.Length);
            cache = "";
            return (complete, true);
        }
    }
}
