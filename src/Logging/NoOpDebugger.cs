// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    public class NoOpDebugger : IDebugger
    {
        private LogLevel level = LogLevel.Off;
        public void Trace(string msg, params LogField[] fields) { }
        public void Debug(string msg, params LogField[] fields) { }
        public void Info(string msg, params LogField[] fields) { }
        public void Warn(string msg, params LogField[] fields) { }
        public void Error(string msg, params LogField[] fields) { }
        public void SetLevel(LogLevel level) { this.level = level; }
        public LogLevel Level() => level;
        public void EnableBodyLogging(bool enable) { }
        public bool IsBodyLoggingEnabled() => false;
    }
}
