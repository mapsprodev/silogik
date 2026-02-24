using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Silogik.MAPS.Application.Common.Entities
{

    public readonly struct Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error? Error { get; }

        private Result(bool isSuccess, Error? error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Ok() => new Result(true, null);

        public static Result Fail(Error error)
            => new Result(false, error ?? throw new ArgumentNullException(nameof(error)));

        public TResult Match<TResult>(Func<TResult> onSuccess, Func<Error, TResult> onFailure)
            => IsSuccess ? onSuccess() : onFailure(Error!);

        public Result Ensure(Func<bool> predicate, Error error)
            => IsFailure ? this : (predicate() ? this : Fail(error));

        public static Result FromTry(Action action, Func<Exception, Error> mapError)
        {
            try
            {
                action();
                return Ok();
            }
            catch (Exception ex)
            {
                return Fail(mapError(ex));
            }
        }

        public static Result Combine(params Result[] results)
        {
            foreach (var r in results)
                if (r.IsFailure) return r;
            return Ok();
        }
    }

    /// <summary>
    /// Resultado con valor.
    /// </summary>
    public readonly struct Result<T>
    {
        private readonly T? _value;

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error? Error { get; }
        public T Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException("No se puede acceder a Value cuando el resultado es fallo.");

        private Result(T value)
        {
            IsSuccess = true;
            Error = null;
            _value = value;
        }

        private Result(Error error)
        {
            IsSuccess = false;
            Error = error ?? throw new ArgumentNullException(nameof(error));
            _value = default;
        }

        public static Result<T> Ok(T value) => new Result<T>(value);

        public static Result<T> Fail(Error error) => new Result<T>(error);

        public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onFailure)
            => IsSuccess ? onSuccess(Value) : onFailure(Error!);

        public Result<TOut> Map<TOut>(Func<T, TOut> projector)
            => IsSuccess ? Result<TOut>.Ok(projector(Value)) : Result<TOut>.Fail(Error!);

        /// <summary>
        /// Encadena otra operación que retorna Result&lt;TOut&gt; (flatMap).
        /// </summary>
        public Result<TOut> Bind<TOut>(Func<T, Result<TOut>> binder)
            => IsSuccess ? binder(Value) : Result<TOut>.Fail(Error!);

        /// <summary>
        /// Convierte a Result (descarta valor).
        /// </summary>
        public Result ToUnit()
            => IsSuccess ? Result.Ok() : Result.Fail(Error!);

        public Result<T> Ensure(Func<T, bool> predicate, Error error)
            => IsFailure ? this : (predicate(Value) ? this : Fail(error));

        public static Result<T> FromNullable(T? value, Error error)
            => value is null ? Fail(error) : Ok(value);

        public static Result<T> FromTry(Func<T> thunk, Func<Exception, Error> mapError)
        {
            try
            {
                return Ok(thunk());
            }
            catch (Exception ex)
            {
                return Fail(mapError(ex));
            }
        }

        #region Operadores implícitos (ergonomía)
        public static implicit operator Result<T>(T value) => Ok(value);
        public static implicit operator Result<T>(Error error) => Fail(error);
        #endregion
    }

}
