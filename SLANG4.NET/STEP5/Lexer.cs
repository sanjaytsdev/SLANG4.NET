using Sprache;
using System;
using System.Collections.Generic;
using System.Text;

namespace STEP5
{
    public static class Lexer
    {
        public static readonly Parser<string> Identifier = from first in Parse.Letter.Or(Parse.Char('_')) from rest in Parse.LetterOrDigit.Or(Parse.Char('_')).Many() select first + new string(rest.ToArray());

        public static readonly Parser<VarType> TypeParser = Parse.String("NUMERIC").Return(VarType.NUMERIC).Token().Or(Parse.String("BOOL").Return(VarType.BOOL).Token()).Or(Parse.String("STRING").Return(VarType.STRING).Token());

        public static readonly Parser<Exp> BoolLiteral = Parse.String("true").Token().Select(_ => (Exp)new BoolConst(true)).Or(Parse.String("false").Token().Select(_ => (Exp)new BoolConst(false)));

        public static readonly Parser<Exp> StringLiteral = from open in Parse.Char('"') from content in Parse.CharExcept('"').Many() from close in Parse.Char('"') select (Exp)new StringConst(new string(content.ToArray()));

        public static readonly Parser<Exp> NumericLiteral = Parse.DecimalInvariant.Select(x => (Exp)new NumericConst(double.Parse(x))).Token();

        public static readonly Parser<OPERATOR> Plus = Parse.Char('+').Return(OPERATOR.PLUS).Token();

        public static readonly Parser<OPERATOR> Minus = Parse.Char('-').Return(OPERATOR.MINUS).Token();

        public static readonly Parser<OPERATOR> Mul = Parse.Char('*').Return(OPERATOR.MUL).Token();

        public static readonly Parser<OPERATOR> Div = Parse.Char('/').Return(OPERATOR.DIV).Token();

        public static readonly Parser<OPERATOR> AddOp = Plus.Or(Minus);

        public static readonly Parser<OPERATOR> MulOp =  Mul.Or(Div);
    }
}

