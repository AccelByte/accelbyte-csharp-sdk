// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;

namespace AccelByte.SDK.Auth
{
    /// <summary>A resource pattern with an action bitmask (CREATE=1, READ=2, UPDATE=4, DELETE=8).</summary>
    public sealed class Permission : IEquatable<Permission>
    {
        public const int ActionCreate = 1;
        public const int ActionRead = 2;
        public const int ActionUpdate = 4;
        public const int ActionDelete = 8;

        /// <summary>Resource pattern, for example <c>ADMIN:NAMESPACE:{namespace}:USER:*</c>.</summary>
        public string Resource { get; }
        /// <summary>Action bitmask.</summary>
        public long Action { get; }

        public Permission(string resource, long action)
        {
            Resource = resource ?? "";
            Action = action;
        }

        public bool Equals(Permission other) => other != null && Resource == other.Resource && Action == other.Action;
        public override bool Equals(object obj) => Equals(obj as Permission);
        public override int GetHashCode() => unchecked(Resource.GetHashCode() * 31 + Action.GetHashCode());
        public override string ToString() => Resource + " (" + Action + ")";
    }

    /// <summary>A role granted in a namespace ("*" = all namespaces).</summary>
    public sealed class NamespaceRole : IEquatable<NamespaceRole>
    {
        public string RoleId { get; }
        public string Namespace { get; }

        public NamespaceRole(string roleId, string ns)
        {
            RoleId = roleId ?? "";
            Namespace = ns ?? "";
        }

        public bool Equals(NamespaceRole other) => other != null && RoleId == other.RoleId && Namespace == other.Namespace;
        public override bool Equals(object obj) => Equals(obj as NamespaceRole);
        public override int GetHashCode() => unchecked(RoleId.GetHashCode() * 31 + Namespace.GetHashCode());
    }

    /// <summary>
    /// Where a namespace sits in the publisher/studio/game tree. The backend sends Type capitalised
    /// (Publisher, Studio, Game); the matcher compares it case-insensitively.
    /// </summary>
    public sealed class NamespaceContext
    {
        public string Namespace { get; }
        public string Type { get; }
        public string PublisherNamespace { get; }
        public string StudioNamespace { get; }

        public NamespaceContext(string ns, string type, string publisherNamespace, string studioNamespace)
        {
            Namespace = ns ?? "";
            Type = type ?? "";
            PublisherNamespace = publisherNamespace ?? "";
            StudioNamespace = studioNamespace ?? "";
        }
    }
}
