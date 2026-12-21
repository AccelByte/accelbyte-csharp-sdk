// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK.Services.Iam;
using IamModels = AccelByte.SDK.Services.Iam.Models;

namespace AccelByte.SDK.Examples
{
    /// <summary>A throw-away user created through the admin API. Delete it when done.</summary>
    public class TestUser
    {
        public string UserId { get; }
        public string Email { get; }
        public string Password { get; }

        private TestUser(string userId, string email, string password)
        {
            UserId = userId; Email = email; Password = password;
        }

        /// <summary>Creates a user with a unique name. <paramref name="adminSdk"/> must be logged in.</summary>
        public static async Task<TestUser> CreateAsync(AccelByteInstance adminSdk, CancellationToken ct = default)
        {
            var runId    = Guid.NewGuid().ToString("N").Substring(0, 8);
            var email    = $"sdkexample_{runId}@example.com";
            var password = $"Pw!{Guid.NewGuid():N}";

            var created = await adminSdk.IAM().Admin().Users().CreateAsync(
                new AdminUsersCreateRequest(new IamModels.AccountCreateUserRequest
                {
                    AuthType     = IamModels.AccountCreateUserRequestAuthType.EMAILPASSWD,
                    EmailAddress = email,
                    Password     = password,
                    Username     = $"sdkexample{runId}",
                    Country      = "US",
                    DateOfBirth  = "2000-01-01",
                }), ct);
            return new TestUser(created.UserId, email, password);
        }

        /// <summary>Deletes the user. Never throws: a failed cleanup is reported on the console.</summary>
        public async Task DeleteAsync(AccelByteInstance adminSdk)
        {
            try
            {
                await adminSdk.IAM().Admin().Users().DeleteAsync(new AdminUsersDeleteRequest(UserId));
                Console.WriteLine($"deleted user {UserId}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"could not delete user {UserId}: {ex.Message}");
            }
        }
    }
}
