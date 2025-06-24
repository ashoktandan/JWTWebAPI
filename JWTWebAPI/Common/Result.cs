namespace JWTWebAPI.Common
{
    public class Result<TValue, TError>
    {
        public TValue Value { get; }
        public TError Error { get; }
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;

        private Result(TValue value)
        {
            IsSuccess = true;
            Value = value;
            Error = default(TError);
        }

        private Result(TError error)
        {
            IsSuccess = false;
            Value = default(TValue);
            Error = error;
        }

        public static Result<TValue, TError> Ok(TValue value) => new Result<TValue, TError>(value);
        public static Result<TValue, TError> Fail(TError error) => new Result<TValue, TError>(error);

        // Optional: implicit conversions for convenience
        public static implicit operator Result<TValue, TError>(TValue value) => Ok(value);
        public static implicit operator Result<TValue, TError>(TError error) => Fail(error);
    }

    // Static helper class for creating results when TValue is not needed for failure (e.g. Result.Fail())
    // or when TError is not needed for success (e.g. Result.Ok())
    // And for non-generic results (success/failure without a value or specific error type)
    public static class Result
    {
        public static Result<TValue, TError> Ok<TValue, TError>(TValue value) => Result<TValue, TError>.Ok(value);
        public static Result<TValue, TError> Fail<TValue, TError>(TError error) => Result<TValue, TError>.Fail(error);

        // For operations where the success value is not important (e.g., a command)
        // We can use a common "Unit" type or just object for TValue if not specified.
        // For simplicity, let's define a specific one for when TError is a string.
        public static Result<Unit, string> Ok() => Result<Unit, string>.Ok(Unit.Value);
        public static Result<Unit, TError> Ok<TError>(Unit value) => Result<Unit, TError>.Ok(value);


        public static Result<TValue, string> Fail<TValue>(string error) => Result<TValue, string>.Fail(error);
        // Specific version for Result<Unit, string>
        public static Result<Unit, string> Fail(string error) => Result<Unit, string>.Fail(error);
    }

    // Represents a type with a single value. Used for Results where no specific value is returned on success.
    public readonly struct Unit : IEquatable<Unit>
    {
        public static readonly Unit Value = new Unit();
        public bool Equals(Unit other) => true;
        public override bool Equals(object obj) => obj is Unit;
        public override int GetHashCode() => 0;
        public static bool operator ==(Unit left, Unit right) => true;
        public static bool operator !=(Unit left, Unit right) => false;
        public override string ToString() => "()";
    }
}
