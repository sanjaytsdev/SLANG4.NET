using System;
using System.Collections.Generic;
using System.Text;


namespace STEP7
{
    public class SemanticException : Exception
    {
        public SemanticException(string message) : base(message) { }
    }

    public sealed class ReturnException : Exception
    {
        public object? Value { get; }
        public ReturnException(object? value) => Value = value;
    }
}
