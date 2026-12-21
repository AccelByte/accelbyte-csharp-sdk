// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;

namespace AccelByte.SDK
{
    /// <summary>Inputs for <see cref="SettingsLoader"/>. Every member is optional; defaults follow Settings-Spec.</summary>
    public sealed class SettingsLoadOptions
    {
        /// <summary>Directories searched in order for the JSON files. Default: working directory, then ~/.accelbyte.</summary>
        public IList<string> SearchDirs { get; set; }

        /// <summary>Per-platform OAuth file: <c>accelbyte_sdk_oauth_&lt;platform&gt;.json</c> is tried before the plain file.</summary>
        public string Platform { get; set; }

        /// <summary>CLI args (<c>-AB&lt;camelCase&gt;</c>). Default: <see cref="Environment.GetCommandLineArgs"/>.</summary>
        public string[] Args { get; set; }

        /// <summary>Env var reader. Default: <see cref="Environment.GetEnvironmentVariable(string)"/>.</summary>
        public Func<string, string> GetEnv { get; set; }

        /// <summary>File reader returning the content or null when absent. Default: the file system.</summary>
        public Func<string, string> ReadFile { get; set; }

        /// <summary>Code-level environment slot (what <c>SetEnvironment</c> sets); wins over env var and CLI.</summary>
        public SdkEnvironment? Environment { get; set; }

        /// <summary>Run the Validation Rules table after resolving. Default true.</summary>
        public bool Validate { get; set; } = true;
    }

    /// <summary>
    /// The raw layers (JSON files, env vars, CLI) from which <see cref="SdkSettings"/> are resolved
    /// for a given environment slot. Re-resolve to switch slot.
    /// </summary>
    public sealed class SdkSettingsSource
    {
        private readonly JObject configRoot;
        private readonly JObject oauthRoot;
        private readonly Func<string, string> env;
        private readonly Dictionary<string, string> cli;
        private readonly SdkEnvironment? optionEnvironment;

        internal SdkSettingsSource(JObject configRoot, JObject oauthRoot, Func<string, string> env,
            Dictionary<string, string> cli, SdkEnvironment? optionEnvironment)
        {
            this.configRoot = configRoot;
            this.oauthRoot = oauthRoot;
            this.env = env;
            this.cli = cli;
            this.optionEnvironment = optionEnvironment;
        }

        /// <summary>Active slot: code override, then CLI, then <c>AB_ENVIRONMENT</c>, then default.</summary>
        public SdkEnvironment ResolveEnvironment(SdkEnvironment? codeOverride = null)
        {
            if (codeOverride.HasValue) return codeOverride.Value;
            if (optionEnvironment.HasValue) return optionEnvironment.Value;
            if (cli.TryGetValue("environment", out var c) && !string.IsNullOrWhiteSpace(c))
                return ParseSlot(c, "-ABenvironment");
            var e = env("AB_ENVIRONMENT");
            if (!string.IsNullOrWhiteSpace(e)) return ParseSlot(e, "AB_ENVIRONMENT");
            return SdkEnvironment.Default;
        }

        private static SdkEnvironment ParseSlot(string s, string origin)
        {
            if (SettingsSchema.TryParseSlot(s, out var slot)) return slot;
            throw ConfigException.For("environment",
                "environment must be one of: " + string.Join(", ", SettingsSchema.EnvironmentSlots) + " (got '" + s + "' from " + origin + ")");
        }

