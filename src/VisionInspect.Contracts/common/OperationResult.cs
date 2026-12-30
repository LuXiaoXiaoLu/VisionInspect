using System;
using System.Collections.Generic;
using System.Text;

namespace VisionInspect.Contracts.common
{
    public class OperationResult
    {
        public OperationResult(bool isSuccess, string message, string code)
        {
            IsSuccess = isSuccess;
            Message = message;
            Code = code;
        }

        public bool IsSuccess { get; }
        public string Message { get; }

        public string Code { get; }


        public static OperationResult Ok(string message) =>new (true, message,"COMMON/OK");
        
        public  static  OperationResult Fail(string message ,string code)=>new (false, message,code);

    }

    public sealed class OperationResult<T> : OperationResult
    {
        public T? Value { get; }
        public OperationResult(bool isSuccess, string message, string code, T ?value) : base(isSuccess, message, code)
        {
            Value = value;
        }

        public static OperationResult<T> Ok(T ?value, string message) => new(true, message, "COMMON/OK", value);
        public static new OperationResult<T>  Fail(string message, string code) => new(false, message, code,default);
    }

}
