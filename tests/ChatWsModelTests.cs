// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using Newtonsoft.Json;
using NUnit.Framework;
using AccelByte.SDK.Services.Chat;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class ChatWsModelTests
    {
        // The live backend returns actionQueryTopicById "data" as one topic object, not an array.
        [Test]
        public void QueryTopicByIdResponse_DataIsSingleObject()
        {
            var json = "{\"processed\":1,\"data\":{\"topicId\":\"t1\",\"name\":\"n\",\"type\":\"GROUP\",\"members\":[\"u1\"]}}";

            var r = JsonConvert.DeserializeObject<QueryTopicByIdResponse>(json)!;

            Assert.AreEqual(1L, r.Processed);
            Assert.IsNotNull(r.Data);
            Assert.AreEqual("t1", r.Data!["topicId"]);
        }
    }
}
