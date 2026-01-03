using Sprache;
using System;
using System.Collections.Generic;
using System.Text;

namespace STEP7
{
    public static class Lexer
    {
        private static readonly HashSet<string> ReservedKeywords = new HashSet<string> { "IF", "ELSE", "ENDIF", "WHILE", "WEND", "FUNC", "RETURN", "PRINT", "PRINTLN" };
        public static readonly Parser<string> Identifier = from first in Parse.Letter.Or(Parse.Char('_')) from rest in Parse.LetterOrDigit.Or(Parse.Char('_')).Many() let id = first + new string(rest.ToArray()) where !ReservedKeywords.Contains(id) select id;

        public static readonly Parser<VarType> TypeParser = Parse.String("NUMERIC").Return(VarType.NUMERIC).Token().Or(Parse.String("BOOL").Return(VarType.BOOL).Token()).Or(Parse.String("STRING").Return(VarType.STRING).Token());

        public static readonly Parser<Exp> BoolLiteral = Parse.String("true").Token().Select(_ => (Exp)new BoolConst(true)).Or(Parse.String("false").Token().Select(_ => (Exp)new BoolConst(false)));

        public static readonly Parser<Exp> StringLiteral = from open in Parse.Char('"') from content in Parse.CharExcept('"').Many() from close in Parse.Char('"') select (Exp)new StringConst(new string(content.ToArray()));

        public static readonly Parser<Exp> NumericLiteral = Parse.DecimalInvariant.Select(x => (Exp)new NumericConst(double.Parse(x))).Token();

        public static readonly Parser<OPERATOR> Plus = Parse.Char('+').Return(OPERATOR.PLUS).Token();

        public static readonly Parser<OPERATOR> Minus = Parse.Char('-').Return(OPERATOR.MINUS).Token();

        public static readonly Parser<OPERATOR> Mul = Parse.Char('*').Return(OPERATOR.MUL).Token();

        public static readonly Parser<OPERATOR> Div = Parse.Char('/').Return(OPERATOR.DIV).Token();

        public static readonly Parser<OPERATOR> Mod = Parse.Char('%').Return(OPERATOR.MOD).Token();

        public static readonly Parser<OPERATOR> AddOp = Plus.Or(Minus);

        public static readonly Parser<OPERATOR> MulOp =  Mul.Or(Div).Or(Mod);

        public static readonly Parser<OPERATOR> NotEqual = Parse.String("!=").Return(OPERATOR.NE).Token();

        public static readonly Parser<OPERATOR> Less = Parse.String("<").Return(OPERATOR.LT).Token();

        public static readonly Parser<OPERATOR> Greater = Parse.String(">").Return(OPERATOR.GT).Token();

        public static readonly Parser<OPERATOR> LessEq = Parse.String("<=").Return(OPERATOR.LE).Token();

        public static readonly Parser<OPERATOR> GreaterEq = Parse.String(">=").Return(OPERATOR.GE).Token();

        public static readonly Parser<OPERATOR> Equal = Parse.String("==").Return(OPERATOR.EQ).Token();

        public static readonly Parser<OPERATOR> RelOp = LessEq.Or(GreaterEq).Or(Equal).Or(NotEqual).Or(Less).Or(Greater);
    }
}

