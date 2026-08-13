using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ThanhNgaDerma_Application.Common.Exceptions
{
    public class AppException : Exception
    {
        public ErrorType ErrorType { get; }

        public string? ErrorCode { get; }

        public IReadOnlyList<string> Errors { get; }

        public AppException(
            ErrorType errorType,
            string message,
            string? errorCode = null,
            IEnumerable<string>? errors = null)
            : base(message)
        {
            ErrorType = errorType;
            ErrorCode = errorCode;
            Errors = errors?.ToList() ?? [];
        }
    }
}
