using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThanhNgaDerma_Application.Common.Models
{
    public class Result<T> : Result
    {
        public T? Data { get; private set; }

        public static Result<T> Success(T data, string message = "")
        {
            return new Result<T>
            {
                Succeeded = true,
                Message = message,
                Data = data
            };
        }

        public new static Result<T> Failure(params string[] errors)
        {
            return new Result<T>
            {
                Succeeded = false,
                Message = errors.FirstOrDefault() ?? "Operation failed.",
                Errors = errors.ToList()
            };
        }
    }
}
