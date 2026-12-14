using System;

namespace lab4_3.Infrastructure
{
    public class ApiException : Exception
    {
        public string Code { get; }

        public ApiException(string code, string message) : base(message)
        {
            Code = code;
        }
    }
}