using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Common
{
    public class BaseResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public IEnumerable<string>? Errors { get; set; }

        public static BaseResponse SuccessResponse(string message = "Success") =>
                    new() { Success = true, Message = message  };

        public static BaseResponse FailResponse(string message, IEnumerable<string>? errors = null) =>
                    new() { Success = false, Message = message, Errors = errors };

    }

    public class BaseResponse<T> : BaseResponse
    {
        public T? Data { get; set; }
        public static BaseResponse<T> SuccessResponse(T data, string? message = "Success") =>
                        new() { Success = true, Data = data, Message = message };

        public static new BaseResponse<T> FailResponse(string message, IEnumerable<string>? errors = null) =>
                        new() { Success = false, Message = message, Errors = errors };
    }
}
