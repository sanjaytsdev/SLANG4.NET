using System;
using System.Collections.Generic;
using System.Text;

namespace STEP5
{
    public static class Evaluator
    {
        public static object Evaluate(Exp expr, RUNTIMECONTEXT ctx)
        {
            return expr switch
            {
                NumericConst n => n.Value,
                BoolConst b => b.Value,
                StringConst s => s.Value,
                Variable v => ctx.Get(v.Name).Value ?? throw new SemanticException($"Variable '{v.Name}' is uninitialized"),

                UnaryExp u => u.op switch
                {
                    OPERATOR.PLUS => Evaluate(u.expr, ctx),
                    OPERATOR.MINUS => Negate(Evaluate(u.expr, ctx)),
                    _ => throw new SemanticException($"Unknown unary operator {u.op}")
                },

                BinaryExp b => b.op switch
                {
                    OPERATOR.PLUS => Add(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    OPERATOR.MINUS => Sub(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    OPERATOR.MUL => Mul(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    OPERATOR.DIV => Div(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    _ => throw new SemanticException($"Unknown binary operator {b.op}")
                },

                _ => throw new SemanticException("Unknown expression type")
            };
        }

        private static object Negate(object val) =>
             val switch
             {
                 double d => -d,
                 int i => -i,
                 _ => throw new SemanticException("Unary minus requires numeric operand.")
             };

        private static object Add(object l, object r) =>
            (l, r) switch
            {
                (string ls, string rs) => ls + rs,
                (double ld, double rd) => ld + rd,
                (int li, int ri) => li + ri,
                _ => throw new SemanticException("Type mismatch: '+' requires both operands of the same type")
            };


        private static object Sub(object l, object r) =>
            (l, r) switch
            {
                (double ld, double rd) => ld - rd,
                (int li, int ri) => li - ri,
                _ => throw new SemanticException("Type mismatch: '-' requires both operands numeric of same type.")
            };

        private static object Mul(object l, object r) =>
            (l, r) switch
            {
                (double ld, double rd) => ld * rd,
                (int li, int ri) => li * ri,
                _ => throw new SemanticException("Type mismatch: '*' requires both operands numeric of same type.")
            };

        private static object Div(object l, object r) =>
            (l, r) switch
            {
                (double ld, double rd) when rd == 0 =>
                    throw new SemanticException("Division by zero is not allowed."),
                (double ld, double rd) =>
                    ld / rd,

                (int li, int ri) when ri == 0 =>
                    throw new SemanticException("Division by zero is not allowed."),
                (int li, int ri) =>
                    li / ri,

                _ => throw new SemanticException("Type mismatch: '/' requires both operands numeric of same type.")
            };

        public static void Execute(Stmt stmt, RUNTIMECONTEXT ctx)
        {
            switch (stmt)
            {
                case PrintStmt p:
                    Console.Write(Evaluate(p.expr, ctx));
                    break;

                case PrintLineStmt pl:
                    Console.WriteLine(Evaluate(pl.expr, ctx));
                    break;

                case VarDeclStmt d:
                    var initVal = d.Init != null ? Evaluate(d.Init, ctx) : null;
                    ctx.Declare(d.Name, d.Type, initVal);
                    break;

                case AssignStmt a:
                    var val = Evaluate(a.Expr, ctx);
                    ctx.Assign(a.Name, val);
                    break;

                default:
                    throw new SemanticException("Unknown statement type");
            }
        }

        public static void ExecuteProgram(IEnumerable<Stmt> stmts)
        {
            stmts.Aggregate(new RUNTIMECONTEXT(),
                (ctx, stmt) =>
                {
                    Execute(stmt, ctx);
                    return ctx;
                });
        }
    }
}
