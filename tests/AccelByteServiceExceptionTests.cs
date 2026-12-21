// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Text;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class AccelByteServiceExceptionTests
    {
        [Test]
        public void ParsesAgsErrorCodeAndMessageFromBody()
        {
            var body = Encoding.UTF8.GetBytes("{\"errorCode\":18003,\"errorMessage\":\"Record not found\"}");
            var resp = new HttpResponse { StatusCode = 404, Body = body };

            var ex = new AccelByteServiceException(resp);

            Assert.AreEqual(18003, ex.ErrorCode);
            Assert.AreEqual("Record not found", ex.ErrorMessage);
        }

        [Test]
        public void FallsBackToZeroAndEmptyWhenBodyIsNotAgsFormat()
        {
            var body = Encoding.UTF8.GetBytes("internal server error");
            var resp = new HttpResponse { StatusCode = 500, Body = body };

            var ex = new AccelByteServiceException(resp);

            Assert.AreEqual(0, ex.ErrorCode);
            Assert.AreEqual("", ex.ErrorMessage);
        }

        [Test]
        public void FallsBackToZeroAndEmptyWhenBodyIsEmpty()
        {
            var resp = new HttpResponse { StatusCode = 503, Body = new byte[0] };

            var ex = new AccelByteServiceException(resp);

            Assert.AreEqual(0, ex.ErrorCode);
            Assert.AreEqual("", ex.ErrorMessage);
        }

        [Test]
        public void RawBodyStillAvailable()
        {
            var body = Encoding.UTF8.GetBytes("{\"errorCode\":10133,\"errorMessage\":\"Email Already Used\"}");
            var resp = new HttpResponse { StatusCode = 400, Body = body };

            var ex = new AccelByteServiceException(resp);

            Assert.AreEqual(body, ex.Body);
        }

        [Test]
        public void StatusCodePreserved()
        {
            var body = Encoding.UTF8.GetBytes("{\"errorCode\":10133,\"errorMessage\":\"Email Already Used\"}");
            var resp = new HttpResponse { StatusCode = 400, Body = body };

            var ex = new AccelByteServiceException(resp);

            Assert.AreEqual(400, ex.StatusCode);
        }
    }
}
