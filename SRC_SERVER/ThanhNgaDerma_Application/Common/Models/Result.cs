using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThanhNgaDerma_Application.Common.Models
{
    public class Result
    {
        public bool Succeeded { get; protected set; }

        public string Message { get; protected set; } = string.Empty;

        public List<string> Errors { get; protected set; } = [];

        public static Result Success(string message = "")
        {
            return new Result
            {
                Succeeded = true,
                Message = message
            };
        }

        public static Result Failure(params string[] errors)
        {
            return new Result
            {
                Succeeded = false,
                Message = errors.FirstOrDefault() ?? "Operation failed.",
                Errors = errors.ToList()
            };
        }
    }
}
