#!/usr/bin/env python3
"""Emit src-wrappers/WebSocket/Managed<Svc>Service.cs (IWsXxxService + ManagedXxxService + GetXxx()).

Porting guide section 6a: IWsXxxService / ManagedXxxService / GetXxx() are handwritten wrapper-layer
code, pure pass-through to the generated XxxWsService. This script reads the generated service
source and writes the pass-through boilerplate, so a regeneration of services/ is followed by:

    python tools/gen_managed_ws.py

Run from the repo root. Output is committed (src-wrappers/ is handwritten territory).
"""
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent

# name, generated file, class, namespace, policy factory, public ctor?
SERVICES = [
    ("Lobby",    "services/Lobby/LobbyWsService.cs",       "LobbyWsService",    "Lobby",    "ClientDefault", False),
    ("Chat",     "services/Chat/ChatWsService.cs",         "ChatWsService",     "Chat",     "ClientDefault", True),
    ("Dshub",    "services/Dshub/DshubWsService.cs",       "DshubWsService",    "Dshub",    "ServerDefault", True),
    ("Watchdog", "services/Watchdog/WatchdogWsService.cs", "WatchdogWsService", "Watchdog", "ServerDefault", True),
]

# Services whose managed wrapper carries handwritten behaviour (not pure pass-through): never regenerated.
#   Watchdog: ready-gated heartbeat ticker, default URL / DS_ID resolution, unauthenticated reconnect
#   (src-wrappers/WebSocket/ManagedWatchdogService.cs).
HANDWRITTEN = {"Watchdog"}

HEADER = """// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Pass-through managed wrapper for {cls} (Porting Guide 6a). Handwritten layer.
// Boilerplate produced by tools/gen_managed_ws.py from {src}; re-run after regenerating services/.
"""


def split_params(s):
    out, depth, cur = [], 0, ""
    for ch in s:
        if ch in "<(":
            depth += 1
        elif ch in ">)":
            depth -= 1
        if ch == "," and depth == 0:
            out.append(cur.strip())
            cur = ""
        else:
            cur += ch
    if cur.strip():
        out.append(cur.strip())
    return out


def arg_name(p):
    p = p.split("=")[0].strip()
    return p.split()[-1]


