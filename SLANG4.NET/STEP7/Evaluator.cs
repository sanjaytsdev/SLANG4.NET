using System;
using System.Collections.Generic;
using System.Text;

namespace STEP7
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
                    OPERATOR.MOD => Mod(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    OPERATOR.LT => Less(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    OPERATOR.GT => Greater(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    OPERATOR.LE => LessEq(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    OPERATOR.GE => GreaterEq(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    OPERATOR.EQ => Equal(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    OPERATOR.NE => NotEqual(Evaluate(b.expr1, ctx), Evaluate(b.expr2, ctx)),
                    _ => throw new SemanticException($"Unknown binary operator {b.op}")
                },

                FunctionCallExp f => EvaluateFunctionCall(f, ctx),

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
                (string ls, var rv) => ls + rv?.ToString(),
                (var lv, string rs) => lv?.ToString() + rs,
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

        private static object Mod(object l, object r) => 
            (l, r) switch 
            { 
                (double ld, double rd) when rd != 0 => ld % rd, 
                (int li, int ri) when ri != 0 => li % ri,
                _ => throw new SemanticException("Type mismatch or division by zero in '%'") 
            };

        private static object Less(object l, object r) =>
            (l, r) switch
            {
                (double ld, double rd) => ld < rd,
                (int li, int ri) => li < ri,
                _ => throw new SemanticException("Type mismatch: '<' requires numeric operands")
            };

        private static object Greater(object l, object r) =>
            (l, r) switch
            {
                (double ld, double rd) => ld > rd,
                (int li, int ri) => li > ri,
                _ => throw new SemanticException("Type mismatch: '>' requires numeric operands")
            };

        private static object LessEq(object l, object r) =>
            (l, r) switch
            {
                (double ld, double rd) => ld <= rd,
                (int li, int ri) => li <= ri,
                _ => throw new SemanticException("Type mismatch: '<=' requires numeric operands")
            };

        private static object GreaterEq(object l, object r) =>
            (l, r) switch
            {
                (double ld, double rd) => ld >= rd,
                (int li, int ri) => li >= ri,
                _ => throw new SemanticException("Type mismatch: '>=' requires numeric operands")
            };

        private static object Equal(object l, object r) =>
            (l, r) switch
            {
                (double ld, double rd) => ld == rd,
                (int li, int ri) => li == ri,
                (bool lb, bool rb) => lb == rb,
                (string ls, string rs) => ls == rs,
                _ => throw new SemanticException("Unsupported types for '='")
            };

        private static object NotEqual(object l, object r) => !(bool)(Equal(l, r));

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

                case IfStmt ifs:
                    var condVal = Evaluate(ifs.Condition, ctx);
                    var block = (condVal is bool b && b) ? ifs.ThenBranch : ifs.ElseBranch;
                    block?.ToList().ForEach(inner => Execute(inner, ctx));
                    break;

                case WhileStmt ws:
                    void Loop()
                    {
                        if (Evaluate(ws.Condition, ctx) is bool c && c)
                        {
                            ws.Body.ForEach(inner => Execute(inner, ctx));
                            Loop();
                        }
                    }
                    Loop();
                    break;

                case FunctionDeclStmt f:
                    ctx.DeclareFunction(f);
                    break;

                case ReturnStmt r:
                    var retVal = r.Expr != null ? Evaluate(r.Expr, ctx) : null;
                    throw new ReturnException(retVal);

                case ExprStmt es:
                    Evaluate(es.Expr, ctx);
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

        private static object EvaluateFunctionCall(FunctionCallExp f, RUNTIMECONTEXT ctx)
        {
            var func = ctx.GetFunction(f.Name); 
            var args = f.Arguments.Select(arg => Evaluate(arg, ctx)).ToList(); ctx.PushScope(); 
            func.Parameters .Zip(args, (param, arg) => (param, arg)).ToList().ForEach(pa => ctx.Declare(pa.param.Name, pa.param.Type, pa.arg)); 
            try 
            { 
                func.Body.ForEach(stmt => Execute(stmt, ctx)); 
            } catch (ReturnException rex) 
            { 
                ctx.PopScope(); 
                return rex.Value; 
            } 
            ctx.PopScope(); 
            return null; 
        }
    }
}
