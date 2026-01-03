using Sprache;
using System;
using System.Collections.Generic;
using System.Text;

namespace STEP6
{
    public static class Parser
    {
        private static readonly Parser<Exp> ExprRef = Parse.Ref(() => Expr);

        private static readonly Parser<Exp> ParenExpr =
            from lparen in Parse.Char('(').Token()
            from expr in ExprRef
            from rparen in Parse.Char(')').Token()
            select expr;

        private static readonly Parser<Exp> VarExpr =
            from id in Lexer.Identifier.Token()
            select (Exp)new Variable(id);

        private static readonly Parser<Exp> Atom = Lexer.NumericLiteral.Or(Lexer.BoolLiteral).Or(Lexer.StringLiteral).Or(VarExpr).Or(ParenExpr);

        private static readonly Parser<Exp> Unary =
            (from op in Lexer.AddOp
             from atom in Parse.Ref(() => Atom)
             select (Exp)new UnaryExp(atom, op))
            .Or(Parse.Ref(() => Atom));

        private static readonly Parser<Exp> Factor = Unary;

        private static readonly Parser<Exp> Term =
            Parse.ChainOperator(
                Lexer.MulOp,
                Factor,
                (op, left, right) => new BinaryExp(left, op, right)
            );

        private static readonly Parser<Exp> Additive =
            Parse.ChainOperator(
                Lexer.AddOp,
                Term,
                (op, left, right) => new BinaryExp(left, op, right)
            );

        private static readonly Parser<Exp> Comparison =
            Parse.ChainOperator(
                Lexer.RelOp,
                Additive,
                (op, left, right) => new BinaryExp(left, op, right)
            );

        private static readonly Parser<Exp> Expr = Comparison;

        private static readonly Parser<Stmt> PrintStatement = from print in Parse.String("PRINT") from ws in Parse.WhiteSpace.AtLeastOnce() from expression in Expr from semi in Parse.Char(';').Token() select new PrintStmt(expression);

        private static readonly Parser<Stmt> PrintLineStatement = from print in Parse.String("PRINTLN") from ws in Parse.WhiteSpace.AtLeastOnce() from expression in Expr from semi in Parse.Char(';').Token() select new PrintLineStmt(expression);

        private static readonly Parser<Stmt> VarDeclStatement =
            from type in Lexer.TypeParser
            from name in Lexer.Identifier.Token()
            from init in
                (from eq in Parse.Char('=').Token()
                 from rhs in Expr
                 select rhs).Optional()
            from semi in Parse.Char(';').Token()
            select (Stmt)new VarDeclStmt(type, name, init.IsDefined ? init.Get() : null);

        private static readonly Parser<Stmt> AssignStatement =
            from name in Lexer.Identifier.Token()
            from eq in Parse.Char('=').Token()
            from rhs in Expr
            from semi in Parse.Char(';').Token()
            select (Stmt)new AssignStmt(name, rhs);

        private static readonly Parser<Stmt> StatementRef = Parse.Ref(() => Statement);

        private static readonly Parser<Stmt> IfStatement =
            from _if in Parse.String("IF").Token()
            from cond in Expr
            from _then in Parse.String("THEN").Token()
            from thenStmts in StatementRef.Many()
            from elseStmts in
                (from _else in Parse.String("ELSE").Token()
                 from stmts in StatementRef.Many()
                 select stmts).Optional()
            from _endif in Parse.String("ENDIF").Token()
            from semi in Parse.Char(';').Token().Optional()
            select (Stmt)new IfStmt(cond, thenStmts.ToList(), elseStmts.IsDefined ? elseStmts.Get().ToList() : null);

        private static readonly Parser<Stmt> WhileStatement =
            from _while in Parse.String("WHILE").Token()
            from cond in Expr
            from _do in Parse.String("DO").Token()
            from bodyStmts in StatementRef.Many()
            from _wend in Parse.String("WEND").Token()
            from semi in Parse.Char(';').Token().Optional()
            select (Stmt)new WhileStmt(cond, bodyStmts.ToList());

        private static readonly Parser<Stmt> Statement = VarDeclStatement.Or(AssignStatement).Or(PrintLineStatement).Or(PrintStatement).Or(IfStatement) .Or(WhileStatement);

        private static readonly Parser<IEnumerable<Stmt>> ProgramParser =
            from stmts in Statement.Many()
            select stmts;
        public static IEnumerable<Stmt> ParseProgram(string input) => ProgramParser.End().Parse(input);
    }
}
