// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Threading.Tasks;

namespace AccelByte.SDK
{
    /// <summary>
    /// Access to the <see cref="IErrorContext"/> of any exception raised by the SDK.
    /// Exceptions stay the primary error surface (C# idiom, source compatible); this is how callers
    /// get the structured view: <c>catch (Exception ex) { var ctx = ErrorContext.Of(ex); ... }</c>.
    /// </summary>
    public static class ErrorContext
    {
        private const string DataKey = "AccelByte.ErrorContext";

        /// <summary>
        /// Context for <paramref name="ex"/>: the exception itself when it is an <see cref="IErrorContext"/>
        /// (every <see cref="AccelByteServiceException"/>), the context the SDK attached to a transport,
        /// token-fetch or serialization failure, or one classified from the exception type.
        /// </summary>
        public static IErrorContext Of(Exception ex)
        {
            if (ex == null) throw new ArgumentNullException(nameof(ex));
            if (ex is AggregateException agg && agg.InnerExceptions.Count == 1)
                return Of(agg.InnerExceptions[0]);
            if (ex is IErrorContext self) return self;
            if (TryGet(ex, out var attached)) return attached;
            return ErrorResponse.FromException(null, ex, null);
        }

        /// <summary>The context the SDK attached to <paramref name="ex"/>, if any.</summary>
        public static bool TryGet(Exception ex, out IErrorContext ctx)
        {
            ctx = null;
            try { ctx = ex?.Data[DataKey] as IErrorContext; }
            catch (Exception) { /* hostile Data implementation */ }
            return ctx != null;
        }

        /// <summary>Attach a context to an exception that is rethrown unchanged (best effort; never throws).</summary>
        internal static void Attach(Exception ex, IErrorContext ctx)
        {
            if (ex == null || ctx == null || ex is IErrorContext) return;
            try { if (ex.Data[DataKey] == null) ex.Data[DataKey] = ctx; }
            catch (Exception) { /* read-only Data or non-serializable value */ }
        }
    }

    public static class ErrorContextExtensions
    {
        /// <summary>
        /// Value-style guard for raw <see cref="HttpRequestBuilder"/> use: returns the response when the status is
        /// below 400, otherwise throws the <see cref="AccelByteServiceException"/> a generated service would throw.
        /// </summary>
        public static HttpResponse EnsureSuccess(this HttpResponse resp)
        {
            if (resp == null) throw new ArgumentNullException(nameof(resp));
            if (resp.StatusCode >= 400) throw new AccelByteServiceException(resp);
            return resp;
        }
    }

    /// <summary>
    /// Errors-as-values view of a call (Core Requirements 6) for callers who prefer not to catch:
    /// <c>var r = await Result.CaptureAsync(() =&gt; api.GetFooAsync(...)); if (!r.IsOk) Log(r.Error.AgsCode);</c>.
    /// Cancellation is not captured: an <see cref="OperationCanceledException"/> from the caller's token propagates.
    /// </summary>
    public readonly struct Result<T>
    {
        private readonly T value;
        private readonly Exception exception;

        public bool IsOk => exception == null;
        /// <summary>The failure context; null when <see cref="IsOk"/>.</summary>
        public IErrorContext Error { get; }

        /// <summary>The value; throws the original exception when the call failed.</summary>
        public T Value
        {
            get
            {
                ThrowIfError();
                return value;
            }
        }

        internal Result(T value, Exception exception, IErrorContext error)
        {
            this.value = value;
            this.exception = exception;
            Error = error;
        }

        public static Result<T> Ok(T value) => new Result<T>(value, null, null);

        public static Result<T> Fail(Exception ex)
        {
            if (ex == null) throw new ArgumentNullException(nameof(ex));
            return new Result<T>(default, ex, ErrorContext.Of(ex));
        }

        /// <summary>Rethrows the captured exception (original type and context) when this is a failure.</summary>
        public void ThrowIfError()
        {
            if (exception != null)
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception).Throw();
        }

        public bool TryGetValue(out T v)
        {
            v = value;
            return IsOk;
        }
    }

    public static class Result
    {
        /// <summary>Runs <paramref name="call"/>, turning an SDK/transport exception into a failed <see cref="Result{T}"/>.</summary>
        public static async Task<Result<T>> CaptureAsync<T>(Func<Task<T>> call)
        {
            if (call == null) throw new ArgumentNullException(nameof(call));
            try
            {
                return Result<T>.Ok(await call().ConfigureAwait(false));
            }
            catch (Exception ex) when (ErrorContext.Of(ex).Kind != ErrorKind.Cancelled)
            {
                return Result<T>.Fail(ex);
            }
        }
    }
}
