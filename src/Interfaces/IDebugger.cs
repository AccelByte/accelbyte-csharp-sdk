// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    public enum LogLevel
    {
        Trace,
        Debug,
        Info,
        Warn,
        Error,
        Off
    }

    public interface IDebugger
    {
        void Trace(string msg, params LogField[] fields);
        void Debug(string msg, params LogField[] fields);
        void Info(string msg, params LogField[] fields);
        void Warn(string msg, params LogField[] fields);
        void Error(string msg, params LogField[] fields);
        void SetLevel(LogLevel level);
        LogLevel Level();

        /// <summary>
        /// Opt-in to logging HTTP request/response bodies. Off by default.
        /// Only callable in development builds — no-ops in production.
        /// </summary>
        void EnableBodyLogging(bool enable);
        bool IsBodyLoggingEnabled();
    }
}
