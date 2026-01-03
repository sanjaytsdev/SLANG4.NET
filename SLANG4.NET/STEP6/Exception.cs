using System;
using System.Collections.Generic;
using System.Text;


namespace STEP6
{
    public class SemanticException : Exception
    {
        public SemanticException(string message) : base(message) { }
    }
}