        /// <summary>Merge defaults, file(s), env vars and CLI for the active slot.</summary>
        public SdkSettings Resolve(SdkEnvironment? codeOverride = null, bool validate = true)
        {
            var environment = ResolveEnvironment(codeOverride);
            var slot = SettingsSchema.SlotName(environment);

            var strings = new Dictionary<string, string>(StringComparer.Ordinal);   // key -> raw string (last layer wins)
            var urls = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var flags = new Dictionary<string, bool>(SettingsSchema.ReservedFlags);
            var explicitKeys = new HashSet<string>();

            // layer 2: config file (slot merged onto default). Credentials are not read from this file.
            ApplyFile(configRoot, slot, strings, urls, flags, explicitKeys, skipCredentials: true);
            // layer 2b: oauth file (client_id / client_secret only)
            ApplyOAuthFile(oauthRoot, slot, strings, explicitKeys);
            // layer 3: env vars AB_<UPPER_SNAKE>
            foreach (var def in SettingsSchema.All)
            {
                var v = env("AB_" + def.Name.ToUpperInvariant());
                if (v != null) { strings[def.Name] = v; explicitKeys.Add(def.Name); }
            }
            // layer 4: CLI -AB<camelCase>
            foreach (var def in SettingsSchema.All)
            {
                if (cli.TryGetValue(def.Name.Replace("_", ""), out var v))
                { strings[def.Name] = v; explicitKeys.Add(def.Name); }
            }

            var values = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (var def in SettingsSchema.All)
            {
                var raw = strings.TryGetValue(def.Name, out var s) ? s : def.Default;
                values[def.Name] = SettingsParser.Parse(def, raw);
            }
            if (string.IsNullOrEmpty((string)values["flight_id"]))
                values["flight_id"] = Guid.NewGuid().ToString();
            // canonical log_level spelling (case-insensitive input)
            var ll = (string)values["log_level"];
            foreach (var name in SettingsSchema.LogLevels)
                if (string.Equals(name, ll, StringComparison.OrdinalIgnoreCase)) { values["log_level"] = name; break; }

            var settings = new SdkSettings(values, explicitKeys, urls, flags, environment);
            if (validate) settings.Validate();
            return settings;
        }

        // -- file helpers -----------------------------------------------------------------

