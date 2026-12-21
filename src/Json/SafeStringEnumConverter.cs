// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Handwritten — do not overwrite.
// Tolerant string enum converter: unknown values deserialize to default(T) instead of throwing.
// Fixes spec-drift where server returns new enum values not yet in the generated model.
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;

namespace AccelByte.SDK.Json
{
    public class SafeStringEnumConverter : StringEnumConverter
    {
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            try
            {
                return base.ReadJson(reader, objectType, existingValue, serializer);
            }
            catch (JsonSerializationException)
            {
                var underlying = Nullable.GetUnderlyingType(objectType) ?? objectType;
                return Enum.GetValues(underlying).GetValue(0); // returns default (first declared value)
            }
        }
    }
}
