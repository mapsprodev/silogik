namespace Silogik.MAPS.Application.Common.Entities
{

    public enum ErrorCode
    {
        Validation,
        NotFound,
        Forbidden,
        Conflict,
        DomainRule,
        Infrastructure,
        Unknown
    }

    public sealed class Error
    {
        public ErrorCode Code { get; }
        public string Message { get; }
        public IReadOnlyDictionary<string, string> Details { get; }

        private Error(ErrorCode code, string message, IReadOnlyDictionary<string, string>? details = null)
        {
            Code = code;
            Message = message;
            Details = details ?? new Dictionary<string, string>();
        }

        public static Error Of(ErrorCode code, string message, IDictionary<string, string>? details = null)
            => new Error(code, message, details is null ? null : new Dictionary<string, string>(details));

        public override string ToString()
            => $"{Code}: {Message}" + (Details.Count > 0 ? $" | Details: {string.Join(", ", Details.Select(kv => $"{kv.Key}={kv.Value}"))}" : "");
    }



}
