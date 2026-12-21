// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    public enum SdkEnvironment
    {
        Development,
        Certification,
        Production,
        Sandbox,
        QA,
        Default,
        // Appended (not inserted) so the existing members keep their numeric values.
        Integration
    }
}
