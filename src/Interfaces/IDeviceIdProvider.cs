// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

namespace AccelByte.SDK
{
    public interface IDeviceIdProvider
    {
        /// <summary>
        /// Returns a stable identifier for this device/installation.
        /// Used as the XOR obfuscation key for refresh tokens (not encryption).
        /// Must return the same value across app launches on the same device.
        /// May differ after OS reinstall or hardware change — that is acceptable.
        /// </summary>
        string GetDeviceId();
    }
}
