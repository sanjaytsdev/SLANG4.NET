using Sprache;
using System;
using System.Collections.Generic;
using System.Text;

namespace STEP2
{
    public static class Parser
    {
        private static readonly Parser<Exp> ExprRef = Parse.Ref(() => Expr);

        private static readonly Parser<Exp> ParenExpr =
            from lparen in Parse.Char('(').Token()
            from expr in ExprRef
            from rparen in Parse.Char(')').Token()
            select expr;

        private static readonly Parser<Exp> Unary =
            (from op in Lexer.AddOp
             from factor in Parse.Ref(() => Factor)
             select (Exp)new UnaryExp(factor, op))
            .Or(Lexer.Number)
            .Or(ParenExpr);

        private static readonly Parser<Exp> Factor = Unary;

        private static readonly Parser<Exp> Term =
            Parse.ChainOperator(
                Lexer.MulOp,
                Factor,
                (op, left, right) => new BinaryExp(left, op, right)
            );

        private static readonly Parser<Exp> Expr =
            Parse.ChainOperator(
                Lexer.AddOp,
                Term,
                (op, left, right) => new BinaryExp(left, op, right)
            );

        public static Exp ParseExpression(string input) => Expr.End().Parse(input);
    }
}
