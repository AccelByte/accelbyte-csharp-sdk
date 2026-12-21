// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Text;

namespace AccelByte.SDK
{
    public class ConsoleDebugger : IDebugger
    {
        private LogLevel level;
        private bool bodyLogging;

        public ConsoleDebugger(LogLevel level = LogLevel.Warn) { this.level = level; }

        public void Trace(string msg, params LogField[] fields) => Log(LogLevel.Trace, msg, fields);
        public void Debug(string msg, params LogField[] fields) => Log(LogLevel.Debug, msg, fields);
        public void Info(string msg, params LogField[] fields)  => Log(LogLevel.Info, msg, fields);
        public void Warn(string msg, params LogField[] fields)  => Log(LogLevel.Warn, msg, fields);
        public void Error(string msg, params LogField[] fields) => Log(LogLevel.Error, msg, fields);
        public void SetLevel(LogLevel level) { this.level = level; }
        public LogLevel Level() => level;

        public void EnableBodyLogging(bool enable)
        {
#if DEBUG || UNITY_EDITOR
            bodyLogging = enable;
#endif
        }

        public bool IsBodyLoggingEnabled()
        {
#if DEBUG || UNITY_EDITOR
            return bodyLogging;
#else
            return false;
#endif
        }

        private void Log(LogLevel logLevel, string msg, LogField[] fields)
        {
            if (logLevel < level) return;
            var sb = new StringBuilder();
            sb.Append($"[{DateTime.UtcNow:HH:mm:ss.fff}] [{logLevel.ToString().ToUpper()}] {msg}");
            foreach (var f in fields)
                sb.Append($" {f.Key}={f.Value}");
            Console.WriteLine(sb.ToString());
        }
    }
}
