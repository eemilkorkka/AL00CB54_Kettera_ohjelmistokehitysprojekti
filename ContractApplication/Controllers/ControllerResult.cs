using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContractApplication.Controllers
{
    public class Result
    {
        public bool Success { get; set; }
        public string? Error { get; set; }

        public Result(bool success)
        {
            Success = success;
        }

        public Result(bool success, string error) : this(success) { Error = error; }
    }

    public class Result<T> : Result
    {
        public T? Data { get; set; }

        public Result(T data, bool success, string message) : base(success, message)
        {
            Data = data;
        }
    }
}
