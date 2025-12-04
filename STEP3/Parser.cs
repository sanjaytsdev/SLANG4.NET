using Sprache;
using System;
using System.Collections.Generic;
using System.Text;

namespace STEP3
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


        private static readonly Parser<Stmt> PrintStatement = from print in Parse.String("PRINT") from ws in Parse.WhiteSpace.AtLeastOnce() from expression in Expr from semi in Parse.Char(';').Token() select new PrintStmt(expression);

        private static readonly Parser<Stmt> PrintLineStatement = from print in Parse.String("PRINTLN") from ws in Parse.WhiteSpace.AtLeastOnce() from expression in Expr from semi in Parse.Char(';').Token() select new PrintLineStmt(expression);

        private static readonly Parser<Stmt> Statement = PrintStatement.Or(PrintLineStatement);

        private static readonly Parser<IEnumerable<Stmt>> program = Statement.Many();
        public static Exp ParseExpression(string input) => Expr.End().Parse(input);
        public static Stmt ParseStatement(string input) => Statement.End().Parse(input);
        public static IEnumerable<Stmt> ParseProgram(string input) => program.End().Parse(input);
    }
}
