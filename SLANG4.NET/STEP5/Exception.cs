using System;
using System.Collections.Generic;
using System.Text;


namespace STEP5
{
    public class SemanticException : Exception
    {
        public SemanticException(string message) : base(message) { }
    }
}