        private static bool IsSlotKey(string name)
        {
            foreach (var s in SettingsSchema.EnvironmentSlots)
                if (string.Equals(s, name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static JObject FindSlot(JObject root, string slot)
        {
            foreach (var p in root.Properties())
                if (string.Equals(p.Name, slot, StringComparison.OrdinalIgnoreCase) && p.Value is JObject o) return o;
            return null;
        }

        /// <summary>The objects to apply, lowest precedence first: default, then the active slot.</summary>
        private static IEnumerable<JObject> Layers(JObject root, string slot)
        {
            if (root == null) yield break;
            bool slotted = false;
            foreach (var p in root.Properties())
                if (IsSlotKey(p.Name)) { slotted = true; break; }
            if (!slotted) { yield return root; yield break; }     // no slot keys: whole file is default
            var def = FindSlot(root, "default");
            if (def != null) yield return def;
            if (slot != "default")
            {
                var act = FindSlot(root, slot);
                if (act != null) yield return act;
            }
        }

        private static string JoinList(JArray arr)
        {
            var parts = new List<string>();
            foreach (var item in arr)
            {
                var s = Scalar(item);
                if (!string.IsNullOrWhiteSpace(s)) parts.Add(s.Trim());
            }
            return string.Join(",", parts);
        }

        private static string Scalar(JToken t)
        {
            if (t == null || t.Type == JTokenType.Null || t.Type == JTokenType.Object || t.Type == JTokenType.Array) return null;
            if (t is JValue jv)
            {
                if (jv.Value is bool b) return b ? "true" : "false";
                return Convert.ToString(jv.Value, CultureInfo.InvariantCulture);
            }
            return t.ToString();
        }

        private static void ApplyFile(JObject root, string slot, Dictionary<string, string> strings,
            Dictionary<string, string> urls, Dictionary<string, bool> flags, HashSet<string> explicitKeys, bool skipCredentials)
        {
            foreach (var layer in Layers(root, slot))
            {
                foreach (var p in layer.Properties())
                {
                    var key = p.Name.ToLowerInvariant();
                    if (key == "service_urls" && p.Value is JObject su)
                    {
                        foreach (var kv in su.Properties())
                        {
                            var u = Scalar(kv.Value);
                            if (u != null) urls[kv.Name.ToLowerInvariant()] = u;
                        }
                        continue;
                    }
                    if (key == "flags" && p.Value is JObject fl)
                    {
                        foreach (var kv in fl.Properties())
                            if (kv.Value.Type == JTokenType.Boolean) flags[kv.Name] = kv.Value.Value<bool>();
                        continue;
                    }
                    if (!SettingsSchema.ByName.ContainsKey(key)) continue;            // unknown keys ignored
                    if (skipCredentials && (key == "client_id" || key == "client_secret")) continue;
                    // list-typed keys (log_redact_keys) take a JSON array; stored as the comma-separated form
                    var s = p.Value is JArray arr && SettingsSchema.ByName[key].Type == SettingType.StringList
                        ? JoinList(arr)
                        : Scalar(p.Value);
                    if (s == null) continue;
                    strings[key] = s;
                    explicitKeys.Add(key);
                }
            }
        }

        private static void ApplyOAuthFile(JObject root, string slot, Dictionary<string, string> strings, HashSet<string> explicitKeys)
        {
            foreach (var layer in Layers(root, slot))
            {
                foreach (var p in layer.Properties())
                {
                    var key = p.Name.ToLowerInvariant();
                    if (key != "client_id" && key != "client_secret") continue;
                    var s = Scalar(p.Value);
                    if (s == null) continue;
                    strings[key] = s;
                    explicitKeys.Add(key);
                }
            }
        }
    }

    /// <summary>
    /// Settings-Spec loader: <c>accelbyte_sdk_config.json</c> + <c>accelbyte_sdk_oauth.json</c>
    /// (working directory, then <c>~/.accelbyte</c>), env vars <c>AB_&lt;UPPER_SNAKE&gt;</c>, CLI <c>-AB&lt;camelCase&gt;</c>.
    /// Override order: defaults &lt; JSON &lt; env &lt; CLI. Unknown keys are ignored.
    /// </summary>
    public static class SettingsLoader
    {
        public static SdkSettingsSource CreateSource(SettingsLoadOptions options = null)
        {
            options = options ?? new SettingsLoadOptions();
            var readFile = options.ReadFile ?? DefaultReadFile;
            var dirs = options.SearchDirs ?? DefaultSearchDirs();
            var getEnv = options.GetEnv ?? (n => System.Environment.GetEnvironmentVariable(n));
            var args = options.Args ?? System.Environment.GetCommandLineArgs();

            var configRoot = FindJson(dirs, readFile, SettingsSchema.ConfigFileName);
            JObject oauthRoot = null;
            if (!string.IsNullOrEmpty(options.Platform))
            {
                var plat = options.Platform.ToLowerInvariant();
                if (Array.IndexOf(SettingsSchema.OAuthPlatforms, plat) < 0)
                    throw ConfigException.For("platform", "platform must be one of: " + string.Join(", ", SettingsSchema.OAuthPlatforms));
                oauthRoot = FindJson(dirs, readFile, "accelbyte_sdk_oauth_" + plat + ".json");
            }
            if (oauthRoot == null)
                oauthRoot = FindJson(dirs, readFile, SettingsSchema.OAuthFileName);

            return new SdkSettingsSource(configRoot, oauthRoot, n => getEnv(n), CommandLineConfigProvider.ParseArgsForSettings(args),
                options.Environment);
        }

        /// <summary>Load, merge and (by default) validate. Throws <see cref="ConfigException"/>.</summary>
        public static SdkSettings Load(SettingsLoadOptions options = null)
        {
            options = options ?? new SettingsLoadOptions();
            return CreateSource(options).Resolve(options.Environment, options.Validate);
        }

        /// <summary>
        /// Config provider backed by the loaded settings; <c>SetEnvironment</c> re-resolves the slot
        /// from the files and notifies listeners.
        /// </summary>
        public static SettingsConfigProvider CreateProvider(SettingsLoadOptions options = null)
        {
            options = options ?? new SettingsLoadOptions();
            var source = CreateSource(options);
            return new SettingsConfigProvider(source, options.Environment, options.Validate);
        }

        internal static IList<string> DefaultSearchDirs()
        {
            var dirs = new List<string> { Directory.GetCurrentDirectory() };
            var home = System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile);
            if (!string.IsNullOrEmpty(home)) dirs.Add(Path.Combine(home, ".accelbyte"));
            return dirs;
        }

        private static string DefaultReadFile(string path)
        {
            try { return File.Exists(path) ? File.ReadAllText(path) : null; }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

        private static JObject FindJson(IList<string> dirs, Func<string, string> readFile, string fileName)
        {
            foreach (var dir in dirs)
            {
                var path = Path.Combine(dir, fileName);
                var text = readFile(path);
                if (text == null) continue;
                try
                {
                    var tok = JToken.Parse(text);
                    if (tok is JObject o) return o;
                    throw ConfigException.For(null, fileName + " must contain a JSON object");
                }
                catch (Newtonsoft.Json.JsonException ex)
                {
                    throw new ConfigException("ConfigError: " + fileName + " is not valid JSON", null, ex);
                }
            }
            return null;
        }
    }
}
