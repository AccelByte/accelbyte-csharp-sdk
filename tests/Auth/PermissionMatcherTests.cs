// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;
using AccelByte.SDK.Auth;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode.Auth
{
    public class PermissionMatcherTests
    {
        [Test]
        public void PermissionCases()
        {
            var cases = Fixtures.Section("permissionCases");
            Assert.AreEqual(48, cases.Count);
            var failures = new List<string>();
            foreach (var c in cases)
            {
                var ctxs = new Dictionary<string, NamespaceContext>();
                var nc = c["namespaceContext"];
                if (nc != null && nc.Type != JTokenType.Null) ctxs[(string)c["tokenNamespace"]] = Fixtures.Context(nc);
                var wanted = PermissionMatcher.ReplaceResource((string)c["wantedResource"], Fixtures.Text(c, "namespace"), Fixtures.Text(c, "userId"));
                var got = PermissionMatcher.Matches(
                    new[] { new Permission((string)c["grantedResource"], (long)c["grantedAction"]) },
                    wanted, (long)c["wantedAction"], ctxs);
                if (got != (bool)c["expected"])
                    failures.Add((string)c["name"] + ": " + (string)c["grantedResource"] + " " + (long)c["grantedAction"] + " vs " + wanted + " " + (long)c["wantedAction"]);
            }
            Assert.That(failures, Is.Empty);
        }

        [Test]
        public void ActionRuleNeedsEveryWantedBit()
        {
            Assert.IsFalse(PermissionMatcher.ActionGranted(2, 6));
            Assert.IsTrue(PermissionMatcher.ActionGranted(6, 6));
            Assert.IsTrue(PermissionMatcher.ActionGranted(15, 2));
            Assert.IsFalse(PermissionMatcher.ActionGranted(15, 0));
            var none = new Dictionary<string, NamespaceContext>();
            Assert.IsFalse(PermissionMatcher.Matches(new[] { new Permission("*", 2) }, "A:B", 6, none));
            Assert.IsTrue(PermissionMatcher.Matches(new[] { new Permission("*", 6) }, "A:B", 6, none));
        }
    }
}
