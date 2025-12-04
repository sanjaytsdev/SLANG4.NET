using Sprache;
using System;
using System.Collections.Generic;
using System.Text;

namespace STEP2
{
    public static class Lexer
    {
        public static readonly Parser<Exp> Number = Parse.DecimalInvariant.Select(x => (Exp)new Constant(double.Parse(x))).Token();

        public static readonly Parser<OPERATOR> Plus = Parse.Char('+').Return(OPERATOR.PLUS).Token();

        public static readonly Parser<OPERATOR> Minus = Parse.Char('-').Return(OPERATOR.MINUS).Token();

        public static readonly Parser<OPERATOR> Mul = Parse.Char('*').Return(OPERATOR.MUL).Token();

        public static readonly Parser<OPERATOR> Div = Parse.Char('/').Return(OPERATOR.DIV).Token();

        public static readonly Parser<OPERATOR> AddOp = Plus.Or(Minus);

        public static readonly Parser<OPERATOR> MulOp =  Mul.Or(Div);
    }
}