def main():
    for name, src, cls, ns, policy, public_ctor in SERVICES:
        if name in HANDWRITTEN:
            print("skipped", name, "(handwritten)")
            continue
        text = (ROOT / src).read_text(encoding="utf-8")
        # Only the service class body: up to the first model class after it.
        body = text.split("\n    public class ", 2)
        service_body = text[: text.index("\n    public class ", text.index("class " + cls) + 10)] if "\n    public class " in text[text.index("class " + cls) + 10:] else text

        buses = re.findall(r"^\s+public (EventBus<[^\n]+?>)\s+(On\w+) \{ get; \}", service_body, re.M)
        methods = []
        for m in re.finditer(r"^        public (?:async )?(Task(?:<[\w<>?]+>)?|" + cls + r") (\w+)\((.*)\)\s*$", service_body, re.M):
            ret, mname, params = m.group(1), m.group(2), m.group(3)
            if mname in ("ConnectAsync", "DisconnectAsync"):
                continue
            methods.append((ret, mname, params))
        has_session = "public string SessionId" in service_body

        iface = f"IWs{name}Service"
        mgd = f"Managed{name}Service"
        o = [HEADER.format(cls=cls, src=src)]
        o.append("using System;\nusing System.Collections.Generic;\nusing System.Threading;\nusing System.Threading.Tasks;\n"
                 "using AccelByte.SDK.WsUtil;\n\n")
        o.append(f"namespace AccelByte.SDK.Services.{ns}\n{{\n")
        # interface
        o.append(f"    /// <summary>Caller-facing contract for the managed {name} WebSocket service. "
                 f"Obtain via <c>sdk.Get{name}()</c>.</summary>\n")
        o.append(f"    public interface {iface} : IAccelByteManagedService, IWsReconnectEvents\n    {{\n")
        o.append("        bool IsConnected { get; }\n")
        if has_session:
            o.append("        string SessionId { get; }\n")
        for t, n in buses:
            o.append(f"        {t} {n} {{ get; }}\n")
        for ret, mname, params in methods:
            r = iface if ret == cls else ret
            o.append(f"        {r} {mname}({params});\n")
        o.append("    }\n\n")
        # class
        o.append(f"    /// <summary>Pass-through to <see cref=\"{cls}\"/> over a reconnecting connection.</summary>\n")
        o.append(f"    public sealed class {mgd} : {iface}\n    {{\n")
        o.append(f"        private readonly {cls} inner;\n        private readonly WsResilientConnection conn;\n\n")
        o.append(f"        /// <param name=\"sdk\">Owning instance (credentials, scheduler, debugger).</param>\n"
                 f"        /// <param name=\"socket\">Optional custom transport for this service; defaults to a new <see cref=\"DefaultWebSocketConnection\"/>.</param>\n"
                 f"        /// <param name=\"policy\">Reconnect policy; defaults to <see cref=\"WsReconnectPolicies.{policy}\"/>.</param>\n")
        o.append(f"        public {mgd}(AccelByteInstance sdk, IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)\n        {{\n")
        o.append(f"            conn = ManagedWsSupport.CreateConnection(sdk, socket, policy ?? WsReconnectPolicies.{policy}(sdk.Settings));\n")
        if public_ctor:
            o.append(f"            inner = new {cls}(sdk, conn);\n")
        else:
            o.append(f"            // {cls} ctor is internal in the generated/handpatched service: reflection until the template makes it public.\n")
            o.append(f"            inner = ManagedWsSupport.CreateInternal<{cls}>(sdk, conn);\n")
        o.append("        }\n\n")
        o.append("        public bool IsConnected => conn.State == WSState.Connected;\n")
        if has_session:
            o.append("        public string SessionId => inner.SessionId;\n")
        o.append("        public EventBus<WsReconnectAttempt> OnReconnectAttempt => conn.OnReconnectAttempt;\n"
                 "        public EventBus<WsMassiveOutage> OnMassiveOutage => conn.OnMassiveOutage;\n")
        o.append("\n        public Task ConnectAsync(CancellationToken ct = default, Dictionary<string, string>? extraHeaders = null)\n"
                 "            => inner.ConnectAsync(ct, extraHeaders);\n")
        o.append("        public Task DisconnectAsync() => inner.DisconnectAsync();\n\n")
        for t, n in buses:
            o.append(f"        public {t} {n} => inner.{n};\n")
        o.append("\n")
        for ret, mname, params in methods:
            args = ", ".join(arg_name(p) for p in split_params(params))
            if ret == cls:
                o.append(f"        public {iface} {mname}({params})\n        {{ inner.{mname}({args}); return this; }}\n")
            else:
                o.append(f"        public {ret} {mname}({params})\n            => inner.{mname}({args});\n")
        o.append("    }\n}\n\n")
        # extension
        o.append(f"namespace AccelByte.SDK\n{{\n    public static class {name}Extensions\n    {{\n")
        o.append(f"        /// <summary>\n        /// Managed {name} WebSocket service, created and cached on the first call (idempotent).\n"
                 f"        /// <paramref name=\"socket\"/> and <paramref name=\"policy\"/> are honoured on the first call only.\n"
                 f"        /// The SDK never connects automatically: call <c>ConnectAsync()</c>.\n        /// </summary>\n")
        o.append(f"        public static AccelByte.SDK.Services.{ns}.{iface} Get{name}(this AccelByteInstance sdk, "
                 f"IWebSocketConnection? socket = null, WsReconnectPolicy? policy = null)\n        {{\n")
        o.append(f"            sdk.RegisterService<AccelByte.SDK.Services.{ns}.{iface}>(\n"
                 f"                s => new AccelByte.SDK.Services.{ns}.{mgd}(sdk, socket, policy));\n")
        o.append(f"            return sdk.Get<AccelByte.SDK.Services.{ns}.{iface}>();\n        }}\n    }}\n}}\n")
        out = ROOT / "src-wrappers" / "WebSocket" / f"{mgd}.cs"
        out.parent.mkdir(parents=True, exist_ok=True)
        out.write_text("".join(o), encoding="utf-8", newline="\n")
        print("wrote", out.relative_to(ROOT), len(buses), "buses", len(methods), "ops")


if __name__ == "__main__":
    sys.exit(main())
